namespace AGVS.DAL.Entities;

/// <summary>Lớp học, do một Instructor phụ trách.</summary>
public class TrainingClass : BaseEntity
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public Guid? InstructorId { get; set; }
    public User? Instructor { get; set; }
    public ICollection<User> Trainees { get; set; } = [];
}
