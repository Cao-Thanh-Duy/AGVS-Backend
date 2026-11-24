using System.Text.Json;

using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Catalog.Dtos;

// Schema Vehicle, VehicleDetail, VehicleComponent… của docs/api/openapi.yaml (W-04, P-08, SRS 3.4.1 – 3.4.2)

public sealed record VehicleDto(
    Guid Id, string Code, string Name, VehicleKind Category, string? Manufacturer, string ModelAssetKey, string? SyllabusCode, CatalogStatus Status);

public sealed record SpecificationItemDto(string Label, string Value, string? ManualSection);

public sealed record VehicleComponentDto(
    Guid Id, string? Code, string Name, string Location, string Zone, string Function, string? Operation, string? Inspection,
    string? SafetyNote, string HighlightKey, int DisplayOrder, CatalogStatus Status);

public sealed record VehicleDetailDto(
    Guid Id, string Code, string Name, VehicleKind Category, string? Manufacturer, string ModelAssetKey, string? SyllabusCode, CatalogStatus Status,
    IReadOnlyList<SpecificationItemDto> Specifications, string? Guidelines, IReadOnlyList<VehicleComponentDto> Components, string RowVersion);

public sealed record UpdateVehicleRequest(
    string Name, string? Manufacturer, IReadOnlyList<SpecificationItemDto> Specifications, string? Guidelines, string RowVersion);

public sealed record SetActiveStatusRequest(CatalogStatus Status);

public sealed record VehicleComponentInput(
    string? Code, string Name, string Location, string Zone, string Function, string? Operation, string? Inspection,
    string? SafetyNote, string HighlightKey, int DisplayOrder);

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

public sealed record ScenarioSummaryDto(
    Guid Id, string Code, string Name, ExerciseGroup ExerciseGroup, Guid VehicleId, string VehicleCode, string MapCode,
    CatalogStatus Status, DateTimeOffset UpdatedAt);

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
public sealed record ScenarioFaultOptionDto(string FaultCode, TriggerDto DefaultTrigger, int? MaxReactionSec = null);

public sealed record ScenarioDto(
    Guid Id, string Code, string Name, ExerciseGroup ExerciseGroup, Guid VehicleId, string VehicleCode, string MapCode,
    CatalogStatus Status, DateTimeOffset UpdatedAt,
    string Description, string SyllabusCode, string? ManualSection, string? ManualPages,
    IReadOnlyList<string> RouteCodes, IReadOnlyList<string> StartPointCodes,
    IReadOnlyList<ScenarioObjectiveDto> Objectives, IReadOnlyList<ScenarioStepDto> Steps,
    IReadOnlyList<SpeedZoneDto> SpeedZones, CompletionTolerancesDto CompletionTolerances,
    JsonElement? ApronTraffic, IReadOnlyList<ScenarioFaultOptionDto> FaultOptions, string RowVersion);

public sealed record ScenarioStepEdit(int Order, string Instruction, string? ManualReference);

public sealed record UpdateScenarioRequest(
    string Description, IReadOnlyList<ScenarioStepEdit> Steps, IReadOnlyList<SpeedZoneDto> SpeedZones,
    CompletionTolerancesDto? CompletionTolerances, IReadOnlyList<ScenarioFaultOptionDto> FaultOptions, string RowVersion);

public sealed record ListScenariosRequest(Guid? VehicleId = null, ExerciseGroup? ExerciseGroup = null, CatalogStatus? Status = null);
