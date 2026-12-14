namespace AGVS.DAL.Entities;

/// <summary>Thành viên lớp (class_members, khoá chính kép). Học viên vào sau vẫn nhận bài đang mở (BR-25).</summary>
public class ClassMember
{
    public Guid ClassId { get; set; }
    public TrainingClass Class { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid AddedById { get; set; }
    public User AddedBy { get; set; } = null!;
    public DateTimeOffset JoinedAt { get; set; } = DateTimeOffset.UtcNow;
}

/// <summary>Bài giao cho lớp (class_exercises): giữ đúng phiên bản lúc giao (BR-26).</summary>
public class ClassExercise : Entity
{
    public Guid ClassId { get; set; }
    public TrainingClass Class { get; set; } = null!;
    public Guid VersionId { get; set; }
    public ExerciseVersion Version { get; set; } = null!;
    public Guid AssignedById { get; set; }
    public User AssignedBy { get; set; } = null!;
    public DateTimeOffset? DueAt { get; set; }
    public ClassExerciseStatus Status { get; set; } = ClassExerciseStatus.Open;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    /// <summary>
    /// Số lượt tối đa mỗi học viên được làm bài giao này (null = không giới hạn). Lệch ERD có chủ ý (Duy 28/11: giao bài có chọn số lần làm).
    /// </summary>
    public short? MaxAttempts { get; set; }
    /// <summary>Cách lấy điểm của bài giao khi học viên làm nhiều lượt (Duy 28/11). Mặc định điểm cao nhất (BR-27).</summary>
    public ScoringMethod ScoringMethod { get; set; } = ScoringMethod.Best;
    /// <summary>Quá hạn nộp vẫn cho làm (lượt ghi trễ) hay khoá bài. Mặc định cho làm như trước (BR-28).</summary>
    public bool AllowLate { get; set; } = true;
    /// <summary>Trọng số của bài trong điểm tổng kết học viên / lớp / khoá, 1 – 10 (hội đồng 12/12, lệch ERD có chủ ý).</summary>
    public short Weight { get; set; } = 1;
}

/// <summary>
/// Đăng ký làm bài (exercise_enrollments): mỗi (người, phiên bản, loại) một dòng. Mọi phiên tập thuộc một enrollment.
/// </summary>
public class ExerciseEnrollment : Entity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid VersionId { get; set; }
    public ExerciseVersion Version { get; set; } = null!;
    public EnrollmentType EnrollmentType { get; set; }
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.NotStarted;
    public int AttemptCount { get; set; }
    public short? BestScore { get; set; }
    public DateTimeOffset? PassedAt { get; set; }
    public bool Late { get; set; }
    public DateTimeOffset? LastAttemptAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<TrainingSession> Sessions { get; set; } = [];
}

