using AGVS.BLL.Common;
using AGVS.BLL.Modules.Results;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Classes.Dtos;

// Schema ClassInput, TrainingClass, ClassMember, ClassInfo, Assignment… của docs/api/openapi.yaml (W-10, W-11, P-11, P-12, P-15; SRS 3.7)

public sealed record ClassInput(string Name, string? Description, bool JoiningOpen, string? RowVersion);

public sealed record TrainingClassDto(
    Guid Id, string Name, string? Description, string ClassCode, bool JoiningOpen, ClassStatus Status, string InstructorUsername,
    int MemberCount, int OpenAssignmentCount, DateTimeOffset CreatedAt, string RowVersion);

public sealed record ClassPageDto(IReadOnlyList<TrainingClassDto> Items, int Total, int Page, int PageSize);

public sealed record ListClassesRequest(int Page = 1, int PageSize = 20, string? Q = null, ClassStatus? Status = null);

public sealed record ClassMemberDto(Guid UserId, string Username, string FullName, DateTimeOffset JoinedAt, string AddedBy);

public sealed record AddMembersRequest(IReadOnlyList<string> Usernames);

/// <summary>Tóm tắt thêm hàng loạt (MSG-32): tên đã thêm và từng tên bị bỏ qua kèm lý do.</summary>
public sealed record AddMembersResultDto(IReadOnlyList<string> Added, IReadOnlyList<ErrorDetail> Skipped);

public sealed record ClassCodeRequest(string ClassCode);

public sealed record ClassInfoDto(Guid Id, string Name, string InstructorName, DateTimeOffset? JoinedAt);

public sealed record AssignExerciseRequest(Guid ExerciseId, DateTimeOffset? DueAt);

public sealed record UpdateAssignmentRequest(DateTimeOffset? DueAt);

public sealed record AssignmentDto(
    Guid Id, Guid ClassId, Guid ExerciseId, string ExerciseName, Guid ExerciseVersionId, int VersionNumber, DateTimeOffset? DueAt,
    ClassExerciseStatus Status, string AssignedBy, DateTimeOffset CreatedAt, int TraineeCount, int PassedCount);

/// <summary>Bài được giao còn mở của một học viên — nguồn cho /client/exercises (BE-09) và màn S-04.</summary>
public sealed record TraineeAssignmentDto(
    Guid AssignmentId, Guid ClassId, string ClassName, Guid ExerciseId, string ExerciseName, Guid ExerciseVersionId, int VersionNumber,
    DateTimeOffset? DueAt, EnrollmentStatus Status, DateTimeOffset? AssignedAt = null, AttemptStats? Attempts = null);
