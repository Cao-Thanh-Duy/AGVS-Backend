namespace AGVS.DAL.Entities;

/// <summary>Lớp học, do một Instructor phụ trách (Physical ERD v7.0: classes). Học viên vào lớp qua class_members (module lớp học).</summary>
public class TrainingClass : BaseEntity
{
    /// <summary>Mã 6 ký tự A-Z0-9 để học viên tham gia lớp.</summary>
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public bool JoiningOpen { get; set; } = true;
    public ClassStatus Status { get; set; } = ClassStatus.Active;
    public Guid InstructorId { get; set; }
    public User Instructor { get; set; } = null!;
    /// <summary>Khoá học của lớp (bắt buộc; lớp tạo trước khi có khoá học thuộc "Khoá chung" — <c>ReferenceData.DefaultCourseId</c>).</summary>
    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public uint RowVersion { get; set; }
}
