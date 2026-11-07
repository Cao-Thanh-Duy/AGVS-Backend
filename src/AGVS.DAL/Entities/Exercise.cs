namespace AGVS.DAL.Entities;

/// <summary>Bài tập = kịch bản + điều kiện môi trường, do Instructor soạn.</summary>
public class Exercise : BaseEntity
{
    public required string Title { get; set; }
    public Guid ScenarioId { get; set; }
    public Scenario Scenario { get; set; } = null!;
    public TimeOfDay TimeOfDay { get; set; }
    public Weather Weather { get; set; }
    public Guid CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;
}
