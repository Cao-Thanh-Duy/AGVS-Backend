using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Results;

/// <summary>Xếp loại trình độ (hội đồng 12/12, Thầy Lâm; Duy 15/12 chốt 4 mức). Thứ tự từ cao xuống.</summary>
public enum ProficiencyLevel
{
    Excellent,
    Good,
    Average,
    NeedsPractice,
}

/// <summary>
/// Mốc xếp loại, Training Manager chỉnh ở W-06 (các dòng LEVEL_* của score_rules): vừa đủ điểm, vừa làm trong % thời gian ước tính.
/// Xếp loại tính lúc đọc theo mốc đang đặt, không lưu vào phiên: đổi mốc thì mọi kết quả cũ xếp lại theo cùng một thước.
/// </summary>
public sealed record ProficiencyRules(int ExcellentScore, int ExcellentTimePct, int GoodScore, int GoodTimePct, int AverageTimePct)
{
    public const string ExcellentScoreKey = "LEVEL_EXCELLENT_SCORE", ExcellentTimeKey = "LEVEL_EXCELLENT_TIME",
        GoodScoreKey = "LEVEL_GOOD_SCORE", GoodTimeKey = "LEVEL_GOOD_TIME", AverageTimeKey = "LEVEL_AVERAGE_TIME";

    public static readonly string[] Keys = [ExcellentScoreKey, ExcellentTimeKey, GoodScoreKey, GoodTimeKey, AverageTimeKey];
    public static readonly ProficiencyRules Default = new(90, 80, 80, 100, 120);

    public static ProficiencyRules From(IEnumerable<ScoreRule> rows)
    {
        var values = rows.Where(r => Keys.Contains(r.RuleKey)).ToDictionary(r => r.RuleKey, r => (int)r.DefaultValue, StringComparer.Ordinal);
        int Of(string key, int fallback) => values.GetValueOrDefault(key, fallback);
        return new ProficiencyRules(Of(ExcellentScoreKey, Default.ExcellentScore), Of(ExcellentTimeKey, Default.ExcellentTimePct),
            Of(GoodScoreKey, Default.GoodScore), Of(GoodTimeKey, Default.GoodTimePct), Of(AverageTimeKey, Default.AverageTimePct));
    }

    /// <summary>Null = chưa xếp được: chưa có điểm, hoặc đã đạt nhưng phiên không có thời gian để so.</summary>
    public ProficiencyLevel? Of(bool passed, decimal? score, decimal? timePct)
    {
        if (score is not { } s) return null;
        if (!passed) return ProficiencyLevel.NeedsPractice;
        if (timePct is not { } t) return null;
        if (s >= ExcellentScore && t <= ExcellentTimePct) return ProficiencyLevel.Excellent;
        if (s >= GoodScore && t <= GoodTimePct) return ProficiencyLevel.Good;
        return t <= AverageTimePct ? ProficiencyLevel.Average : ProficiencyLevel.NeedsPractice;
    }

    /// <summary>
    /// Xếp loại học viên trong lớp (Duy 15/12 nới): trung bình có trọng số của xếp loại từng bài — Giỏi 3, Khá 2, Trung bình 1,
    /// Cần luyện thêm 0 — làm tròn về mức gần nhất (≥ 2,5 Giỏi, ≥ 1,5 Khá, ≥ 0,5 Trung bình). Trượt một bài kéo mức xuống chứ
    /// không đánh thẳng xuống Cần luyện thêm. Null = chưa bài nào xếp loại được.
    /// </summary>
    public static ProficiencyLevel? Overall(IEnumerable<(ProficiencyLevel? Level, short Weight)> items)
    {
        var rated = items.Where(i => i.Level is not null).ToList();
        if (rated.Count == 0) return null;
        var mean = rated.Sum(i => Points(i.Level!.Value) * i.Weight) / (decimal)rated.Sum(i => i.Weight);
        return mean >= 2.5m ? ProficiencyLevel.Excellent : mean >= 1.5m ? ProficiencyLevel.Good : mean >= 0.5m ? ProficiencyLevel.Average : ProficiencyLevel.NeedsPractice;

        static int Points(ProficiencyLevel l) => l switch
        {
            ProficiencyLevel.Excellent => 3,
            ProficiencyLevel.Good => 2,
            ProficiencyLevel.Average => 1,
            _ => 0,
        };
    }
}
