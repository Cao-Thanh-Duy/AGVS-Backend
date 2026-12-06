using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Settings.Dtos;

// Schema WeatherPreset, ScoringSettings, SpeedLimitSettings, FaultDefinition của docs/api/openapi.yaml (W-06, SRS 3.5.2 – 3.5.4)

public sealed record WeatherPresetInput(
    string Name, Weather Weather, WeatherIntensity? Intensity, int VisibilityM, decimal SurfaceFriction, CatalogStatus Status);

public sealed record WeatherPresetDto(
    Guid Id, string Name, Weather Weather, WeatherIntensity? Intensity, int VisibilityM, decimal SurfaceFriction, CatalogStatus Status);

/// <summary>Quy tắc chấm của một loại lỗi; mistakeType = rule_key của score_rules.</summary>
public sealed record ScoreRuleDto(string MistakeType, int DefaultPenalty, int MinPenalty, int MaxPenalty, bool Critical);

public sealed record RangeDto(int Default, int Min, int Max);

public sealed record ScoringSettingsDto(IReadOnlyList<ScoreRuleDto> Rules, RangeDto PassThreshold, RangeDto TimeLimitMin);

public sealed record SpeedLimitDto(string VehicleCode, string ZoneOrState, decimal LimitKmh, string Source);

public sealed record SpeedLimitSettingsDto(IReadOnlyList<SpeedLimitDto> Limits, int OverspeedToleranceSec);

public sealed record FaultDefinitionDto(string Code, string Name, string ExpectedReaction, IReadOnlyList<string> VehicleCodes);
