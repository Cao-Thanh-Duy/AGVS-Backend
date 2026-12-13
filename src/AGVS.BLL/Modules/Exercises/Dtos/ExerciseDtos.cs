using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Exercises.Dtos;

// Schema ExerciseVersionInput, ExerciseVersion, ExerciseSummary… của docs/api/openapi.yaml (W-07, W-08, W-09, P-10; SRS 3.6.1 – 3.6.4)

public enum AttachedAtStart
{
    None,
    Dolly,
    Towbar,
    TowbarAndAircraft,
}

public enum DetectionMethod
{
    Threshold,
    Duration,
    Zone,
    Step,
    Contact,
    ReactionTime,
    Position,
}

public enum CompletionType
{
    StepSequence,
    RouteFollowed,
    FinalPosition,
    SafetyCondition,
    WithinTimeLimit,
}

/// <summary>Quy tắc chấm của stage. kind MISTAKE bắt buộc mistakeType (= rule_key của score_rules); REACTION: phản ứng với sự cố.</summary>
public sealed record EvaluationRuleDto(
    RuleKind Kind, string? MistakeType, string TriggerEvent, DetectionMethod DetectionMethod,
    decimal? ThresholdValue, decimal? DurationSec, string? ZoneCode, int? StepOrder,
    Severity Severity, int Penalty, string FeedbackMessage, string Source)
{
    /// <summary>Nhóm lỗi của loại lỗi (SAFETY, PROCEDURE, DRIVING, TIME) — chỉ đọc.</summary>
    public string? Group { get; init; }
    /// <summary>Điểm trừ thật = Penalty × hệ số nhóm của phiên bản (chỉ đọc, contract.52).</summary>
    public int? WeightedPenalty { get; init; }
}

public sealed record CompletionConditionDto(CompletionType Type, string? TargetCode, decimal? ToleranceM, string? SafetyCheckKey, string FeedbackWhenMissed);

public sealed record StageFaultDto(string FaultCode, TriggerDto Trigger);

public sealed record WeatherChangeDto(Guid PresetId, TriggerDto Trigger);

public sealed record ExerciseStageDto(
    int StageNumber, Guid ScenarioId, string? StartPointCode, bool? EngineRunningAtStart, AttachedAtStart? AttachedAtStart,
    string RouteCode, string? EndPointCode, IReadOnlyList<int> RequiredStepOrders, StageFaultDto? Fault,
    Guid StartWeatherPresetId, WeatherChangeDto? WeatherChange,
    IReadOnlyList<EvaluationRuleDto> Rules, IReadOnlyList<CompletionConditionDto> CompletionConditions, string? Branch = null,
    int? Weight = null);

/// <summary>
/// Cuối giai đoạn FromStage có khớp đầu giai đoạn ToStage không (GĐ2, chỉ cảnh báo). FromBranch / ToBranch: nhánh đã dùng để so —
/// tác giả để trống nhánh thì là nhánh gợi ý (khớp nhất).
/// </summary>
public sealed record StageContinuityDto(int FromStage, int ToStage, bool Matches, IReadOnlyList<string> Differences, string? FromBranch, string? ToBranch);

public sealed record ExerciseVersionInput(
    string Name, string LearningObjective, string? ReferenceProcedure, TimeOfDay TimeOfDay, int TimeLimitMin, decimal SpeedLimitKmh,
    int PassThreshold, IReadOnlyList<ExerciseStageDto> Stages, string? RowVersion);

public sealed record ExerciseVersionSummaryDto(
    Guid Id, Guid ExerciseId, string ExerciseName, int VersionNumber, VersionStatus Status, string AuthorUsername,
    DateTimeOffset? SubmittedAt, string? ReviewedBy, DateTimeOffset? ReviewedAt, string? ReturnReason, DateTimeOffset? RetiredAt);

public sealed record ExerciseVersionDto(
    Guid Id, Guid ExerciseId, string ExerciseName, int VersionNumber, VersionStatus Status, string AuthorUsername,
    DateTimeOffset? SubmittedAt, string? ReviewedBy, DateTimeOffset? ReviewedAt, string? ReturnReason, DateTimeOffset? RetiredAt,
    string Name, string LearningObjective, string ReferenceProcedure, TimeOfDay TimeOfDay, int TimeLimitMin, decimal SpeedLimitKmh,
    int PassThreshold, IReadOnlyList<ExerciseStageDto> Stages, string RowVersion, IReadOnlyList<StageContinuityDto>? Continuity = null)
{
    /// <summary>Họ tên người soạn (contract.39, Duy 06/12): Portal ghi dưới tên bài ở trình soạn / duyệt bài.</summary>
    public string? AuthorName { get; init; }
    /// <summary>Hệ số nhóm lỗi chụp lúc lưu phiên bản (contract.52); thiếu nhóm = 1.</summary>
    public IReadOnlyDictionary<string, decimal>? GroupWeights { get; init; }
}

/// <summary>OutdatedSyllabus: kịch bản của bài theo bản giáo trình đã có bản mới hơn (Duy 27/11) — Web gắn nhãn "Theo giáo trình cũ".</summary>
public sealed record ExerciseSummaryDto(
    Guid Id, string Code, string Name, string VehicleCode, ExercisePurpose Purpose, bool IsPredefined, string OwnerUsername,
    VersionStatus Status, Guid? CurrentApprovedVersionId, int StageCount, DateTimeOffset UpdatedAt, bool OutdatedSyllabus = false,
    string? OwnerName = null, int? DraftIssueCount = null, int VersionNumber = 0, int? CurrentApprovedVersionNumber = null);

public sealed record ExerciseDetailDto(
    Guid Id, string Code, string Name, string VehicleCode, ExercisePurpose Purpose, bool IsPredefined, string OwnerUsername,
    VersionStatus Status, Guid? CurrentApprovedVersionId, int StageCount, DateTimeOffset UpdatedAt,
    ExerciseVersionDto? CurrentApprovedVersion, ExerciseVersionDto LatestVersion);

public sealed record ExercisePageDto(IReadOnlyList<ExerciseSummaryDto> Items, int Total, int Page, int PageSize);

public sealed record ExerciseVersionPageDto(IReadOnlyList<ExerciseVersionSummaryDto> Items, int Total, int Page, int PageSize);

public sealed record ListExercisesRequest(
    int Page = 1, int PageSize = 20, string? Sort = null, string? Q = null, Guid? VehicleId = null, VersionStatus? Status = null,
    bool? Mine = null, bool? Predefined = null, ExercisePurpose? Purpose = null);

/// <summary>Continuity: cảnh báo liền mạch giữa các giai đoạn — không làm Valid = false.</summary>
public sealed record ExerciseValidationResultDto(bool Valid, IReadOnlyList<ErrorDetail> Problems, IReadOnlyList<StageContinuityDto>? Continuity = null);

public sealed record SubmitRequest(string? Note);

public enum ReviewDecision
{
    Approve,
    Return,
}

public sealed record ReviewDecisionRequest(ReviewDecision Decision, string? Reason);

public sealed record RetireRequest(string? Reason);

public sealed record DuplicateExerciseRequest(string Name);
