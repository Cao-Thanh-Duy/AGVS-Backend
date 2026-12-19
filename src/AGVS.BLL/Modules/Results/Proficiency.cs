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

/// <summary>Xếp loại thời gian làm so với thời gian ước tính (Hoàng 19/12: tách khỏi xếp loại điểm).</summary>
public enum TimeRating
{
    Fast,
    OnTime,
    Slow,
}

/// <summary>
/// Mốc xếp loại, Training Manager chỉnh ở W-06 (các dòng LEVEL_* của score_rules). Hoàng 19/12: xếp loại điểm và xếp loại thời gian
/// tách riêng; xếp loại từng bài và xếp loại tổng kết (học viên trong lớp / khoá) dùng mốc khác nhau.
/// Tính lúc đọc theo mốc đang đặt, không lưu vào phiên: đổi mốc thì mọi kết quả cũ xếp lại theo cùng một thước.
/// </summary>
public sealed record ProficiencyRules(
    int ExcellentScore, int GoodScore, int SummaryExcellentScore, int SummaryGoodScore, int SummaryAverageScore, int FastTimePct, int OnTimePct)
{
    public const string ExcellentScoreKey = "LEVEL_EXCELLENT_SCORE", GoodScoreKey = "LEVEL_GOOD_SCORE",
        SummaryExcellentKey = "LEVEL_SUMMARY_EXCELLENT", SummaryGoodKey = "LEVEL_SUMMARY_GOOD", SummaryAverageKey = "LEVEL_SUMMARY_AVERAGE",
        FastTimeKey = "LEVEL_FAST_TIME", OnTimeKey = "LEVEL_ON_TIME";

    public static readonly string[] Keys =
        [ExcellentScoreKey, GoodScoreKey, SummaryExcellentKey, SummaryGoodKey, SummaryAverageKey, FastTimeKey, OnTimeKey];

    public static readonly ProficiencyRules Default = new(90, 80, 80, 65, 50, 80, 100);

    public static ProficiencyRules From(IEnumerable<ScoreRule> rows)
    {
        var values = rows.Where(r => Keys.Contains(r.RuleKey)).ToDictionary(r => r.RuleKey, r => (int)r.DefaultValue, StringComparer.Ordinal);
        int Of(string key, int fallback) => values.GetValueOrDefault(key, fallback);
        return new ProficiencyRules(Of(ExcellentScoreKey, Default.ExcellentScore), Of(GoodScoreKey, Default.GoodScore),
            Of(SummaryExcellentKey, Default.SummaryExcellentScore), Of(SummaryGoodKey, Default.SummaryGoodScore),
            Of(SummaryAverageKey, Default.SummaryAverageScore), Of(FastTimeKey, Default.FastTimePct), Of(OnTimeKey, Default.OnTimePct));
    }

    /// <summary>Xếp loại một bài / một lượt theo điểm: không đạt thì Cần luyện thêm; null = chưa có điểm.</summary>
    public ProficiencyLevel? Of(bool passed, decimal? score)
    {
        if (score is not { } s) return null;
        if (!passed) return ProficiencyLevel.NeedsPractice;
        return s >= ExcellentScore ? ProficiencyLevel.Excellent : s >= GoodScore ? ProficiencyLevel.Good : ProficiencyLevel.Average;
    }

    /// <summary>Xếp loại tổng kết của học viên theo điểm trung bình (theo trọng số bài giao); null = chưa có điểm.</summary>
    public ProficiencyLevel? Summary(decimal? averageScore) => averageScore switch
    {
        null => null,
        var a when a >= SummaryExcellentScore => ProficiencyLevel.Excellent,
        var a when a >= SummaryGoodScore => ProficiencyLevel.Good,
        var a when a >= SummaryAverageScore => ProficiencyLevel.Average,
        _ => ProficiencyLevel.NeedsPractice,
    };

    /// <summary>Xếp loại thời gian theo % thời gian ước tính; null = phiên không có thời gian để so.</summary>
    public TimeRating? Time(decimal? timePct) => timePct switch
    {
        null => null,
        var t when t <= FastTimePct => TimeRating.Fast,
        var t when t <= OnTimePct => TimeRating.OnTime,
        _ => TimeRating.Slow,
    };
}
