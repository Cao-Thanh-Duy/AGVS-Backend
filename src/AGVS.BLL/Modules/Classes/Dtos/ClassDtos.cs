using AGVS.BLL.Common;
using AGVS.BLL.Modules.Results;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Classes.Dtos;

// Schema ClassInput, TrainingClass, ClassMember, ClassInfo, Assignment… của docs/api/openapi.yaml (W-10, W-11, P-11, P-12, P-15; SRS 3.7)

/// <param name="CourseId">Khoá học của lớp (contract.53): bắt buộc khi tạo; khi sửa bỏ trống = giữ khoá cũ.</param>
/// <param name="Planned">Tạo lớp ở trạng thái Sắp mở (contract.56); chỉ xét khi tạo.</param>
public sealed record ClassInput(string Name, string? Description, bool JoiningOpen, string? RowVersion, Guid? CourseId = null, bool Planned = false);

public sealed record TrainingClassDto(
    Guid Id, string Name, string? Description, string ClassCode, bool JoiningOpen, ClassStatus Status, string InstructorUsername, string InstructorName,
    int MemberCount, int OpenAssignmentCount, DateTimeOffset CreatedAt, string RowVersion, Guid CourseId, string CourseCode, string CourseName);

public sealed record ClassPageDto(IReadOnlyList<TrainingClassDto> Items, int Total, int Page, int PageSize);

public sealed record ListClassesRequest(int Page = 1, int PageSize = 20, string? Q = null, ClassStatus? Status = null, Guid? CourseId = null);

public sealed record ClassMemberDto(Guid UserId, string Username, string FullName, DateTimeOffset JoinedAt, string AddedBy);

public sealed record AddMembersRequest(IReadOnlyList<string> Usernames);

/// <summary>Tóm tắt thêm hàng loạt (MSG-32): tên đã thêm và từng tên bị bỏ qua kèm lý do.</summary>
public sealed record AddMembersResultDto(IReadOnlyList<string> Added, IReadOnlyList<ErrorDetail> Skipped);

public sealed record ClassCodeRequest(string ClassCode);

public sealed record ClassInfoDto(Guid Id, string Name, string InstructorName, DateTimeOffset? JoinedAt, Guid? CourseId = null, string? CourseName = null);

/// <summary>
/// Duy 28/11: số lượt tối đa (1 – 20, null = không giới hạn), cách lấy điểm (mặc định cao nhất), cho làm khi quá hạn (mặc định có).
/// Duy 10/12 (contract.49): <c>VersionId</c> chọn một phiên bản đã duyệt (READY / PUBLISHED) của bài; bỏ trống = phiên bản hiện hành.
/// </summary>
public sealed record AssignExerciseRequest(
    Guid ExerciseId, DateTimeOffset? DueAt, int? MaxAttempts = null, ScoringMethod? ScoringMethod = null, bool? AllowLate = null,
    Guid? VersionId = null, int? Weight = null);

/// <summary>Đổi hạn nộp và tuỳ chọn: MaxAttempts null = không giới hạn; ScoringMethod / AllowLate / Weight null = giữ nguyên.</summary>
public sealed record UpdateAssignmentRequest(DateTimeOffset? DueAt, int? MaxAttempts = null, ScoringMethod? ScoringMethod = null, bool? AllowLate = null,
    int? Weight = null);

public sealed record AssignmentDto(
    Guid Id, Guid ClassId, Guid ExerciseId, string ExerciseName, Guid ExerciseVersionId, int VersionNumber, DateTimeOffset? DueAt,
    ClassExerciseStatus Status, string AssignedBy, DateTimeOffset CreatedAt, int TraineeCount, int PassedCount,
    int? MaxAttempts = null, ScoringMethod ScoringMethod = ScoringMethod.Best, bool AllowLate = true, int Weight = 1);

/// <summary>Bài được giao còn mở của một học viên — nguồn cho /client/exercises (BE-09) và màn S-04.</summary>
public sealed record TraineeAssignmentDto(
    Guid AssignmentId, Guid ClassId, string ClassName, Guid ExerciseId, string ExerciseName, Guid ExerciseVersionId, int VersionNumber,
    DateTimeOffset? DueAt, EnrollmentStatus Status, DateTimeOffset? AssignedAt = null, AttemptStats? Attempts = null,
    int? MaxAttempts = null, ScoringMethod ScoringMethod = ScoringMethod.Best, bool AllowLate = true, string? CourseName = null);
