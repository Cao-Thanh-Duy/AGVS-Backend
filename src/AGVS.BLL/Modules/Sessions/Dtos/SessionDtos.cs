using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Sessions.Dtos;

// Schema StartSessionRequest, SessionHeartbeat, TelemetryBatch, SessionRecord, SessionResult… của docs/api/openapi.yaml (SRS 3.12.10)

public enum EndReason
{
    Completed,
    CriticalMistake,
    TimeLimit,
    Left,
    LoggedOut,
}

public enum StepProgressState
{
    DoneInOrder,
    DoneOutOfOrder,
    Skipped,
    Explained,
}

public sealed record StartSessionRequest(
    Guid SessionId, EnrollmentType Mode, Guid ExerciseVersionId, Guid? AssignmentId, DateTimeOffset StartedAt, TimeOfDay TimeOfDay,
    Guid? WeatherPresetId, string ClientVersion);

public sealed record SessionStartedDto(Guid SessionId, Guid? EnrollmentId, EnrollmentType Mode, SessionOutcome Outcome, bool Late);

public sealed record SessionHeartbeat(DateTimeOffset SentAt, int CurrentStage, decimal? ElapsedSec);

public sealed record TelemetrySampleDto(decimal T, decimal X, decimal Z, decimal Heading, decimal SpeedKmh);

public sealed record TelemetryBatch(Guid SessionId, int Sequence, IReadOnlyList<TelemetrySampleDto> Samples);

public sealed record StepProgressRecord(int StepOrder, StepProgressState State, decimal? PerformedAtSec);

/// <summary>
/// Vi phạm client ghi nhận. Điểm trừ và mức độ do Backend tính lại từ quy tắc của stage (BR-17, NFR-26); ProvisionalPenalty chỉ để đối chiếu.
/// MistakeType = rule_key của score_rules.
/// </summary>
public sealed record ViolationRecord(
    decimal AtSec, decimal? X, decimal? Z, string MistakeType, Severity Severity, int RuleIndex, int? ProvisionalPenalty,
    string? CollisionObject, decimal? SpeedKmh, decimal? DeviationM, decimal? ReactionTimeSec, int? StepOrder);

public sealed record SessionStageRecord(
    int StageNumber, Guid? ScenarioId, string? FaultInjected, decimal? FaultTriggeredAtSec, Guid? WeatherPresetId, decimal? WeatherChangedAtSec,
    IReadOnlyList<int> CompletionMet, int? ProvisionalScore, IReadOnlyList<StepProgressRecord> Steps, IReadOnlyList<ViolationRecord> Violations,
    StageEntry? Entry = null, decimal? StartedAtSec = null, decimal? DurationSec = null);

public sealed record SessionRecord(
    Guid SessionId, EnrollmentType Mode, Guid ExerciseVersionId, Guid? AssignmentId, DateTimeOffset StartedAt, DateTimeOffset EndedAt,
    EndReason EndReason, bool StartedOffline, TimeOfDay TimeOfDay, Guid? WeatherPresetId, decimal? ReactionTimeSec, int? ProvisionalScore,
    string ClientVersion, int TelemetryBatchCount, IReadOnlyList<SessionStageRecord> Stages);

public sealed record StageResultDto(int StageNumber, int Score, StageOutcome Outcome);

public sealed record EnrollmentInfoDto(
    Guid? EnrollmentId, EnrollmentType Type, EnrollmentStatus Status, int AttemptCount, int? BestScore, DateTimeOffset? PassedAt, bool Late,
    DateTimeOffset? LastAttemptAt);

/// <summary>Kết quả chính thức sau khi Backend chấm lại (BR-17); thay cho điểm tạm của client trên S-06.</summary>
public sealed record SessionResultDto(
    Guid SessionId, SessionOutcome Outcome, int Score, bool Late, IReadOnlyList<StageResultDto> Stages, EnrollmentInfoDto? Enrollment);
