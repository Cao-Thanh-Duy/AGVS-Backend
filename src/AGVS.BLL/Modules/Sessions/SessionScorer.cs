using System.Text.Json.Nodes;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Sessions.Dtos;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Sessions;

/// <summary>Một vi phạm sau khi Backend chấm: điểm trừ lấy từ quy tắc; mức độ theo quy tắc, client chỉ nâng được lên (không hạ).</summary>
public sealed record ScoredViolation(ViolationRecord Source, EvaluationRule? Rule, short Penalty, Severity Severity);

public sealed record ScoredStage(SessionStageRecord Source, short Score, StageOutcome Outcome, IReadOnlyList<ScoredViolation> Violations);

public sealed record SessionScore(SessionOutcome Outcome, short Score, IReadOnlyList<ScoredStage> Stages);

/// <summary>
/// Chấm điểm phiên trên server (BR-17, BR-29, NFR-26). Hàm thuần: không đọc CSDL, không tin điểm client gửi; mức độ client chỉ được nâng, không hạ.
/// <list type="bullet">
/// <item>Bài (luyện tập, giao, demo, test run): điểm stage = 100 − tổng điểm trừ theo quy tắc của stage (× hệ số nhóm lỗi của phiên bản),
/// tối thiểu 0; điểm bài = trung bình có trọng số (trọng số giai đoạn) của mọi stage của bài (stage chưa làm tính 0, làm tròn); có lỗi
/// CRITICAL ở bất kỳ stage nào thì điểm bài = 0.
/// PASSED khi mọi điều kiện hoàn thành của mọi stage đạt, điểm ≥ ngưỡng và không có lỗi CRITICAL; ngược lại FAILED.</item>
/// <item>Bỏ phiên (LEFT, LOGGED_OUT): ABORTED, 0 điểm.</item>
/// <item>Lượt học: 100 − điểm trừ mặc định của score_rules mỗi lỗi, tối thiểu 0; COMPLETED (hoặc ABORTED khi bỏ).</item>
/// </list>
/// </summary>
public static class SessionScorer
{
    public static SessionScore Evaluate(
        EnrollmentType mode, EndReason endReason, ExerciseVersion version, IReadOnlyList<SessionStageRecord> records,
        IReadOnlyDictionary<string, ScoreRule> scoreRules)
    {
        var left = endReason is EndReason.Left or EndReason.LoggedOut;
        var learn = mode == EnrollmentType.Learn;
        var scored = new List<ScoredStage>();
        var stageConditionsMet = new Dictionary<int, bool>();
        var groupWeights = AGVS.BLL.Modules.Exercises.WeightMath.Read(version.GroupWeights);

        foreach (var record in records.OrderBy(r => r.StageNumber))
        {
            var stage = version.Stages.Single(s => s.StageNumber == record.StageNumber);
            var violations = record.Violations.Select(v => learn ? ScoreLearn(v, scoreRules) : ScoreExercise(stage, v, scoreRules, groupWeights)).ToList();
            var score = (short)Math.Max(0, 100 - violations.Sum(v => v.Penalty));
            var met = ConditionsMet(stage, record);
            stageConditionsMet[record.StageNumber] = met;
            var passed = met && score >= version.PassThreshold && violations.All(v => v.Severity != Severity.Critical);
            scored.Add(new ScoredStage(record, score, passed ? StageOutcome.Passed : StageOutcome.Failed, violations));
        }

        if (left)
            return new SessionScore(SessionOutcome.Aborted, 0, [.. scored.Select(s => s with { Score = 0, Outcome = StageOutcome.Failed })]);

        if (learn)
        {
            var learnTotal = (short)Math.Round(scored.Average(s => (double)s.Score), MidpointRounding.AwayFromZero);
            return new SessionScore(SessionOutcome.Completed, learnTotal, [.. scored.Select(s => s with { Outcome = StageOutcome.Passed })]);
        }

        // Lanh 08/12: dính lỗi Nguy hiểm ở bất kỳ giai đoạn nào thì cả bài 0 điểm (điểm từng giai đoạn vẫn giữ để xem lại);
        // không thì điểm bài = trung bình mọi giai đoạn của bài, giai đoạn chưa làm (dừng giữa chừng, hết giờ) tính 0
        var critical = scored.Any(s => s.Violations.Any(v => v.Severity == Severity.Critical));
        // Hội đồng 12/12: trung bình có trọng số theo trọng số giai đoạn (mọi giai đoạn trọng số 1 = trung bình cộng như trước)
        var weightSum = version.Stages.Sum(st => Math.Max(1, (int)st.Weight));
        var total = critical ? (short)0 : (short)Math.Round(
            version.Stages.Sum(st => Math.Max(1, (int)st.Weight)
                * scored.Where(s => s.Source.StageNumber == st.StageNumber).Select(s => (double)s.Score).FirstOrDefault()) / weightSum,
            MidpointRounding.AwayFromZero);

        // Mọi stage của bài phải có trong bản ghi và đạt điều kiện hoàn thành; stage bị bỏ dở (hết giờ, lỗi nghiêm trọng) thì không đạt
        var allMet = version.Stages.All(s => stageConditionsMet.GetValueOrDefault(s.StageNumber));
        var passedAll = allMet && total >= version.PassThreshold && !critical;
        return new SessionScore(passedAll ? SessionOutcome.Passed : SessionOutcome.Failed, total, scored);
    }

