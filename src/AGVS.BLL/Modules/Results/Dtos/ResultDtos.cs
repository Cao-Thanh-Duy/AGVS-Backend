using AGVS.BLL.Modules.Client;
using AGVS.BLL.Modules.Sessions.Dtos;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Results.Dtos;

// Schema SessionSummary, SessionDetail, PracticeHistory, InProgressSession, TraineeResult(Page), ResultSummary, Dashboard
// của docs/api/openapi.yaml (SRS 3.13.1 – 3.13.3, W-02).

public sealed record SessionSummaryDto(
    Guid SessionId, EnrollmentType Mode, string? TraineeUsername, string? ExerciseName, string? ScenarioCode, DateTimeOffset StartedAt,
    DateTimeOffset? EndedAt, SessionOutcome Outcome, int? Score, bool Late, string? InstructorComment)
{
    /// <summary>Phiên bài giao (contract.70): lớp và khoá học của bài giao, còn cả khi học viên đã rời lớp; null với phiên khác.</summary>
    public string? ClassName { get; init; }
    public string? CourseName { get; init; }
}

/// <summary>
/// Vi phạm trong chi tiết phiên: các field của ViolationRecord kèm điểm trừ chính thức Backend đã tính và lời nhận xét của quy tắc
/// (W-13 hiện quy tắc, phản hồi và phần điểm bị trừ). RuleIndex = vị trí quy tắc trong stage.rules, -1 khi không gắn quy tắc.
/// </summary>
public sealed record SessionViolationDto(
    decimal AtSec, decimal? X, decimal? Z, string MistakeType, Severity Severity, int RuleIndex, int? ProvisionalPenalty,
    string? CollisionObject, decimal? SpeedKmh, decimal? DeviationM, decimal? ReactionTimeSec, int? StepOrder, int Penalty,
    string? FeedbackMessage);

public sealed record SessionDetailStageDto(
    int StageNumber, Guid? ScenarioId, string? ScenarioCode, string? FaultInjected, decimal? FaultTriggeredAtSec, Guid? WeatherPresetId,
    decimal? WeatherChangedAtSec, IReadOnlyList<int> CompletionMet, int? ProvisionalScore, IReadOnlyList<StepProgressRecord> Steps,
    IReadOnlyList<SessionViolationDto> Violations, int Score, StageOutcome Outcome, StageEntry? Entry = null,
    decimal? StartedAtSec = null, decimal? DurationSec = null, int? EstimatedMinutes = null);

public sealed record SessionDetailDto(
    Guid SessionId, EnrollmentType Mode, string? TraineeUsername, string? ExerciseName, string? ScenarioCode, DateTimeOffset StartedAt,
    DateTimeOffset? EndedAt, SessionOutcome Outcome, int? Score, bool Late, string? InstructorComment, TimeOfDay TimeOfDay,
    string? WeatherPresetName, decimal? ReactionTimeSec, string ClientVersion, Guid? ExerciseVersionId, IReadOnlyList<SessionDetailStageDto> Stages,
    bool CanComment = false, IReadOnlyList<SessionAttemptDto>? Attempts = null,
    string? ClassName = null, string? AssignedBy = null, string? CommentedBy = null, DateTimeOffset? CommentedAt = null, int? TimeLimitMin = null,
    IReadOnlyList<PlannedStageDto>? PlannedStages = null)
{
    /// <summary>Khoá học của lớp đã giao bài (contract.70).</summary>
    public string? CourseName { get; init; }

    /// <summary>Hệ số nhóm lỗi của phiên bản bài khi chấm lượt này (contract.52); thiếu nhóm = 1.</summary>
    public IReadOnlyDictionary<string, decimal>? GroupWeights { get; init; }

    /// <summary>Xếp loại điểm của lượt này và % thời gian làm so với ước tính (contract.56); xếp loại thời gian riêng (contract.66).</summary>
    public ProficiencyLevel? Level { get; init; }
    public decimal? TimePct { get; init; }
    public TimeRating? TimeRating { get; init; }
}

/// <summary>
/// contract.44 — mọi giai đoạn của phiên bản bài (kể cả giai đoạn học viên chưa làm tới): W-13 hiện dòng "Chưa làm · 0" và giải thích
/// điểm bài = trung bình mọi giai đoạn, giai đoạn chưa làm tính 0 (contract.43).
/// </summary>
/// <summary>Weight (contract.52): trọng số của giai đoạn trong điểm bài (điểm bài = trung bình có trọng số).</summary>
public sealed record PlannedStageDto(int StageNumber, string? ScenarioCode, int Weight = 1);

