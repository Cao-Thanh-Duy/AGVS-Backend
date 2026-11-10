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

    private IQueryable<AuditLog> Filter(AuditQuery q)
    {
        var rows = db.AuditLogs.AsNoTracking().Include(a => a.User).Where(a => a.OccurredAt >= q.From && a.OccurredAt <= q.To);
        if (q.UserId is { } user) rows = rows.Where(a => a.UserId == user);
        if (!string.IsNullOrEmpty(q.Action)) rows = rows.Where(a => a.Action == q.Action);
        if (!string.IsNullOrWhiteSpace(q.TargetType)) rows = rows.Where(a => a.TargetType == q.TargetType);
        return rows.OrderByDescending(a => a.OccurredAt).ThenByDescending(a => a.Id);
    }

    public async Task<(IReadOnlyList<AuditLog> Items, int Total)> ListAsync(AuditQuery query, int page, int pageSize, CancellationToken ct = default)
    {
        var rows = Filter(query);
        var total = await rows.CountAsync(ct);
        return (await rows.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct), total);
    }

    public async Task<IReadOnlyList<AuditLog>> ListForExportAsync(AuditQuery query, int limit, CancellationToken ct = default) =>
        await Filter(query).Take(limit).ToListAsync(ct);
}

internal sealed class CatalogRepository(AgvsDbContext db) : ICatalogRepository
{
    private static readonly VersionStatus[] Approved = [VersionStatus.Ready, VersionStatus.Published];

    public Task<List<Vehicle>> ListVehiclesAsync(CatalogStatus? status, CancellationToken ct = default) =>
        db.Vehicles.AsNoTracking().Where(v => status == null || v.Status == status).OrderBy(v => v.Code).ToListAsync(ct);

    public Task<Vehicle?> GetVehicleAsync(Guid vehicleId, bool withComponents, CancellationToken ct = default)
    {
        IQueryable<Vehicle> q = db.Vehicles;
        if (withComponents) q = q.Include(v => v.Components);
        return q.FirstOrDefaultAsync(v => v.Id == vehicleId, ct);
    }

    public Task<int> CountActiveVehiclesAsync(CancellationToken ct = default) =>
        db.Vehicles.CountAsync(v => v.Status == CatalogStatus.Active, ct);

    public async Task<Dictionary<Guid, string>> VehicleSyllabusCodesAsync(CancellationToken ct = default) =>
        (await db.Scenarios.AsNoTracking().Select(s => new { s.VehicleId, s.Syllabus.Code }).Distinct().ToListAsync(ct))
            .GroupBy(x => x.VehicleId).ToDictionary(g => g.Key, g => g.Min(x => x.Code)!);

    public Task<VehicleComponent?> GetComponentAsync(Guid vehicleId, Guid componentId, CancellationToken ct = default) =>
        db.VehicleComponents.FirstOrDefaultAsync(c => c.Id == componentId && c.VehicleId == vehicleId, ct);

    public Task<bool> HighlightKeyInUseAsync(Guid vehicleId, string highlightKey, Guid? exceptComponentId, CancellationToken ct = default) =>
        db.VehicleComponents.AnyAsync(c => c.VehicleId == vehicleId && c.HighlightKey == highlightKey && c.Id != exceptComponentId, ct);

    public void Add(VehicleComponent component) => db.VehicleComponents.Add(component);

    public void Remove(VehicleComponent component) => db.VehicleComponents.Remove(component);

    public Task<List<Syllabus>> ListSyllabiAsync(CancellationToken ct = default) =>
        db.Syllabi.AsNoTracking().OrderBy(s => s.Code).ToListAsync(ct);

    public Task<List<ApronMap>> ListMapsAsync(CancellationToken ct = default) =>
        db.Maps.AsNoTracking().OrderBy(m => m.Code).ToListAsync(ct);

    public Task<List<Scenario>> ListScenariosAsync(Guid? vehicleId, ExerciseGroup? group, CatalogStatus? status, CancellationToken ct = default) =>
        db.Scenarios.AsNoTracking().Include(s => s.Vehicle).Include(s => s.Map)
            .Where(s => (vehicleId == null || s.VehicleId == vehicleId) && (group == null || s.ExerciseGroup == group) && (status == null || s.Status == status))
            .OrderBy(s => s.Vehicle.Code).ThenBy(s => s.Code).ToListAsync(ct);

    public Task<Scenario?> GetScenarioAsync(Guid scenarioId, CancellationToken ct = default) =>
        db.Scenarios.Include(s => s.Vehicle).Include(s => s.Map).Include(s => s.Syllabus)
            .Include(s => s.Objectives).ThenInclude(o => o.Steps)
            .AsSplitQuery().FirstOrDefaultAsync(s => s.Id == scenarioId, ct);

    public Task<int> CountApprovedExercisesUsingAsync(Guid scenarioId, CancellationToken ct = default) =>
        db.ExerciseStages.Where(st => st.ScenarioId == scenarioId && Approved.Contains(st.Version.Status))
            .Select(st => st.Version.ExerciseId).Distinct().CountAsync(ct);

    public async Task<HashSet<string>> FaultCodesUsedByApprovedAsync(Guid scenarioId, CancellationToken ct = default) =>
        [.. await db.ExerciseStages.Where(st => st.ScenarioId == scenarioId && st.FaultCode != null && Approved.Contains(st.Version.Status))
            .Select(st => st.FaultCode!).Distinct().ToListAsync(ct)];
}