    private static ScoredViolation ScoreLearn(ViolationRecord v, IReadOnlyDictionary<string, ScoreRule> scoreRules)
    {
        var rule = FindScoreRule(v, scoreRules);
        return new ScoredViolation(v, null, rule.DefaultValue, Max(AGVS.BLL.Modules.Exercises.SeverityScale.Of(rule.DefaultValue, rule.Critical), v.Severity));
    }

    private static ScoredViolation ScoreExercise(ExerciseStage stage, ViolationRecord v, IReadOnlyDictionary<string, ScoreRule> scoreRules,
        IReadOnlyDictionary<string, decimal> groupWeights)
    {
        var rules = stage.Rules.OrderBy(r => r.RuleOrder).ToList();
        var type = v.MistakeType.Trim();
        // Tin chỉ số quy tắc của client chỉ khi nó đúng loại lỗi; lệch thì tìm quy tắc cùng loại trong stage
        EvaluationRule? rule = v.RuleIndex >= 0 && v.RuleIndex < rules.Count && Matches(rules[v.RuleIndex], type) ? rules[v.RuleIndex] : null;
        rule ??= rules.FirstOrDefault(r => Matches(r, type));
        // Mức độ: theo quy tắc, nhưng client báo nặng hơn (bài học tự đánh giá lỗi chí mạng từng lần, vd. đỗ sai không chỉnh) thì giữ mức của client.
        // Chỉ nâng, không hạ: client không tự làm nhẹ lỗi được (BR-17), báo nặng hơn chỉ làm chính lượt đó không đạt.
        // Điểm trừ thật = điểm trừ của quy tắc × hệ số nhóm lỗi chụp trong phiên bản (mức độ của quy tắc đã tính theo số này lúc lưu)
        if (rule is not null)
            return new ScoredViolation(v, rule,
                AGVS.BLL.Modules.Exercises.WeightMath.Weighted(rule.Penalty, AGVS.BLL.Modules.Exercises.WeightMath.Of(groupWeights, rule.ScoreRule?.GroupKey)),
                Max(rule.Severity, v.Severity));

        // Loại lỗi không có quy tắc trong stage: dùng mặc định của score_rules
        var fallback = FindScoreRule(v, scoreRules);
        var penalty = AGVS.BLL.Modules.Exercises.WeightMath.Weighted(fallback.DefaultValue, AGVS.BLL.Modules.Exercises.WeightMath.Of(groupWeights, fallback.GroupKey));
        return new ScoredViolation(v, null, penalty, Max(AGVS.BLL.Modules.Exercises.SeverityScale.Of(penalty, fallback.Critical), v.Severity));
    }

    private static Severity Max(Severity a, Severity b) => a >= b ? a : b;

    private static bool Matches(EvaluationRule rule, string type) =>
        string.Equals(rule.ScoreRule?.RuleKey, type, StringComparison.OrdinalIgnoreCase)
        || (rule.Kind == RuleKind.Reaction && string.Equals(rule.TriggerEvent, type, StringComparison.OrdinalIgnoreCase));

    private static ScoreRule FindScoreRule(ViolationRecord v, IReadOnlyDictionary<string, ScoreRule> scoreRules) =>
        scoreRules.GetValueOrDefault(v.MistakeType.Trim().ToUpperInvariant())
        ?? throw new AppException(ErrorCodes.SessionRejected, $"Loại lỗi {v.MistakeType} không hợp lệ", AppErrorKind.BusinessRule);

    /// <summary>Mọi điều kiện hoàn thành của stage đều có trong completionMet (chỉ số hợp lệ, không tính trùng).</summary>
    private static bool ConditionsMet(ExerciseStage stage, SessionStageRecord record)
    {
        var count = string.IsNullOrWhiteSpace(stage.CompletionConditions) ? 0 : (JsonNode.Parse(stage.CompletionConditions) as JsonArray)?.Count ?? 0;
        return record.CompletionMet.Where(i => i >= 0 && i < count).Distinct().Count() == count;
    }
}