/// <summary>
/// Một lượt của cùng học viên × cùng bài (cùng enrollment) — dải "Các lượt làm" ở W-13 (Duy 27/11: học viên làm nhiều lần, nhận xét
/// gắn từng lượt). <see cref="Number"/> đánh từ 1 theo thời gian bắt đầu; <see cref="IsBest"/> = lượt tính điểm (điểm cao nhất, BR-27).
/// </summary>
public sealed record SessionAttemptDto(
    Guid SessionId, int Number, int? Score, SessionOutcome Outcome, DateTimeOffset StartedAt, DateTimeOffset? EndedAt, bool Late,
    bool HasComment, bool IsBest, bool IsLatest);

public sealed record SessionTrackDto(Guid SessionId, IReadOnlyList<TelemetrySampleDto> Samples);

public sealed record CommentSessionRequest(string Comment);

public sealed record LearnedScenarioDto(string ScenarioCode, string ScenarioName, int RunCount, int? BestScore, DateTimeOffset? LastRunAt);

public sealed record PracticeHistoryDto(
    IReadOnlyList<LearnedScenarioDto> LearnedScenarios, IReadOnlyList<ClientExerciseDto> Practice, IReadOnlyList<ClientExerciseDto> Assigned,
    IReadOnlyList<SessionSummaryDto> Sessions);

public sealed record InProgressSessionDto(
    Guid SessionId, string TraineeUsername, string TraineeName, EnrollmentType Mode, string? ExerciseName, string? ScenarioCode,
    int CurrentStage, DateTimeOffset StartedAt, DateTimeOffset LastHeartbeatAt, decimal? ElapsedSec = null);

/// <summary>
/// Một dòng W-12: học viên × bài giao của lớp (<see cref="Kind"/> = ASSIGNED, có lớp + bài giao) hoặc học viên × bài tự luyện
/// không qua lớp (LEARN = Học quy trình, PRACTICE = Luyện tập; <see cref="ClassName"/>, <see cref="AssignmentId"/> null).
/// <see cref="LastSessionId"/> = phiên đã kết thúc gần nhất, <see cref="BestSessionId"/> = lượt điểm cao nhất (bằng điểm thì lượt sau) —
/// W-12 mở lượt này (Duy 27/11: kết quả tính theo điểm cao nhất, BR-27); null khi chưa làm.
/// </summary>
public sealed record TraineeResultDto(
    Guid TraineeId, string TraineeUsername, string TraineeName, string? ClassName, Guid ExerciseId, string ExerciseName, Guid? AssignmentId,
    EnrollmentStatus Status, int AttemptCount, int? BestScore, bool Late, DateTimeOffset? LastAttemptAt, IReadOnlyList<string> FrequentMistakes,
    EnrollmentType Kind = EnrollmentType.Assigned, Guid? LastSessionId = null, Guid? BestSessionId = null,
    string? LatestComment = null, string? CommentedBy = null, DateTimeOffset? CommentedAt = null, Guid? CommentedSessionId = null,
    ProficiencyLevel? Level = null, decimal? TimePct = null, TimeRating? TimeRating = null);

public sealed record TraineeResultPageDto(IReadOnlyList<TraineeResultDto> Items, int Total, int Page, int PageSize);

public sealed record ExercisePassRateDto(Guid ExerciseId, string ExerciseName, decimal PassRate);

public sealed record MistakeFrequencyDto(string MistakeType, int Count);

public sealed record ResultSummaryDto(
    int TraineeCount, decimal? AverageScore, IReadOnlyList<ExercisePassRateDto> PassRateByExercise, IReadOnlyList<MistakeFrequencyDto> FrequentMistakes);

/// <summary>Bộ lọc của W-12; <see cref="From"/>, <see cref="To"/> lọc theo lần làm gần nhất của học viên.</summary>
public sealed record ResultFilter(
    Guid? ClassId = null, Guid? TraineeId = null, Guid? ExerciseId = null, EnrollmentStatus? Outcome = null,
    DateTimeOffset? From = null, DateTimeOffset? To = null, ResultSource Source = ResultSource.All);

/// <summary>Nguồn kết quả W-12: mọi kết quả, chỉ bài giao qua lớp, hoặc chỉ tự luyện ngoài lớp (Học quy trình, Luyện tập).</summary>
public enum ResultSource
{
    All,
    Class,
    Self,
}

/// <summary>
/// Tiến độ lớp (contract.51, hội đồng 12/12: giảng viên phải thấy học viên đã làm những bài nào, tổng bao nhiêu): ma trận học viên × bài giao
/// của một lớp. Ô = kết quả bài giao tính như W-12 (<see cref="AttemptStats"/> theo cách lấy điểm của bài giao). Không đổi CSDL.
/// </summary>
public sealed record ClassProgressDto(
    Guid ClassId, string ClassName, IReadOnlyList<ProgressExerciseDto> Exercises, IReadOnlyList<ProgressTraineeDto> Trainees,
    ClassSummaryDto Summary);