internal sealed class SettingsRepository(AgvsDbContext db) : ISettingsRepository
{
    private static readonly VersionStatus[] Approved = [VersionStatus.Ready, VersionStatus.Published];

    public Task<List<WeatherPreset>> ListPresetsAsync(CatalogStatus? status, CancellationToken ct = default) =>
        db.WeatherPresets.AsNoTracking().Where(p => status == null || p.Status == status).OrderBy(p => p.Weather).ThenBy(p => p.VisibilityM).ToListAsync(ct);

    public Task<WeatherPreset?> GetPresetAsync(Guid presetId, CancellationToken ct = default) =>
        db.WeatherPresets.FirstOrDefaultAsync(p => p.Id == presetId, ct);

    public Task<bool> PresetNameInUseAsync(string name, Guid? exceptPresetId, CancellationToken ct = default) =>
        db.WeatherPresets.AnyAsync(p => EF.Functions.ILike(p.Name, name) && p.Id != exceptPresetId, ct);

    public void Add(WeatherPreset preset) => db.WeatherPresets.Add(preset);

    public Task<int> CountApprovedVersionsUsingPresetAsync(Guid presetId, CancellationToken ct = default) =>
        db.ExerciseStages.Where(st => (st.StartWeatherPresetId == presetId || st.ChangeWeatherPresetId == presetId) && Approved.Contains(st.Version.Status))
            .Select(st => st.VersionId).Distinct().CountAsync(ct);

    public Task<List<ScoreRule>> ListScoreRulesAsync(CancellationToken ct = default) =>
        db.ScoreRules.OrderBy(r => r.RuleKey).ToListAsync(ct);

    public Task<List<ApronMap>> ListMapsForUpdateAsync(CancellationToken ct = default) =>
        db.Maps.OrderBy(m => m.Code).ToListAsync(ct);

    public Task<List<Scenario>> ListActiveScenariosForUpdateAsync(CancellationToken ct = default) =>
        db.Scenarios.Include(s => s.Vehicle).Where(s => s.Status == CatalogStatus.Active).ToListAsync(ct);

    public Task<List<string>> VehicleCodesAsync(CancellationToken ct = default) =>
        db.Vehicles.AsNoTracking().OrderBy(v => v.Code).Select(v => v.Code).ToListAsync(ct);
}

internal sealed class ExerciseRepository(AgvsDbContext db) : IExerciseRepository
{
    private IQueryable<Exercise> Full() =>
        db.Exercises.Include(e => e.Owner)
            .Include(e => e.Versions).ThenInclude(v => v.ReviewedBy)
            .Include(e => e.Versions).ThenInclude(v => v.Stages).ThenInclude(s => s.Rules).ThenInclude(r => r.ScoreRule)
            .Include(e => e.Versions).ThenInclude(v => v.Stages).ThenInclude(s => s.Scenario).ThenInclude(s => s.Vehicle)
            .AsSplitQuery();

    public Task<List<Exercise>> ListWithVersionsAsync(CancellationToken ct = default) =>
        db.Exercises.AsNoTracking().Include(e => e.Owner)
            .Include(e => e.Versions).ThenInclude(v => v.Stages).ThenInclude(s => s.Scenario).ThenInclude(s => s.Vehicle)
            .AsSplitQuery().ToListAsync(ct);

    public Task<Exercise?> GetAsync(Guid exerciseId, CancellationToken ct = default) =>
        Full().FirstOrDefaultAsync(e => e.Id == exerciseId, ct);

    public async Task<ExerciseVersion?> GetVersionAsync(Guid versionId, CancellationToken ct = default)
    {
        var exerciseId = await db.ExerciseVersions.Where(v => v.Id == versionId).Select(v => (Guid?)v.ExerciseId).FirstOrDefaultAsync(ct);
        if (exerciseId is null) return null;
        var exercise = await GetAsync(exerciseId.Value, ct);
        return exercise?.Versions.First(v => v.Id == versionId);
    }

    public Task<bool> NameInUseAsync(string name, Guid? exceptExerciseId, CancellationToken ct = default) =>
        db.Exercises.AnyAsync(e => EF.Functions.ILike(e.Name, name) && e.Id != exceptExerciseId && e.Status == ExerciseStatus.Active, ct);

    public Task<List<string>> CodesWithPrefixAsync(string prefix, CancellationToken ct = default) =>
        db.Exercises.Where(e => e.Code.StartsWith(prefix)).Select(e => e.Code).ToListAsync(ct);

    public void Add(Exercise exercise) => db.Exercises.Add(exercise);

    public void Add(ExerciseVersion version) => db.ExerciseVersions.Add(version);

    public void Add(ExerciseStage stage) => db.ExerciseStages.Add(stage);

    public void RemoveStages(ExerciseVersion version)
    {
        db.EvaluationRules.RemoveRange(version.Stages.SelectMany(s => s.Rules));
        db.ExerciseStages.RemoveRange(version.Stages);
        version.Stages.Clear();
    }

    public async Task<(IReadOnlyList<ExerciseVersion> Items, int Total)> ListPendingAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var q = db.ExerciseVersions.AsNoTracking().Include(v => v.Exercise).ThenInclude(e => e.Owner).Where(v => v.Status == VersionStatus.Pending);
        var total = await q.CountAsync(ct);
        var items = await q.OrderBy(v => v.SubmittedAt).ThenBy(v => v.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<List<ClassExercise>> ListOpenClassExercisesAsync(Guid versionId, CancellationToken ct = default) =>
        db.ClassExercises.Where(c => c.VersionId == versionId && c.Status == ClassExerciseStatus.Open).ToListAsync(ct);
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
