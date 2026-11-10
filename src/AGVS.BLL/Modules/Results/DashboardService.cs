using AGVS.BLL.Modules.Results.Dtos;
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
    // Tạm giữ phụ thuộc tới khi cài đặt (test viết trước)
    private readonly object[] _pending = [results, users, releases];

    public Task<DashboardDto> GetAsync(Guid actorId, CancellationToken ct = default) => throw new NotImplementedException();
}
