using System.Text.Json;

using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Catalog.Dtos;

// Schema Vehicle, VehicleDetail, VehicleComponent… của docs/api/openapi.yaml (W-04, P-08, SRS 3.4.1 – 3.4.2)

public sealed record VehicleDto(
    Guid Id, string Code, string Name, VehicleKind Category, string? Manufacturer, string ModelAssetKey, string? SyllabusCode, VehicleStatus Status)
{
    /// <summary>contract.54: loại phương tiện (dữ liệu, thay phân loại theo <see cref="Category"/>).</summary>
    public VehicleTypeDto? Type { get; init; }
    public ModelSource ModelSource { get; init; }
    /// <summary>Lái được = có kịch bản, bài tập, giới hạn tốc độ. Web lọc ô chọn xe theo trường này.</summary>
    public bool Drivable { get; init; }
    /// <summary>Bản model đang dùng có ảnh đại diện thì mới có.</summary>
    public string? ThumbnailPath { get; init; }
    /// <summary>contract.59: lúc chuyển vào thùng rác; null = không ở thùng rác.</summary>
    public DateTimeOffset? DeletedAt { get; init; }
}

public sealed record VehicleTypeDto(Guid Id, string Code, string Name, VehicleGroup Group, int DisplayOrder)
{
    public static VehicleTypeDto From(VehicleType t) => new(t.Id, t.Code, t.Name, t.Group, t.DisplayOrder);
}

public sealed record SpecificationItemDto(string Label, string Value, string? ManualSection);

public sealed record VehicleComponentDto(
    Guid Id, string? Code, string Name, string Location, string Zone, string Function, string? Operation, string? Inspection,
    string? SafetyNote, string HighlightKey, int DisplayOrder, CatalogStatus Status)
{
    /// <summary>contract.54: bộ phận cha (tối đa 3 cấp) và các mảnh trong GLB; chỉ phương tiện tải lên.</summary>
    public Guid? ParentId { get; init; }
    public IReadOnlyList<string> Nodes { get; init; } = [];
    /// <summary>contract.63: chỗ đặt chấm ở màn Tìm hiểu (hệ GLB); null = tự tính.</summary>
    public IReadOnlyList<double>? Anchor { get; init; }
}

public sealed record VehicleDetailDto(
    Guid Id, string Code, string Name, VehicleKind Category, string? Manufacturer, string ModelAssetKey, string? SyllabusCode, VehicleStatus Status,
    IReadOnlyList<SpecificationItemDto> Specifications, string? Guidelines, IReadOnlyList<VehicleComponentDto> Components, string RowVersion,
    VehicleOverviewDto? Overview = null)
{
    public VehicleTypeDto? Type { get; init; }
    public ModelSource ModelSource { get; init; }
    public bool Drivable { get; init; }
    public Guid? CurrentModelId { get; init; }
    public string? ThumbnailPath { get; init; }
    /// <summary>contract.59: lúc chuyển vào thùng rác; null = không ở thùng rác.</summary>
    public DateTimeOffset? DeletedAt { get; init; }
}

/// <summary>5 mục chữ bảng Tổng quan của xe / thiết bị ở màn Tìm hiểu xe (Duy 09/12, contract.46); trường null = Unity dùng chữ có sẵn.</summary>
public sealed record VehicleOverviewDto(string? Summary, string? Location, string? Usage, string? Inspection, string? SafetyNote);

public sealed record UpdateVehicleRequest(
    string Name, string? Manufacturer, IReadOnlyList<SpecificationItemDto> Specifications, string? Guidelines, string RowVersion,
    VehicleOverviewDto? Overview = null, Guid? TypeId = null);

public sealed record SetActiveStatusRequest(CatalogStatus Status);

public sealed record VehicleComponentInput(
    string? Code, string Name, string Location, string Zone, string Function, string? Operation, string? Inspection,
    string? SafetyNote, string HighlightKey, int DisplayOrder, Guid? ParentId = null, IReadOnlyList<string>? Nodes = null);

// Giáo trình, bản đồ (chỉ đọc)

public sealed record SyllabusDto(Guid Id, string Code, string Title, string Issue, string Revision, DateOnly IssueDate);

public sealed record RouteDto(string Code, string Name, IReadOnlyList<string> StandCodes);

public sealed record SpeedZoneDto(string ZoneCode, decimal LimitKmh);

/// <summary>Giới hạn hệ thống theo xe và vùng (maps.speed_zones, SRS 3.5.4).</summary>
public sealed record MapSpeedZoneDto(string VehicleCode, string ZoneCode, decimal LimitKmh, string? Source);

public sealed record ApronMapDto(
    Guid Id, string Code, string Name, IReadOnlyList<RouteDto> Routes, IReadOnlyList<string> Stands, IReadOnlyList<string> StartPoints,
    IReadOnlyList<MapSpeedZoneDto> SpeedZones);

// Kịch bản (W-05, P-09, SRS 3.4.3)

