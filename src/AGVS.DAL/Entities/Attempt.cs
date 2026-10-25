namespace AGVS.DAL.Entities;

/// <summary>Một lượt tập trong Unity. Telemetry sẽ lưu ở bảng PostgreSQL riêng (jsonb, khoá Id + sequence) khi làm module phiên tập.</summary>
public class Attempt : BaseEntity
{
    public Guid TraineeId { get; set; }
    public User Trainee { get; set; } = null!;
    public Guid ScenarioId { get; set; }
    public Scenario Scenario { get; set; } = null!;
    public Guid? AssignmentId { get; set; }
    public Assignment? Assignment { get; set; }
    public TimeOfDay TimeOfDay { get; set; }
    public Weather Weather { get; set; }
    public TrainingMode Mode { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? FinishedAt { get; set; }
    /// <summary>Điểm do Backend chấm lại (null khi chưa xong).</summary>
    public decimal? Score { get; set; }
    public bool? Passed { get; set; }
    public int ViolationCount { get; set; }
}
