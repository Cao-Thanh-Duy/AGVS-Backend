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
        if (cls.Status != ClassStatus.Active) throw new AppException(ErrorCodes.InvalidState, "Lớp đã lưu trữ, không giao bài được", AppErrorKind.BusinessRule);
        var now = clock.GetUtcNow();
        EnsureDueInFuture(request.DueAt, now);

        var exercise = await exercises.GetAsync(request.ExerciseId, ct) ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy bài tập", AppErrorKind.NotFound);
        // Duy 27/11: chỉ giao bài tập (luyện tập / tự soạn). Bài học LEARN chạy ở chế độ học, kết quả không vào bài giao (W-12 không hiện)
        if (exercise.Purpose == ExercisePurpose.Learn)
            throw new AppException(ErrorCodes.ValidationFailed, "Bài học quy trình không giao được cho lớp — chọn bài luyện tập hoặc bài tự soạn.", AppErrorKind.BadRequest)
            { Details = [new ErrorDetail("exerciseId", "Không giao được bài học quy trình")] };
        // BR-26 (MSG-55): chỉ giao phiên bản READY hoặc PUBLISHED hiện hành; bản nháp mới hơn (BR-20) không được giao
        var version = ExerciseService.CurrentApproved(exercise)
            ?? throw new AppException(ErrorCodes.ExerciseNotReady, "Chỉ giao được bài đã duyệt (READY hoặc PUBLISHED)", AppErrorKind.BusinessRule);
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

        await ClassSupport.EnsureAssignedEnrollmentsAsync(classes, now, memberIds, [assignment], ct);
        audit.Record(actor, AuditActions.ExerciseAssigned, "CLASS_EXERCISE", assignment.Id.ToString(),
            new { Class = cls.Name, Exercise = exercise.Code, version.VersionNumber, request.DueAt, Trainees = memberIds.Count });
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
        if (assignment.Status != ClassExerciseStatus.Open)
            throw new AppException(ErrorCodes.InvalidState, "Chỉ đổi hạn được bài giao đang mở", AppErrorKind.BusinessRule);
        EnsureDueInFuture(request.DueAt, clock.GetUtcNow());

        assignment.DueAt = request.DueAt;
        audit.Record(actor, AuditActions.ExerciseAssigned, "CLASS_EXERCISE", assignment.Id.ToString(), new { DueAtChanged = request.DueAt });
        await uow.SaveChangesAsync(ct);
        return await ToDtoAsync(assignment, await MemberIds(assignment.ClassId, ct), ct);
    }

    public async Task<AssignmentDto> CancelAsync(Guid actorId, Guid assignmentId, CancellationToken ct = default)
    {
        var (actor, assignment) = await LoadManagedAssignment(actorId, assignmentId, ct);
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
        // QA-M4: học viên ở nhiều lớp cùng được giao một phiên bản → một dòng (enrollment ASSIGNED dùng chung theo phiên bản).
        // Lấy bài giao có hạn sớm nhất (không hạn xếp sau) làm đại diện, tên lớp ghép lại để học viên biết bài của lớp nào.
        return [.. open.GroupBy(a => a.VersionId).Select(g =>
        {
            var first = g.OrderBy(a => a.DueAt ?? DateTimeOffset.MaxValue).ThenBy(a => a.CreatedAt).First();
            var classNames = string.Join(", ", g.Select(a => a.Class.Name).Distinct(StringComparer.Ordinal).Order(StringComparer.CurrentCulture));
            // Enrollment dùng chung giữa các lớp: chỉ tính lượt từ lúc bài được giao lần đầu cho học viên này (Duy 27/11 — vào lớp mới
            // mà bài giao đã mang lượt / điểm làm ở lớp khác hoặc trước khi giao)
            var assignedAt = g.Min(a => a.CreatedAt);
            var stats = enrollments.TryGetValue(first.VersionId, out var e) ? AttemptStats.Of(attempts[e.Id], assignedAt) : AttemptStats.None;
            return new TraineeAssignmentDto(first.Id, first.ClassId, classNames, first.Version.ExerciseId, first.Version.Exercise.Name, first.VersionId,
                first.Version.VersionNumber, first.DueAt, stats.Status, assignedAt, stats);
        })];
    }

    // ───────────────────────────── tiện ích

    private async Task<AssignmentDto> ToDtoAsync(ClassExercise a, IReadOnlyCollection<Guid> memberIds, CancellationToken ct) =>
        new(a.Id, a.ClassId, a.Version.ExerciseId, a.Version.Exercise.Name, a.VersionId, a.Version.VersionNumber, a.DueAt, a.Status,
            a.AssignedBy.Username, a.CreatedAt, memberIds.Count, await classes.CountPassedAsync(a.VersionId, memberIds, a.CreatedAt, ct));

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
        ClassSupport.EnsureCanManage(actor, cls);
        return (actor, cls);
    }

    private async Task<(User Actor, ClassExercise Assignment)> LoadManagedAssignment(Guid actorId, Guid assignmentId, CancellationToken ct)
    {
        var actor = await LoadActor(actorId, ct);
        var assignment = await classes.GetAssignmentAsync(assignmentId, ct) ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy bài giao", AppErrorKind.NotFound);
        ClassSupport.EnsureCanManage(actor, assignment.Class);
        return (actor, assignment);
    }

    private async Task<User> LoadActor(Guid id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Phiên đăng nhập không hợp lệ", AppErrorKind.Unauthorized);
}
