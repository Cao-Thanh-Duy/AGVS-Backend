using AGVS.BLL.Common;
using AGVS.BLL.Modules.Classes.Dtos;
using AGVS.BLL.Modules.Exercises;
using AGVS.BLL.Modules.Results;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Modules.Classes;

/// <summary>
/// Giao bài cho lớp (SRS 3.7.2; UC-18; SDD §6.5): chỉ giao phiên bản READY hoặc PUBLISHED hiện hành (BR-26), tạo enrollment ASSIGNED
/// cho mọi học viên của lớp. Bài giao OPEN → CANCELLED khi huỷ (ẩn với học viên, giữ các phiên đã ghi).
/// </summary>
public interface IAssignmentService
{
    Task<IReadOnlyList<AssignmentDto>> ListAsync(Guid actorId, Guid classId, CancellationToken ct = default);
    Task<AssignmentDto> AssignAsync(Guid actorId, Guid classId, AssignExerciseRequest request, CancellationToken ct = default);
    Task<AssignmentDto> UpdateAsync(Guid actorId, Guid assignmentId, UpdateAssignmentRequest request, CancellationToken ct = default);
    Task<AssignmentDto> CancelAsync(Guid actorId, Guid assignmentId, CancellationToken ct = default);
    Task<IReadOnlyList<TraineeAssignmentDto>> ListForTraineeAsync(Guid userId, CancellationToken ct = default);
}