/// <summary>SyllabusEdition: bản giáo trình kịch bản được dựng theo, vd. "VJC-VJAA-M-096 · Ban hành 03 / Sửa đổi 00 · 13/03/2026" (Duy 27/11).</summary>
public sealed record ScenarioSummaryDto(
    Guid Id, string Code, string Name, ExerciseGroup ExerciseGroup, Guid VehicleId, string VehicleCode, string MapCode,
    CatalogStatus Status, DateTimeOffset UpdatedAt, string? SyllabusEdition = null)
{
    /// <summary>Thời gian ước tính làm xong kịch bản (phút, Duy 07/12) — thời gian của giai đoạn dùng kịch bản này.</summary>
    public int EstimatedMinutes { get; init; }
}

public sealed record ScenarioObjectiveDto(
    int Order, string Type, string? TargetCode, decimal? ToleranceM, decimal? MaxSpeedKmh, decimal? HeadingToleranceDeg);

public sealed record ScenarioStepDto(
    int Order, int ObjectiveOrder, string Instruction, string? ManualReference, string? HighlightKey, bool Mandatory, string CheckKey);

public sealed record CompletionTolerancesDto(decimal? PositionM, decimal? HeadingDeg);

public enum TriggerKind
{
    TimeSinceStageStart,
    RoutePosition,
    StepReached,
}

public sealed record TriggerDto(TriggerKind Kind, decimal? Seconds = null, string? RoutePositionCode = null, int? StepOrder = null);

/// <summary>Sự cố được phép chèn trong kịch bản + trigger mặc định (BR-10). maxReactionSec: thời gian phản ứng tối đa (giây).</summary>
/// <summary>Mức bắt buộc của một loại lỗi trong kịch bản (BE-RULES).</summary>
public enum RuleRequirement
{
    Required,
    Optional,
    Conditional,
}

/// <summary>Điều kiện để dùng quy tắc CONDITIONAL: đêm / mưa / sương (phải bật đèn pha) hoặc stage có sự cố.</summary>
public enum RuleCondition
{
    NightOrWeather,
    Fault,
}

/// <summary>Loại lỗi chấm được trong kịch bản, lấy theo lỗi bài học Unity thật sự ghi.</summary>
/// <summary>
/// Kèm mẫu quy tắc (sự kiện, cách phát hiện, mức độ, lời nhắc) để client dựng quy tắc mặc định. <c>Penalty</c> = điểm trừ riêng của
/// kịch bản (BE-PENALTY); null thì theo điểm trừ mặc định của score_rules.
/// </summary>
public sealed record ScenarioRuleOptionDto(
    string RuleKey, RuleRequirement Requirement, RuleCondition? Condition,
    string TriggerEvent, AGVS.BLL.Modules.Exercises.Dtos.DetectionMethod DetectionMethod, Severity Severity, string FeedbackMessage,
    int? Penalty = null);

public sealed record ScenarioFaultOptionDto(string FaultCode, TriggerDto DefaultTrigger, int? MaxReactionSec = null);

public sealed record ScenarioDto(
    Guid Id, string Code, string Name, ExerciseGroup ExerciseGroup, Guid VehicleId, string VehicleCode, string MapCode,
    CatalogStatus Status, DateTimeOffset UpdatedAt,
    string Description, string SyllabusCode, string? ManualSection, string? ManualPages,
    IReadOnlyList<string> RouteCodes, IReadOnlyList<string> StartPointCodes,
    IReadOnlyList<ScenarioObjectiveDto> Objectives, IReadOnlyList<ScenarioStepDto> Steps,
    IReadOnlyList<SpeedZoneDto> SpeedZones, CompletionTolerancesDto CompletionTolerances,
    JsonElement? ApronTraffic, IReadOnlyList<ScenarioFaultOptionDto> FaultOptions, IReadOnlyList<ScenarioRuleOptionDto> RuleOptions,
    string RowVersion, string? SyllabusEdition = null, IReadOnlyList<ScenarioStateVariantDto>? StateVariants = null)
{
    /// <summary>Thời gian ước tính làm xong kịch bản (phút, Duy 07/12), gồm cả xử lý sự cố — thời gian của giai đoạn.</summary>
    public int EstimatedMinutes { get; init; }
}

/// <summary>Điểm trừ riêng của một loại lỗi trong kịch bản; null = về điểm trừ mặc định của score_rules.</summary>
public sealed record RulePenaltyEdit(string RuleKey, int? Penalty);

/// <summary>Danh sách đầy đủ điểm trừ riêng của kịch bản (BE-PENALTY): loại lỗi không có trong danh sách về điểm trừ mặc định.</summary>
public sealed record UpdateRulePenaltiesRequest(IReadOnlyList<RulePenaltyEdit> Penalties, string RowVersion);

public sealed record ScenarioStepEdit(int Order, string Instruction, string? ManualReference);

public sealed record UpdateScenarioRequest(
    string Description, IReadOnlyList<ScenarioStepEdit> Steps, IReadOnlyList<SpeedZoneDto> SpeedZones,
    CompletionTolerancesDto? CompletionTolerances, IReadOnlyList<ScenarioFaultOptionDto> FaultOptions, string RowVersion);

public sealed record ListScenariosRequest(Guid? VehicleId = null, ExerciseGroup? ExerciseGroup = null, CatalogStatus? Status = null);