/// <summary>
/// Tổng kết lớp (hội đồng 12/12, contract.56). Điểm trung bình theo trọng số bài giao, trên các ô đã có điểm;
/// <see cref="FinishedTrainees"/> = học viên đã làm hết bài giao, <see cref="PassedTrainees"/> = đạt hết.
/// </summary>
public sealed record ClassSummaryDto(
    int TraineeCount, int AssignmentCount, int FinishedTrainees, int PassedTrainees, decimal? AverageScore, LevelCountsDto Levels);

/// <summary>Số học viên theo xếp loại; <see cref="Unrated"/> = chưa bài nào xếp loại được.</summary>
public sealed record LevelCountsDto(int Excellent, int Good, int Average, int NeedsPractice, int Unrated)
{
    public static LevelCountsDto Of(IEnumerable<ProficiencyLevel?> levels)
    {
        var n = levels.ToLookup(x => x);
        return new LevelCountsDto(n[ProficiencyLevel.Excellent].Count(), n[ProficiencyLevel.Good].Count(), n[ProficiencyLevel.Average].Count(),
            n[ProficiencyLevel.NeedsPractice].Count(), n[null].Count());
    }

    public static LevelCountsDto Sum(IEnumerable<LevelCountsDto> all) => all.Aggregate(new LevelCountsDto(0, 0, 0, 0, 0), (a, b) => new LevelCountsDto(
        a.Excellent + b.Excellent, a.Good + b.Good, a.Average + b.Average, a.NeedsPractice + b.NeedsPractice, a.Unrated + b.Unrated));
}

/// <summary>Một cột: bài giao của lớp (bỏ bài đã huỷ), kèm số học viên đã làm / đạt và điểm trung bình của lớp.</summary>
public sealed record ProgressExerciseDto(
    Guid AssignmentId, Guid ExerciseId, string ExerciseName, short VersionNumber, DateTimeOffset? DueAt, ClassExerciseStatus Status,
    DateTimeOffset AssignedAt, int AttemptedCount, int PassedCount, decimal? AverageScore, int Weight = 1);

/// <summary>
/// Một hàng: học viên của lớp. <see cref="AttemptedCount"/> / <see cref="PassedCount"/> trên <see cref="AssignedCount"/> bài giao;
/// <see cref="SelfLearnCount"/>, <see cref="SelfPracticeCount"/> = số bài học / bài luyện tập tự làm ngoài lớp (chỉ đếm, không có điểm).
/// </summary>
public sealed record ProgressTraineeDto(
    Guid TraineeId, string Username, string FullName, int AssignedCount, int AttemptedCount, int PassedCount, decimal? AverageScore,
    DateTimeOffset? LastAttemptAt, int SelfLearnCount, int SelfPracticeCount, IReadOnlyList<ProgressCellDto> Cells,
    ProficiencyLevel? Level = null, decimal? TimePct = null, TimeRating? TimeRating = null);

/// <summary>Ô học viên × bài giao; <see cref="Score"/> theo cách lấy điểm của bài giao, null khi chưa có lượt có điểm.</summary>
public sealed record ProgressCellDto(
    Guid AssignmentId, EnrollmentStatus Status, int AttemptCount, int? Score, bool Late, DateTimeOffset? LastAttemptAt,
    Guid? BestSessionId, Guid? LastSessionId, ProficiencyLevel? Level = null, decimal? TimePct = null, TimeRating? TimeRating = null);

public sealed record ListResultsRequest(ResultFilter Filter, int Page = 1, int PageSize = 20, string? Sort = null);

public enum ResultExportFormat
{
    Pdf,
    Csv,
}

public sealed record ResultExport(string FileName, string ContentType, byte[] Content);

/// <summary>Ô trang chủ Portal theo vai trò (W-02); ô không thuộc vai trò để null.</summary>
public sealed record DashboardDto(
    UserRole Role, int? ActiveUserCount, string? PublishedClientVersion, int? PendingReviewCount, int? MyDraftCount, int? MyReturnedCount,
    int? MyClassCount, int? OpenAssignmentCount, int? InProgressSessionCount, IReadOnlyList<SessionSummaryDto> RecentSessions,
    // Admin: tổng lượt tải gói Launcher qua /downloads, mọi bản (BE-ADMIN 27/11)
    long? LauncherDownloadCount = null);