public sealed class AssignmentService(
    IClassRepository classes,
    IExerciseRepository exercises,
    IUserRepository users,
    IUnitOfWork uow,
    IAuditTrail audit,
    TimeProvider clock) : IAssignmentService
{
    public async Task<IReadOnlyList<AssignmentDto>> ListAsync(Guid actorId, Guid classId, CancellationToken ct = default)
    {
        await LoadManagedClass(actorId, classId, ct);
        var memberIds = await MemberIds(classId, ct);
        var result = new List<AssignmentDto>();
        foreach (var a in await classes.ListAssignmentsAsync(classId, ct))
            result.Add(await ToDtoAsync(a, memberIds, ct));
        return result;
    }

    public async Task<AssignmentDto> AssignAsync(Guid actorId, Guid classId, AssignExerciseRequest request, CancellationToken ct = default)
    {
        var (actor, cls) = await LoadManagedClass(actorId, classId, ct);
        ClassSupport.EnsureCanAssign(actor, cls);
        if (cls.Status != ClassStatus.Active)
            throw new AppException(ErrorCodes.InvalidState, cls.Status == ClassStatus.Planned
                ? "Lớp chưa bắt đầu, bấm Bắt đầu lớp rồi mới giao bài" : "Lớp đã kết thúc, không giao bài được", AppErrorKind.BusinessRule);
        var now = clock.GetUtcNow();
        EnsureDueInFuture(request.DueAt, now);
        EnsureMaxAttempts(request.MaxAttempts);
        EnsureWeight(request.Weight);

        var exercise = await exercises.GetAsync(request.ExerciseId, ct) ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy bài tập", AppErrorKind.NotFound);
        // Duy 27/11: chỉ giao bài tập (luyện tập / tự soạn). Bài học LEARN chạy ở chế độ học, kết quả không vào bài giao (W-12 không hiện)
        if (exercise.Purpose == ExercisePurpose.Learn)
            throw new AppException(ErrorCodes.ValidationFailed, "Bài học quy trình không giao được cho lớp — chọn bài luyện tập hoặc bài tự soạn.", AppErrorKind.BadRequest)
            { Details = [new ErrorDetail("exerciseId", "Không giao được bài học quy trình")] };
        // BR-26 (MSG-55): chỉ giao phiên bản READY hoặc PUBLISHED. Mặc định là bản hiện hành (BR-20: bản nháp mới hơn không được giao);
        // Duy 10/12 (contract.49): giảng viên chọn được một phiên bản đã duyệt cũ hơn của bài — bản bị trả lại, nháp, chờ duyệt, đã ngừng thì không
        var version = request.VersionId is { } versionId
            ? exercise.Versions.FirstOrDefault(v => v.Id == versionId)
                ?? throw new AppException(ErrorCodes.ValidationFailed, "Phiên bản không thuộc bài này", AppErrorKind.BadRequest)
                { Details = [new ErrorDetail("versionId", "Phiên bản không thuộc bài này")] }
            : ExerciseService.CurrentApproved(exercise);
        if (version is null || !ExerciseService.IsApproved(version.Status))
            throw new AppException(ErrorCodes.ExerciseNotReady, "Chỉ giao được phiên bản đã duyệt (READY hoặc PUBLISHED)", AppErrorKind.BusinessRule);
        // Duy 06/12: giảng viên giao bài của mình hoặc bài đã đăng; bài READY của người khác không hiện với giảng viên (xét theo phiên bản được chọn)
        if (actor.Role == UserRole.Instructor && exercise.OwnerId != actor.Id && version.Status != VersionStatus.Published)
            throw new AppException(ErrorCodes.Forbidden, "Bạn chỉ giao được bài của mình hoặc bài đã đăng", AppErrorKind.Forbidden);
        var memberIds = await MemberIds(cls.Id, ct);
        if (memberIds.Count == 0)
            throw new AppException(ErrorCodes.ClassEmpty, "Lớp chưa có học viên", AppErrorKind.BusinessRule); // MSG-18

        var assignment = await classes.FindAssignmentAsync(cls.Id, version.Id, ct);
        if (assignment is { Status: ClassExerciseStatus.Open })
            throw new AppException(ErrorCodes.Duplicate, "Bài này đã được giao cho lớp", AppErrorKind.Conflict) { Details = [new ErrorDetail("exerciseId", "Đã giao")] };
        if (assignment is null)
        {
            assignment = new ClassExercise { Id = Guid.CreateVersion7(), ClassId = cls.Id, VersionId = version.Id, CreatedAt = now };
            classes.Add(assignment);
        }
        // Khoá duy nhất (lớp, phiên bản): giao lại bài đã huỷ / đã đóng thì mở lại chính dòng đó
        assignment.Class = cls;
        assignment.Version = version;
        assignment.AssignedById = actor.Id;
        assignment.AssignedBy = actor;
        assignment.DueAt = request.DueAt;
        assignment.Status = ClassExerciseStatus.Open;
        assignment.MaxAttempts = (short?)request.MaxAttempts;
        assignment.ScoringMethod = request.ScoringMethod ?? ScoringMethod.Best;
        assignment.AllowLate = request.AllowLate ?? true;
        assignment.Weight = (short)(request.Weight ?? 1);

        await ClassSupport.EnsureAssignedEnrollmentsAsync(classes, now, memberIds, [assignment], ct);
        audit.Record(actor, AuditActions.ExerciseAssigned, "CLASS_EXERCISE", assignment.Id.ToString(),
            new
            {
                Class = cls.Name,
                Exercise = exercise.Code,
                version.VersionNumber,
                request.DueAt,
                Trainees = memberIds.Count,
                assignment.MaxAttempts,
                ScoringMethod = assignment.ScoringMethod.ToString(),
                assignment.AllowLate,
                assignment.Weight,
            });
        try
        {
            await uow.SaveChangesAsync(ct);
        }
        catch (UniqueViolationException)
        {
            // Hai yêu cầu giao cùng bài cùng lúc: bản sau vấp khoá (lớp, phiên bản) → như đã giao, không 500
            throw new AppException(ErrorCodes.Duplicate, "Bài này đã được giao cho lớp", AppErrorKind.Conflict) { Details = [new ErrorDetail("exerciseId", "Đã giao")] };
        }
        return await ToDtoAsync(assignment, memberIds, ct);
    }

    public async Task<AssignmentDto> UpdateAsync(Guid actorId, Guid assignmentId, UpdateAssignmentRequest request, CancellationToken ct = default)
    {
        var (actor, assignment) = await LoadManagedAssignment(actorId, assignmentId, ct);
        ClassSupport.EnsureCanAssign(actor, assignment.Class);
        if (assignment.Status != ClassExerciseStatus.Open)
            throw new AppException(ErrorCodes.InvalidState, "Chỉ đổi hạn được bài giao đang mở", AppErrorKind.BusinessRule);
        // hạn cũ đã qua mà không đổi thì vẫn lưu được tuỳ chọn khác
        if (request.DueAt != assignment.DueAt) EnsureDueInFuture(request.DueAt, clock.GetUtcNow());
        EnsureMaxAttempts(request.MaxAttempts);
        EnsureWeight(request.Weight);

        assignment.DueAt = request.DueAt;
        assignment.MaxAttempts = (short?)request.MaxAttempts;
        if (request.ScoringMethod is { } method) assignment.ScoringMethod = method;
        if (request.AllowLate is { } late) assignment.AllowLate = late;
        if (request.Weight is { } weight) assignment.Weight = (short)weight;
        audit.Record(actor, AuditActions.ExerciseAssigned, "CLASS_EXERCISE", assignment.Id.ToString(), new
        {
            DueAtChanged = request.DueAt,
            assignment.MaxAttempts,
            ScoringMethod = assignment.ScoringMethod.ToString(),
            assignment.AllowLate,
            assignment.Weight,
        });
        await uow.SaveChangesAsync(ct);
        return await ToDtoAsync(assignment, await MemberIds(assignment.ClassId, ct), ct);
    }

    public async Task<AssignmentDto> CancelAsync(Guid actorId, Guid assignmentId, CancellationToken ct = default)
    {
        var (actor, assignment) = await LoadManagedAssignment(actorId, assignmentId, ct);
        ClassSupport.EnsureCanAssign(actor, assignment.Class);
        if (assignment.Status != ClassExerciseStatus.Open)
            throw new AppException(ErrorCodes.InvalidState, "Chỉ huỷ được bài giao đang mở", AppErrorKind.BusinessRule);

        // SDD §6.5: OPEN → CANCELLED. Enrollment và phiên đã ghi không bị xoá; bài chỉ biến mất khỏi danh sách học viên
        assignment.Status = ClassExerciseStatus.Cancelled;
        audit.Record(actor, AuditActions.AssignmentCancelled, "CLASS_EXERCISE", assignment.Id.ToString(), new { Class = assignment.Class.Name });
        await uow.SaveChangesAsync(ct);
        return await ToDtoAsync(assignment, await MemberIds(assignment.ClassId, ct), ct);
    }

    public async Task<IReadOnlyList<TraineeAssignmentDto>> ListForTraineeAsync(Guid userId, CancellationToken ct = default)
    {
        var open = await classes.ListOpenAssignmentsForUserAsync(userId, ct);
        var enrollments = (await classes.GetAssignedEnrollmentsForUserAsync(userId, [.. open.Select(a => a.VersionId).Distinct()], ct))
            .ToDictionary(e => e.VersionId);
        var attempts = (await classes.ListAttemptsAsync([.. enrollments.Values.Select(e => e.Id)], ct)).ToLookup(x => x.EnrollmentId);
        var joined = (await classes.ListMembershipsAsync(userId, ct)).ToDictionary(m => m.ClassId, m => m.JoinedAt);
        // Duy 28/11: mỗi bài giao một dòng (học viên ở 3 lớp cùng được giao một bài thấy 3 thẻ, làm ở lớp nào tính cho lớp đó). Thay
        // cách gộp theo phiên bản của QA-M4 — enrollment vẫn dùng chung, lượt tách theo bài giao gắn ở phiên.
        return [.. open.OrderBy(a => a.DueAt ?? DateTimeOffset.MaxValue).ThenBy(a => a.CreatedAt).Select(a =>
        {
            var stats = enrollments.TryGetValue(a.VersionId, out var e) ? AttemptStats.Of(attempts[e.Id], a, Joined(joined, a.ClassId)) : AttemptStats.None;
            return new TraineeAssignmentDto(a.Id, a.ClassId, a.Class.Name, a.Version.ExerciseId, a.Version.Exercise.Name, a.VersionId,
                a.Version.VersionNumber, a.DueAt, stats.Status, a.CreatedAt, stats, a.MaxAttempts, a.ScoringMethod, a.AllowLate, a.Class.Course?.Name);
        })];
    }

    // ───────────────────────────── tiện ích

    private async Task<AssignmentDto> ToDtoAsync(ClassExercise a, IReadOnlyCollection<Guid> memberIds, CancellationToken ct) =>
        new(a.Id, a.ClassId, a.Version.ExerciseId, a.Version.Exercise.Name, a.VersionId, a.Version.VersionNumber, a.DueAt, a.Status,
            a.AssignedBy.Username, a.CreatedAt, memberIds.Count, await CountPassedAsync(a, memberIds, ct), a.MaxAttempts, a.ScoringMethod, a.AllowLate, a.Weight);

    /// <summary>Số học viên đạt theo đúng cách lấy điểm của bài giao (trung bình / lượt gần nhất có thể khác "từng có lượt đạt").</summary>
    private async Task<int> CountPassedAsync(ClassExercise a, IReadOnlyCollection<Guid> memberIds, CancellationToken ct)
    {
        if (a.ScoringMethod == ScoringMethod.Best) return await classes.CountPassedAsync(a, memberIds, ct);
        var enrollments = await classes.GetAssignedEnrollmentsAsync(a.VersionId, memberIds, ct);
        var attempts = (await classes.ListAttemptsAsync([.. enrollments.Select(e => e.Id)], ct)).ToLookup(x => x.EnrollmentId);
        var joined = (await classes.ListMembersAsync(a.ClassId, ct)).ToDictionary(m => m.UserId, m => m.JoinedAt);
        return enrollments.Count(e => AttemptStats.Of(attempts[e.Id], a, Joined(joined, e.UserId)).Status == EnrollmentStatus.Passed);
    }

    private static DateTimeOffset? Joined(Dictionary<Guid, DateTimeOffset> joined, Guid key) => joined.TryGetValue(key, out var at) ? at : null;

    /// <summary>Số lượt tối đa 1 – 20 (bỏ trống = không giới hạn).</summary>
    private static void EnsureMaxAttempts(int? maxAttempts)
    {
        if (maxAttempts is { } n && n is < 1 or > 20)
            throw new AppException(ErrorCodes.ValidationFailed, "Số lần làm phải từ 1 đến 20")
            {
                Details = [new ErrorDetail("maxAttempts", "Số lần làm phải từ 1 đến 20 (bỏ trống = không giới hạn)")],
            };
    }

    private static void EnsureWeight(int? weight)
    {
        if (weight is { } n && n is < 1 or > 10)
            throw new AppException(ErrorCodes.ValidationFailed, "Trọng số phải từ 1 đến 10") { Details = [new ErrorDetail("weight", "Trọng số phải từ 1 đến 10")] };
    }

    private async Task<IReadOnlyCollection<Guid>> MemberIds(Guid classId, CancellationToken ct) =>
        [.. (await classes.ListMembersAsync(classId, ct)).Select(m => m.UserId)];

    /// <summary>MSG-31: hạn nộp phải sau thời điểm hiện tại (bỏ trống = không hạn).</summary>
    private static void EnsureDueInFuture(DateTimeOffset? dueAt, DateTimeOffset now)
    {
        if (dueAt is { } due && due <= now)
            throw new AppException(ErrorCodes.ValidationFailed, "Hạn nộp phải sau thời điểm hiện tại")
            {
                Details = [new ErrorDetail("dueAt", "Hạn nộp phải sau thời điểm hiện tại")],
            };
    }

    private async Task<(User Actor, TrainingClass Class)> LoadManagedClass(Guid actorId, Guid classId, CancellationToken ct)
    {
        var actor = await LoadActor(actorId, ct);
        var cls = await classes.GetClassAsync(classId, ct) ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy lớp", AppErrorKind.NotFound);
        ClassSupport.EnsureCanView(actor, cls);
        return (actor, cls);
    }

    private async Task<(User Actor, ClassExercise Assignment)> LoadManagedAssignment(Guid actorId, Guid assignmentId, CancellationToken ct)
    {
        var actor = await LoadActor(actorId, ct);
        var assignment = await classes.GetAssignmentAsync(assignmentId, ct) ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy bài giao", AppErrorKind.NotFound);
        ClassSupport.EnsureCanView(actor, assignment.Class);
        return (actor, assignment);
    }

    private async Task<User> LoadActor(Guid id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Phiên đăng nhập không hợp lệ", AppErrorKind.Unauthorized);
}
