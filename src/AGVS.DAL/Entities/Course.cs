namespace AGVS.DAL.Entities;

/// <summary>
/// Khoá học (nhận xét hội đồng 12/12/2026, lệch ERD v7.0 có chủ ý: bảng <c>courses</c>): nhóm các lớp cùng đợt đào tạo, vd. K18.
/// Chỉ Training Manager tạo / sửa / kết thúc; mỗi lớp bắt buộc thuộc một khoá (<see cref="TrainingClass.CourseId"/>).
/// Một khoá có thể gồm lớp F4D và F16D; giảng viên vẫn giao bài theo từng lớp.
/// </summary>
public class Course : BaseEntity
{
    /// <summary>Mã ngắn, duy nhất, chữ hoa (vd. K18).</summary>
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public DateOnly? StartsOn { get; set; }
    public DateOnly? EndsOn { get; set; }
    public CourseStatus Status { get; set; } = CourseStatus.Active;
    public uint RowVersion { get; set; }
}
