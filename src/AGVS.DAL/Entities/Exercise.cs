namespace AGVS.DAL.Entities;

/// <summary>
/// Bài tập (exercises). Không lưu xe: xe là xe của kịch bản các stage (BR-37). Nội dung nằm ở các phiên bản.
/// </summary>
public class Exercise : Entity
{
    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;
    /// <summary>Phiên bản hiện hành dùng cho giao bài mới (BR-20).</summary>
    public Guid? CurrentVersionId { get; set; }
    public ExerciseVersion? CurrentVersion { get; set; }
    /// <summary>Ví dụ EX03-F16D-PushbackHoanChinh (ERD ghi varchar(16); nới 32 cho mã mới).</summary>
    public required string Code { get; set; }
    public required string Name { get; set; }
    public ExercisePurpose Purpose { get; set; } = ExercisePurpose.Custom;
    public bool IsPredefined { get; set; }
    public ExerciseStatus Status { get; set; } = ExerciseStatus.Active;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<ExerciseVersion> Versions { get; set; } = [];
}

/// <summary>Phiên bản bài tập: READY / PUBLISHED thì bất biến (BR-20), sửa tạo phiên bản DRAFT mới.</summary>
public class ExerciseVersion : Entity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public short VersionNumber { get; set; }
    public Guid? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
    public Guid? RetiredById { get; set; }
    public User? RetiredBy { get; set; }
    public required string LearningObjective { get; set; }
    public required string ReferenceProcedure { get; set; }
    public TimeOfDay TimeOfDay { get; set; }
    public short TimeLimitMin { get; set; }
    public decimal SpeedLimitKmh { get; set; }
    public short PassThreshold { get; set; } = 80;
    /// <summary>Bản chụp hệ số nhóm lỗi lúc lưu bản nháp, vd. {"SAFETY":1.5} (thiếu = 1); bản đã duyệt giữ nguyên (BR-20). Lệch ERD có chủ ý.</summary>
    public string GroupWeights { get; set; } = "{}";
    public VersionStatus Status { get; set; } = VersionStatus.Draft;
    public DateTimeOffset? SubmittedAt { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }
    public string? ReturnReason { get; set; }
    public DateTimeOffset? RetiredAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public uint RowVersion { get; set; }

    public ICollection<ExerciseStage> Stages { get; set; } = [];
}

/// <summary>Stage = một kịch bản trong bài, tuỳ chỉnh trong phạm vi kịch bản cho phép (SRS 3.6.1).</summary>
public class ExerciseStage : Entity
{
    public Guid VersionId { get; set; }
    public ExerciseVersion Version { get; set; } = null!;
    public short StageNumber { get; set; }
    public Guid ScenarioId { get; set; }
    public Scenario Scenario { get; set; } = null!;
    public Guid StartWeatherPresetId { get; set; }
    public WeatherPreset StartWeatherPreset { get; set; } = null!;
    public Guid? ChangeWeatherPresetId { get; set; }
    public WeatherPreset? ChangeWeatherPreset { get; set; }
    public string? StartPointCode { get; set; }
    public string? StartCondition { get; set; }
    public required string RouteCode { get; set; }
    public string? EndPointCode { get; set; }
    /// <summary>smallint[]: các bước tuỳ chọn của kịch bản được đánh dấu bắt buộc.</summary>
    public short[] RequiredStepOrders { get; set; } = [];
    public string? FaultCode { get; set; }
    public string? FaultTrigger { get; set; }
    public string? WeatherChangeTrigger { get; set; }
    public string CompletionConditions { get; set; } = "[]";
    /// <summary>Nhánh của kịch bản (vd. "TIẾN · có ULD", "THÁO"); null = Unity chọn theo giai đoạn trước (lệch ERD có chủ ý).</summary>
    public string? Branch { get; set; }
    /// <summary>Trọng số của giai đoạn trong điểm bài (điểm bài = trung bình có trọng số); khoảng do Training Manager đặt. Lệch ERD có chủ ý.</summary>
    public short Weight { get; set; } = 1;

    public ICollection<EvaluationRule> Rules { get; set; } = [];
}

/// <summary>Quy tắc chấm của stage (SRS 3.6.2, BR-24): penalty trong khoảng của score_rules.</summary>
public class EvaluationRule : Entity
{
    public Guid StageId { get; set; }
    public ExerciseStage Stage { get; set; } = null!;
    /// <summary>Bắt buộc khi Kind = Mistake (check constraint).</summary>
    public Guid? ScoreRuleId { get; set; }
    public ScoreRule? ScoreRule { get; set; }
    public short RuleOrder { get; set; }
    public RuleKind Kind { get; set; } = RuleKind.Mistake;
    public required string TriggerEvent { get; set; }
    public required string DetectionMethod { get; set; }
    public string Parameters { get; set; } = "{}";
    public Severity Severity { get; set; }
    public short Penalty { get; set; }
    public required string FeedbackMessage { get; set; }
    /// <summary>Mục giáo trình hoặc "prototype value".</summary>
    public required string Source { get; set; }
}
