using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Settings.Dtos;

// Schema WeatherPreset, ScoringSettings, SpeedLimitSettings, FaultDefinition của docs/api/openapi.yaml (W-06, SRS 3.5.2 – 3.5.4)

public sealed record WeatherPresetInput(
    string Name, Weather Weather, WeatherIntensity? Intensity, int VisibilityM, decimal SurfaceFriction, CatalogStatus Status);

public sealed record WeatherPresetDto(
    Guid Id, string Name, Weather Weather, WeatherIntensity? Intensity, int VisibilityM, decimal SurfaceFriction, CatalogStatus Status);

/// <summary>Quy tắc chấm của một loại lỗi; mistakeType = rule_key của score_rules.</summary>
public sealed record ScoreRuleDto(string MistakeType, int DefaultPenalty, int MinPenalty, int MaxPenalty, bool Critical)
{
    /// <summary>Nhóm lỗi (SAFETY, PROCEDURE, DRIVING, TIME) — chỉ đọc (contract.52).</summary>
    public string? Group { get; init; }
}

/// <summary>Hệ số của một nhóm lỗi (hội đồng 12/12): điểm trừ thật = điểm trừ × hệ số; Min / Max chỉ đọc.</summary>
public sealed record MistakeGroupWeightDto(string Group, string Label, decimal Weight, decimal Min, decimal Max);

public sealed record RangeDto(int Default, int Min, int Max);

/// <summary>
/// Mốc xếp loại (contract.66, Hoàng 19/12): điểm tối thiểu của Giỏi / Khá cho từng bài; điểm trung bình tối thiểu của Giỏi / Khá /
/// Trung bình khi tổng kết học viên; % thời gian ước tính tối đa của Nhanh / Đúng giờ (quá thì Chậm) — thời gian xếp riêng.
/// </summary>
public sealed record LevelSettingsDto(
    int ExcellentScore, int GoodScore, int SummaryExcellentScore, int SummaryGoodScore, int SummaryAverageScore, int FastTimePct, int OnTimePct);

/// <summary>Groups / StageWeight (contract.52), Levels (contract.56): bỏ trống khi lưu = giữ nguyên.</summary>
public sealed record ScoringSettingsDto(IReadOnlyList<ScoreRuleDto> Rules, RangeDto PassThreshold, RangeDto TimeLimitMin,
    IReadOnlyList<MistakeGroupWeightDto>? Groups = null, RangeDto? StageWeight = null, LevelSettingsDto? Levels = null);

public sealed record SpeedLimitDto(string VehicleCode, string ZoneOrState, decimal LimitKmh, string Source);

public sealed record SpeedLimitSettingsDto(IReadOnlyList<SpeedLimitDto> Limits, int OverspeedToleranceSec);

public sealed record FaultDefinitionDto(string Code, string Name, string ExpectedReaction, IReadOnlyList<string> VehicleCodes);
