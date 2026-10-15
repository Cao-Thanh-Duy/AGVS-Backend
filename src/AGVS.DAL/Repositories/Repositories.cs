using AGVS.DAL.Entities;
using AGVS.DAL.Mongo;
using AGVS.DAL.Postgres;

using Microsoft.EntityFrameworkCore;

using MongoDB.Driver;

namespace AGVS.DAL.Repositories;

internal sealed class UserRepository(AgvsDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Users.Include(u => u.Class).FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        var normalized = username.Trim().ToLowerInvariant();
        return db.Users.Include(u => u.Class).FirstOrDefaultAsync(u => u.Username == normalized, ct);
    }

    public Task<bool> AnyAsync(CancellationToken ct = default) => db.Users.AnyAsync(ct);

    public void Add(User user) => db.Users.Add(user);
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
        db.RefreshTokens.Include(t => t.User).ThenInclude(u => u.Class).FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    public Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken ct = default) =>
        db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now), ct);

    public void Add(RefreshToken token) => db.RefreshTokens.Add(token);
}

internal sealed class ReleaseRepository(AgvsDbContext db) : IReleaseRepository
{
    public Task<Release?> GetLatestAsync(ReleaseApp app, CancellationToken ct = default) =>
        db.Releases.AsNoTracking().Where(r => r.App == app).OrderByDescending(r => r.ReleasedAt).FirstOrDefaultAsync(ct);

    public Task<bool> AnyAsync(CancellationToken ct = default) => db.Releases.AnyAsync(ct);

    public void Add(Release release) => db.Releases.Add(release);
}

internal sealed class TelemetryStore(MongoContext mongo) : ITelemetryStore
{
    public Task AddBatchAsync(TelemetryBatchDocument batch, CancellationToken ct = default) =>
        mongo.TelemetryBatches.InsertOneAsync(batch, cancellationToken: ct);

    public Task AddEventsAsync(IReadOnlyCollection<AttemptEventDocument> events, CancellationToken ct = default) =>
        events.Count == 0 ? Task.CompletedTask : mongo.Events.InsertManyAsync(events, cancellationToken: ct);
}

internal sealed class UnitOfWork(AgvsDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
