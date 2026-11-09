using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

using Microsoft.EntityFrameworkCore;

namespace AGVS.DAL.Repositories;

internal sealed class UserRepository(AgvsDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        var normalized = username.Trim().ToLowerInvariant();
        return db.Users.FirstOrDefaultAsync(u => u.Username == normalized, ct);
    }

    public Task<bool> AnyAsync(CancellationToken ct = default) => db.Users.AnyAsync(ct);

    public void Add(User user) => db.Users.Add(user);

    public async Task<(IReadOnlyList<User> Items, int Total)> ListAsync(UserQuery query, CancellationToken ct = default)
    {
        var q = db.Users.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var term = $"%{query.Q.Trim()}%";
            q = q.Where(u => EF.Functions.ILike(u.FullName, term) || EF.Functions.ILike(u.Username, term));
        }
        if (query.Role is { } role) q = q.Where(u => u.Role == role);
        if (query.Status is { } status) q = q.Where(u => u.Status == status);

        var total = await q.CountAsync(ct);
        var items = await Sort(q, query.Sort)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .ToListAsync(ct);
        return (items, total);
    }

    // Chỉ cho sắp xếp theo các field có trong W-03; field lạ bị bỏ qua, mặc định mới tạo trước
    private static IQueryable<User> Sort(IQueryable<User> q, string? sort)
    {
        IOrderedQueryable<User>? ordered = null;
        foreach (var raw in (sort ?? "-createdAt").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var desc = raw.StartsWith('-');
            ordered = raw.TrimStart('-').ToLowerInvariant() switch
            {
                "username" => Then(q, ordered, u => u.Username, desc),
                "fullname" => Then(q, ordered, u => u.FullName, desc),
                "role" => Then(q, ordered, u => u.Role, desc),
                "status" => Then(q, ordered, u => u.Status, desc),
                "lastloginat" => Then(q, ordered, u => u.LastLoginAt, desc),
                "createdat" => Then(q, ordered, u => u.CreatedAt, desc),
                _ => ordered,
            };
        }
        return (ordered ?? q.OrderByDescending(u => u.CreatedAt)).ThenBy(u => u.Id);
    }

    private static IOrderedQueryable<User> Then<TKey>(
        IQueryable<User> q, IOrderedQueryable<User>? ordered, System.Linq.Expressions.Expression<Func<User, TKey>> key, bool desc) =>
        ordered is null
            ? (desc ? q.OrderByDescending(key) : q.OrderBy(key))
            : (desc ? ordered.ThenByDescending(key) : ordered.ThenBy(key));

    public Task<int> CountActiveAdminsAsync(CancellationToken ct = default) =>
        db.Users.CountAsync(u => u.Role == UserRole.Admin && u.Status == UserStatus.Active, ct);

    public Task<bool> EmailInUseAsync(string email, Guid? exceptUserId, CancellationToken ct = default) =>
        db.Users.AnyAsync(u => u.Email == email && u.Id != exceptUserId, ct);

    public async Task<HashSet<string>> ExistingUsernamesAsync(IReadOnlyCollection<string> usernames, CancellationToken ct = default) =>
        [.. await db.Users.Where(u => usernames.Contains(u.Username)).Select(u => u.Username).ToListAsync(ct)];

    public async Task<HashSet<string>> ExistingEmailsAsync(IReadOnlyCollection<string> emails, CancellationToken ct = default) =>
        [.. await db.Users.Where(u => u.Email != null && emails.Contains(u.Email)).Select(u => u.Email!).ToListAsync(ct)];
}

internal sealed class AuditLogRepository(AgvsDbContext db) : IAuditLogRepository
{
    public void Add(AuditLog entry) => db.AuditLogs.Add(entry);
}

internal sealed class ClassRepository(AgvsDbContext db) : IClassRepository
{
    public Task<TrainingClass?> GetByCodeAsync(string code, CancellationToken ct = default) =>
        db.Classes.FirstOrDefaultAsync(c => c.Code == code, ct);

    public void Add(TrainingClass trainingClass) => db.Classes.Add(trainingClass);
}

internal sealed class RefreshTokenRepository(AgvsDbContext db) : IRefreshTokenRepository
{
    public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default) =>
        db.RefreshTokens.Include(t => t.User).FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    public Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken ct = default) =>
        db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now), ct);

    public Task RevokeForClientsAsync(Guid userId, IReadOnlyCollection<string> clients, DateTimeOffset now, CancellationToken ct = default) =>
        db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null && clients.Contains(t.Client))
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now), ct);

    public void Add(RefreshToken token) => db.RefreshTokens.Add(token);
}

internal sealed class LaunchTicketRepository(AgvsDbContext db) : ILaunchTicketRepository
{
    public Task<LaunchTicket?> GetByHashAsync(string ticketHash, CancellationToken ct = default) =>
        db.LaunchTickets.Include(t => t.User).FirstOrDefaultAsync(t => t.TicketHash == ticketHash, ct);

    public void Add(LaunchTicket ticket) => db.LaunchTickets.Add(ticket);
}

internal sealed class ReleaseRepository(AgvsDbContext db) : IReleaseRepository
{
    public Task<Release?> GetLatestAsync(ReleaseApp app, CancellationToken ct = default) =>
        db.Releases.AsNoTracking().Where(r => r.App == app && r.Status == ReleaseStatus.Published).OrderByDescending(r => r.ReleasedAt).FirstOrDefaultAsync(ct);

    public Task<bool> AnyAsync(CancellationToken ct = default) => db.Releases.AnyAsync(ct);

    public void Add(Release release) => db.Releases.Add(release);
}

internal sealed class UnitOfWork(AgvsDbContext db) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyConflictException(ex);
        }
    }
}
