using AGVS.BLL.Common;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Modules.Classes;

/// <summary>Quy tắc chung của lớp và bài giao: quyền quản lý (BR-12), enrollment ASSIGNED (BR-25, BR-26).</summary>
internal static class ClassSupport
{
    /// <summary>BR-12: Instructor chỉ xem lớp của mình; Training Manager xem được mọi lớp (thông tin, học viên, bài giao).</summary>
    public static void EnsureCanView(User actor, TrainingClass trainingClass)
    {
        if (actor.Role != UserRole.TrainingManager && trainingClass.InstructorId != actor.Id)
            throw new AppException(ErrorCodes.Forbidden, "Bạn chỉ quản lý được lớp của mình (BR-12)", AppErrorKind.Forbidden);
    }

    /// <summary>
    /// Duy 06/12: sửa lớp, đóng / kết thúc lớp, đổi mã, thêm / xoá học viên chỉ người tạo lớp — kể cả Training Manager
    /// (xem được lớp của người khác nhưng không sửa).
    /// </summary>
    public static void EnsureOwner(User actor, TrainingClass trainingClass)
    {
        if (trainingClass.InstructorId != actor.Id)
            throw new AppException(ErrorCodes.Forbidden, "Bạn chỉ sửa được lớp do mình tạo", AppErrorKind.Forbidden);
    }

    /// <summary>
    /// Hoàng 03/12: giao bài, đổi hạn, huỷ giao chỉ ở lớp do chính mình tạo — kể cả Training Manager (vẫn xem được mọi lớp theo BR-12).
    /// </summary>
    public static void EnsureCanAssign(User actor, TrainingClass trainingClass)
    {
        if (trainingClass.InstructorId != actor.Id)
            throw new AppException(ErrorCodes.Forbidden, "Bạn chỉ giao bài được cho lớp do mình tạo", AppErrorKind.Forbidden);
    }

    /// <summary>
    /// Tạo enrollment ASSIGNED cho mỗi người của mỗi bài giao đang mở. Khoá duy nhất (người, phiên bản, loại): người đã có enrollment
    /// của phiên bản đó (ví dụ qua lớp khác) thì dùng lại, không tạo thêm.
    /// </summary>
    public static async Task EnsureAssignedEnrollmentsAsync(
        IClassRepository classes, DateTimeOffset now, IReadOnlyCollection<Guid> userIds, IEnumerable<ClassExercise> openAssignments, CancellationToken ct)
    {
        if (userIds.Count == 0) return;
        foreach (var versionId in openAssignments.Select(a => a.VersionId).Distinct())
        {
            var existing = (await classes.GetAssignedEnrollmentsAsync(versionId, userIds, ct)).Select(e => e.UserId).ToHashSet();
            foreach (var userId in userIds.Where(id => !existing.Contains(id)))
                classes.Add(new ExerciseEnrollment
                {
                    Id = Guid.CreateVersion7(),
                    UserId = userId,
                    VersionId = versionId,
                    EnrollmentType = EnrollmentType.Assigned,
                    Status = EnrollmentStatus.NotStarted,
                    CreatedAt = now,
                });
        }
    }
}
