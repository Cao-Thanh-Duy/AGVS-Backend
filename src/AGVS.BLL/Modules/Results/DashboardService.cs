using AGVS.BLL.Common;
using AGVS.BLL.Modules.Results.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Modules.Results;

/// <summary>Số liệu trang chủ Portal theo vai trò (W-02, PORTAL_ACCESS).</summary>
public interface IDashboardService
{
    Task<DashboardDto> GetAsync(Guid actorId, CancellationToken ct = default);
}

public sealed class DashboardService(IResultRepository results, IUserRepository users, IReleaseRepository releases) : IDashboardService
{
    /// <summary>Số phiên gần đây hiện trên trang chủ.</summary>
    public const int RecentSessionCount = 10;

    public async Task<DashboardDto> GetAsync(Guid actorId, CancellationToken ct = default)
    {
        var actor = await users.GetByIdAsync(actorId, ct)
            ?? throw new AppException(ErrorCodes.AuthRequired, "Phiên đăng nhập không hợp lệ", AppErrorKind.Unauthorized);
        switch (actor.Role)
        {
            case UserRole.Admin:
                var release = await releases.GetLatestAsync(ReleaseApp.Simulator, ct);
                return new DashboardDto(actor.Role, await results.CountActiveUsersAsync(ct), release?.Version, null, null, null, null, null, null, [],
                    await releases.CountDownloadsAsync(ReleaseApp.Launcher, ct));

            case UserRole.TrainingManager:
                // Training Manager: hàng chờ duyệt của tác giả khác (không tự duyệt bài mình — Duy 06/12), số liệu mọi lớp; bài nháp / bị trả lại là của chính mình
                return new DashboardDto(actor.Role, null, null,
                    await results.CountLatestVersionsAsync(VersionStatus.Pending, null, ct, excludeOwnerId: actor.Id),
                    await results.CountLatestVersionsAsync(VersionStatus.Draft, actor.Id, ct),
                    await results.CountLatestVersionsAsync(VersionStatus.Returned, actor.Id, ct),
                    await results.CountActiveClassesAsync(null, ct),
                    await results.CountOpenAssignmentsAsync(null, ct),
                    await results.CountTraineeSessionsAsync(null, SessionOutcome.InProgress, ct: ct),
                    [.. (await results.ListSessionsAsync(null, null, endedOnly: true, traineesOnly: true, RecentSessionCount, ct: ct)).Select(ResultService.ToSummary)]);

            case UserRole.Instructor:
                // Giảng viên chỉ thấy phiên bài giao của học viên lớp mình (lượt tự luyện ngoài lớp chỉ Training Manager xem — Duy 27/11, 08/12)
                var trainees = await results.ListTraineeIdsAsync(actor.Id, null, ct);
                var inProgress = trainees.Count == 0 ? 0 : await results.CountTraineeSessionsAsync(trainees, SessionOutcome.InProgress, EnrollmentType.Assigned, ct);
                var recent = trainees.Count == 0 ? []
                    : await results.ListSessionsAsync(trainees, null, endedOnly: true, traineesOnly: true, RecentSessionCount, EnrollmentType.Assigned, ct);
                return new DashboardDto(actor.Role, null, null, null,
                    await results.CountLatestVersionsAsync(VersionStatus.Draft, actor.Id, ct),
                    await results.CountLatestVersionsAsync(VersionStatus.Returned, actor.Id, ct),
                    await results.CountActiveClassesAsync(actor.Id, ct),
                    await results.CountOpenAssignmentsAsync(actor.Id, ct),
                    inProgress, [.. recent.Select(ResultService.ToSummary)]);

            default:
                return new DashboardDto(actor.Role, null, null, null, null, null, null, null, null, []);
        }
    }
}
