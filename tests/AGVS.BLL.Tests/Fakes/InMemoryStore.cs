using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Tests.Fakes;

/// <summary>Kho giả trong bộ nhớ thay cho DAL — test BLL không cần CSDL. Dùng chung cho mọi test service.</summary>
public sealed class InMemoryStore : IUserRepository, IRefreshTokenRepository, ILaunchTicketRepository, IAuditLogRepository, IUnitOfWork
{
    public List<User> Users { get; } = [];
    public List<RefreshToken> Tokens { get; } = [];
    public List<LaunchTicket> Tickets { get; } = [];
    public List<AuditLog> Audit { get; } = [];
    public int SaveCount { get; private set; }
    /// <summary>Đặt true để lần lưu kế tiếp giả lập sửa đồng thời.</summary>
    public bool FailNextSaveWithConflict { get; set; }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.Id == id));

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.Username == username.Trim().ToLowerInvariant()));

    public Task<bool> AnyAsync(CancellationToken ct = default) => Task.FromResult(Users.Count > 0);

    public void Add(User user) => Users.Add(user);

    public Task<(IReadOnlyList<User> Items, int Total)> ListAsync(UserQuery query, CancellationToken ct = default)
    {
        IEnumerable<User> q = Users;
        if (!string.IsNullOrWhiteSpace(query.Q))
            q = q.Where(u => u.FullName.Contains(query.Q, StringComparison.OrdinalIgnoreCase) || u.Username.Contains(query.Q, StringComparison.OrdinalIgnoreCase));
        if (query.Role is { } role) q = q.Where(u => u.Role == role);
        if (query.Status is { } status) q = q.Where(u => u.Status == status);
        var list = q.OrderBy(u => u.Username).ToList();
        IReadOnlyList<User> page = [.. list.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)];
        return Task.FromResult((page, list.Count));
    }

    public Task<int> CountActiveAdminsAsync(CancellationToken ct = default) =>
        Task.FromResult(Users.Count(u => u.Role == UserRole.Admin && u.Status == UserStatus.Active));

    public Task<bool> EmailInUseAsync(string email, Guid? exceptUserId, CancellationToken ct = default) =>
        Task.FromResult(Users.Any(u => u.Email == email && u.Id != exceptUserId));

    public Task<HashSet<string>> ExistingUsernamesAsync(IReadOnlyCollection<string> usernames, CancellationToken ct = default) =>
        Task.FromResult(Users.Select(u => u.Username).Where(usernames.Contains).ToHashSet());

    public Task<HashSet<string>> ExistingEmailsAsync(IReadOnlyCollection<string> emails, CancellationToken ct = default) =>
        Task.FromResult(Users.Where(u => u.Email != null).Select(u => u.Email!).Where(emails.Contains).ToHashSet());

    public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default)
    {
        var t = Tokens.FirstOrDefault(x => x.TokenHash == tokenHash);
        if (t is not null) t.User = Users.First(u => u.Id == t.UserId);
        return Task.FromResult(t);
    }

    public Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken ct = default)
    {
        foreach (var t in Tokens.Where(t => t.UserId == userId && t.RevokedAt is null)) t.RevokedAt = now;
        return Task.CompletedTask;
    }

    public Task RevokeForClientsAsync(Guid userId, IReadOnlyCollection<string> clients, DateTimeOffset now, CancellationToken ct = default)
    {
        foreach (var t in Tokens.Where(t => t.UserId == userId && t.RevokedAt is null && clients.Contains(t.Client))) t.RevokedAt = now;
        return Task.CompletedTask;
    }

    public void Add(RefreshToken token) => Tokens.Add(token);

    Task<LaunchTicket?> ILaunchTicketRepository.GetByHashAsync(string ticketHash, CancellationToken ct)
    {
        var t = Tickets.FirstOrDefault(x => x.TicketHash == ticketHash);
        if (t is not null) t.User = Users.First(u => u.Id == t.UserId);
        return Task.FromResult(t);
    }

    public void Add(LaunchTicket ticket) => Tickets.Add(ticket);

    public void Add(AuditLog entry) => Audit.Add(entry);

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        if (FailNextSaveWithConflict)
        {
            FailNextSaveWithConflict = false;
            throw new ConcurrencyConflictException(new InvalidOperationException("giả lập"));
        }
        SaveCount++;
        return Task.FromResult(0);
    }
}
