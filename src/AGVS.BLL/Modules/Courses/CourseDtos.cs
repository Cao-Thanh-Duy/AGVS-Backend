using AGVS.BLL.Modules.Results.Dtos;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Courses;

// Schema CourseInput, Course, CourseReport của docs/api/openapi.yaml (contract.53; nhận xét hội đồng 12/12: thực thể Khoá học, báo cáo cấp khoá)

public sealed record CourseInput(string Code, string Name, string? Description, DateOnly? StartsOn, DateOnly? EndsOn, string? RowVersion);

public sealed record CourseDto(
    Guid Id, string Code, string Name, string? Description, DateOnly? StartsOn, DateOnly? EndsOn, CourseStatus Status,
    int ClassCount, int ActiveClassCount, int TraineeCount, DateTimeOffset CreatedAt, string RowVersion);

public sealed record ListCoursesRequest(CourseStatus? Status = null, string? Q = null);

/// <summary>
/// Báo cáo tổng kết khoá học: mỗi lớp một dòng (số học viên, bài giao, ô học viên × bài đã làm / đạt, điểm trung bình) và tổng cả khoá.
/// Ô = một học viên × một bài giao của lớp, điểm theo cách lấy điểm của bài giao (như ma trận tiến độ lớp).
/// Điểm trung bình theo trọng số bài giao; Levels = số học viên theo xếp loại, học viên học nhiều lớp đếm ở từng lớp (contract.56).
/// Giảng viên chỉ thấy lớp của mình trong khoá; Training Manager thấy mọi lớp.
/// </summary>
public sealed record CourseReportDto(
    Guid CourseId, string Code, string Name, CourseStatus Status, DateOnly? StartsOn, DateOnly? EndsOn,
    int ClassCount, int TraineeCount, int AssignmentCount, int CellCount, int AttemptedCount, int PassedCount,
    decimal? AverageScore, int TraineesAllPassed, IReadOnlyList<CourseReportClassDto> Classes,
    LevelCountsDto Levels);

public sealed record CourseReportClassDto(
    Guid ClassId, string Name, string InstructorName, ClassStatus Status, int TraineeCount, int AssignmentCount,
    int CellCount, int AttemptedCount, int PassedCount, decimal? AverageScore, int TraineesAllPassed,
    LevelCountsDto Levels);