/// <summary>
/// Phiên tập (training_sessions). Khoá chính do client sinh (sessionId) để gửi lại không nhân đôi (BR-18a, NFR-11).
/// Điểm và kết quả do server tính lại (BR-17, NFR-26).
/// </summary>
public class TrainingSession
{
    public Guid Id { get; set; }
    public Guid EnrollmentId { get; set; }
    public ExerciseEnrollment Enrollment { get; set; } = null!;
    /// <summary>
    /// Bài giao của lớp mà phiên ASSIGNED làm cho (Duy 28/11: một học viên ở 3 lớp cùng được giao một bài phải làm riêng từng lớp).
    /// Lệch ERD có chủ ý: enrollment ASSIGNED duy nhất theo học viên × phiên bản nên không phân biệt được lớp. Null = phiên không
    /// phải bài giao, hoặc phiên cũ không xác định được lớp (khi đó tính theo mốc giao).
    /// </summary>
    public Guid? ClassExerciseId { get; set; }
    public ClassExercise? ClassExercise { get; set; }
    public Guid? WeatherPresetId { get; set; }
    public WeatherPreset? WeatherPreset { get; set; }
    public EnrollmentType Mode { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? EndedAt { get; set; }
    /// <summary>Heartbeat 30 giây; quá 10 phút không có → ABORTED (BR-41).</summary>
    public DateTimeOffset? LastHeartbeatAt { get; set; }
    /// <summary>
    /// Giai đoạn hiện tại theo heartbeat cuối (W-12 "đang tập"). Lệch ERD có chủ ý: ERD không có cột này, heartbeat cần lưu
    /// để giảng viên biết học viên đang ở stage nào.
    /// </summary>
    public short? CurrentStage { get; set; }
    /// <summary>Giây đã làm theo heartbeat gần nhất (đồng hồ thật từ lúc bắt đầu) — W-12 đang tập (Duy 07/12, lệch ERD có chủ ý).</summary>
    public decimal? ElapsedSec { get; set; }
    public TimeOfDay TimeOfDay { get; set; }
    public SessionOutcome Outcome { get; set; } = SessionOutcome.InProgress;
    public string? EndReason { get; set; }
    public short? Score { get; set; }
    public decimal? ReactionTimeSec { get; set; }
    public bool Late { get; set; }
    public string? InstructorComment { get; set; }
    /// <summary>
    /// Người viết nhận xét và lúc viết (Duy 28/11: W-11 bài đã giao xem được ai nhận xét). Lệch ERD có chủ ý: ERD chỉ có instructor_comment.
    /// </summary>
    public Guid? CommentedById { get; set; }
    public User? CommentedBy { get; set; }
    public DateTimeOffset? CommentedAt { get; set; }
    public required string ClientVersion { get; set; }
    public bool StartedOffline { get; set; }

    public ICollection<SessionStage> Stages { get; set; } = [];
}

/// <summary>Lô telemetry 5 Hz (session_telemetry): khoá (session, sequence), gửi lại cùng khoá thì bỏ qua.</summary>
public class SessionTelemetry
{
    public Guid SessionId { get; set; }
    public TrainingSession Session { get; set; } = null!;
    public int Sequence { get; set; }
    /// <summary>jsonb: [{ t, x, z, heading, speedKmh }].</summary>
    public string Samples { get; set; } = "[]";
    public short SampleCount { get; set; }
    public DateTimeOffset ReceivedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class SessionStage : Entity
{
    public Guid SessionId { get; set; }
    public TrainingSession Session { get; set; } = null!;
    public short StageNumber { get; set; }
    public Guid? ScenarioId { get; set; }
    public Scenario? Scenario { get; set; }
    public string? FaultInjected { get; set; }
    public decimal? FaultTriggeredAtSec { get; set; }
    public Guid? WeatherPresetId { get; set; }
    public WeatherPreset? WeatherPreset { get; set; }
    public decimal? WeatherChangedAtSec { get; set; }
    public short? Score { get; set; }
    public StageOutcome? Outcome { get; set; }
    /// <summary>Unity gửi (GĐ4): null với giai đoạn 1 và phiên cũ (lệch ERD có chủ ý).</summary>
    public StageEntry? Entry { get; set; }
    /// <summary>Giai đoạn bắt đầu ở giây thứ mấy của phiên và làm bao lâu (Unity gửi, Duy 07/12, lệch ERD có chủ ý); null với phiên cũ.</summary>
    public decimal? StartedAtSec { get; set; }
    public decimal? DurationSec { get; set; }

    public ICollection<SessionStepProgress> Steps { get; set; } = [];
    public ICollection<ViolationEvent> Violations { get; set; } = [];
}

public class SessionStepProgress : Entity
{
    public Guid SessionStageId { get; set; }
    public SessionStage SessionStage { get; set; } = null!;
    public Guid StepId { get; set; }
    public ScenarioStep Step { get; set; } = null!;
    public StepState State { get; set; } = StepState.Pending;
    public decimal? PerformedAtSec { get; set; }
}

/// <summary>Lỗi phát hiện trong stage (SRS 3.12.7): thời điểm, vị trí, loại, mức độ, điểm trừ.</summary>
public class ViolationEvent : Entity
{
    public Guid SessionStageId { get; set; }
    public SessionStage SessionStage { get; set; } = null!;
    public Guid? RuleId { get; set; }
    public EvaluationRule? Rule { get; set; }
    public decimal AtSec { get; set; }
    public decimal? X { get; set; }
    public decimal? Z { get; set; }
    public required string MistakeType { get; set; }
    public Severity Severity { get; set; }
    public short Penalty { get; set; }
    public string? Detail { get; set; }
}

/// <summary>Nhật ký kiểm tra (audit_logs, SRS 3.5.5): chỉ ghi thêm, không sửa/xoá; không chứa mật khẩu/token.</summary>
public class AuditLog : Entity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public required string Role { get; set; }
    public required string Action { get; set; }
    public required string TargetType { get; set; }
    public string? TargetId { get; set; }
    public string? Detail { get; set; }
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;
}
