namespace AGVS.DAL.Entities;

/// <summary>Giao bài cho cả lớp (ClassId) hoặc một học viên (TraineeId) — đúng một trong hai.</summary>
public class Assignment : BaseEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public Guid? ClassId { get; set; }
    public TrainingClass? Class { get; set; }
    public Guid? TraineeId { get; set; }
    public User? Trainee { get; set; }
    public DateTimeOffset DueAt { get; set; }
    public Guid AssignedById { get; set; }
    public User AssignedBy { get; set; } = null!;
}
