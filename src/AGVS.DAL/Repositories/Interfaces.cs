using AGVS.DAL.Entities;

namespace AGVS.DAL.Repositories;

// BLL chỉ dùng các interface này — không đụng DbContext trực tiếp (Agent-Rules 01 §4).

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    /// <summary>Tìm theo tên đăng nhập, không phân biệt hoa thường. Kèm lớp (Class).</summary>
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<bool> AnyAsync(CancellationToken ct = default);
    void Add(User user);

    /// <summary>Danh sách W-03: tìm theo họ tên / tên đăng nhập, lọc vai trò, trạng thái, sắp xếp, phân trang.</summary>
    Task<(IReadOnlyList<User> Items, int Total)> ListAsync(UserQuery query, CancellationToken ct = default);
    /// <summary>Số Administrator đang ACTIVE (BR-07: không bỏ được admin cuối cùng).</summary>
    Task<int> CountActiveAdminsAsync(CancellationToken ct = default);
    /// <summary>Email (đã chuẩn hoá chữ thường) đã dùng bởi tài khoản khác <paramref name="exceptUserId"/>.</summary>
    Task<bool> EmailInUseAsync(string email, Guid? exceptUserId, CancellationToken ct = default);
    /// <summary>Trong các tên đăng nhập / email cho trước, trả những cái đã có trong CSDL (import, BR-31).</summary>
    Task<HashSet<string>> ExistingUsernamesAsync(IReadOnlyCollection<string> usernames, CancellationToken ct = default);
    Task<HashSet<string>> ExistingEmailsAsync(IReadOnlyCollection<string> emails, CancellationToken ct = default);
}

/// <summary>Tham số lọc danh sách người dùng. Sort: danh sách field, dấu - là giảm dần (vd. "-createdAt").</summary>
public sealed record UserQuery(int Page, int PageSize, string? Sort, string? Q, UserRole? Role, UserStatus? Status);

public interface IAuditLogRepository
{
    void Add(AuditLog entry);
}

public interface IClassRepository
{
    Task<TrainingClass?> GetByCodeAsync(string code, CancellationToken ct = default);
    void Add(TrainingClass trainingClass);
}

public interface IRefreshTokenRepository
{
    /// <summary>Kèm User.</summary>
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default);
    /// <summary>Thu hồi mọi phiên còn hiệu lực của người dùng (đăng xuất mọi nơi / phát hiện token bị đánh cắp).</summary>
    Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken ct = default);
    /// <summary>Thu hồi các phiên còn hiệu lực của người dùng thuộc các client cho trước (vd. launcher + simulator).</summary>
    Task RevokeForClientsAsync(Guid userId, IReadOnlyCollection<string> clients, DateTimeOffset now, CancellationToken ct = default);
    void Add(RefreshToken token);
}

public interface ILaunchTicketRepository
{
    /// <summary>Kèm User.</summary>
    Task<LaunchTicket?> GetByHashAsync(string ticketHash, CancellationToken ct = default);
    void Add(LaunchTicket ticket);
}

public interface IReleaseRepository
{
    Task<Release?> GetLatestAsync(ReleaseApp app, CancellationToken ct = default);
    Task<bool> AnyAsync(CancellationToken ct = default);
    void Add(Release release);
}

/// <summary>Lưu mọi thay đổi Postgres trong một giao dịch — BLL gọi một lần ở cuối mỗi nghiệp vụ.</summary>
public interface IUnitOfWork
{
    /// <summary>Ném <see cref="ConcurrencyConflictException"/> khi dòng đã bị người khác sửa (row_version / xmin lệch).</summary>
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

/// <summary>Sửa đồng thời: BLL đổi thành CONCURRENT_EDIT (409) mà không phải biết EF Core.</summary>
public sealed class ConcurrencyConflictException(Exception inner) : Exception("Dữ liệu đã bị người khác sửa", inner);
