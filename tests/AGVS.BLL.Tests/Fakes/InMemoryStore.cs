using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Tests.Fakes;

/// <summary>Kho giả trong bộ nhớ thay cho DAL — test BLL không cần CSDL. Dùng chung cho mọi test service.</summary>
public sealed class InMemoryStore : IUserRepository, IRefreshTokenRepository, ILaunchTicketRepository, IAuditLogRepository, ICatalogRepository, ISettingsRepository, IExerciseRepository, IUnitOfWork
{
    public List<User> Users { get; } = [];
    public List<RefreshToken> Tokens { get; } = [];
    public List<LaunchTicket> Tickets { get; } = [];
    public List<AuditLog> Audit { get; } = [];
    public List<Vehicle> Vehicles { get; } = [];
    public List<VehicleComponent> Components { get; } = [];
    public List<Syllabus> Syllabi { get; } = [];
    public List<ApronMap> Maps { get; } = [];
    public List<Scenario> Scenarios { get; } = [];
    /// <summary>Stage của các phiên bản bài tập (đặt sẵn Version để kiểm tra READY/PUBLISHED).</summary>
    public List<ExerciseStage> Stages { get; } = [];
    public List<WeatherPreset> Presets { get; } = [];
    public List<ScoreRule> ScoreRules { get; } = [];
    public List<Exercise> Exercises { get; } = [];
    public List<ExerciseVersion> Versions { get; } = [];
    public List<ClassExercise> ClassExercises { get; } = [];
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

    private List<AuditLog> FilterAudit(AuditQuery q)
    {
        var rows = Audit.Where(a => a.OccurredAt >= q.From && a.OccurredAt <= q.To
            && (q.UserId == null || a.UserId == q.UserId) && (string.IsNullOrEmpty(q.Action) || a.Action == q.Action)
            && (string.IsNullOrWhiteSpace(q.TargetType) || a.TargetType == q.TargetType)).OrderByDescending(a => a.OccurredAt).ToList();
        foreach (var a in rows) a.User = Users.First(u => u.Id == a.UserId);
        return rows;
    }

    public Task<(IReadOnlyList<AuditLog> Items, int Total)> ListAsync(AuditQuery query, int page, int pageSize, CancellationToken ct = default)
    {
        var rows = FilterAudit(query);
        IReadOnlyList<AuditLog> items = [.. rows.Skip((page - 1) * pageSize).Take(pageSize)];
        return Task.FromResult((items, rows.Count));
    }

    public Task<IReadOnlyList<AuditLog>> ListForExportAsync(AuditQuery query, int limit, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<AuditLog>>([.. FilterAudit(query).Take(limit)]);

    // ───────────────────────────── ICatalogRepository

    private static readonly VersionStatus[] Approved = [VersionStatus.Ready, VersionStatus.Published];

    public Task<List<Vehicle>> ListVehiclesAsync(CatalogStatus? status, CancellationToken ct = default) =>
        Task.FromResult(Vehicles.Where(v => status == null || v.Status == status).OrderBy(v => v.Code).ToList());

    public Task<Vehicle?> GetVehicleAsync(Guid vehicleId, bool withComponents, CancellationToken ct = default)
    {
        var v = Vehicles.FirstOrDefault(x => x.Id == vehicleId);
        if (v is not null && withComponents) v.Components = [.. Components.Where(c => c.VehicleId == v.Id)];
        return Task.FromResult(v);
    }

    public Task<int> CountActiveVehiclesAsync(CancellationToken ct = default) =>
        Task.FromResult(Vehicles.Count(v => v.Status == CatalogStatus.Active));

    public Task<Dictionary<Guid, string>> VehicleSyllabusCodesAsync(CancellationToken ct = default) =>
        Task.FromResult(Scenarios.GroupBy(s => s.VehicleId).ToDictionary(g => g.Key, g => Syllabi.First(y => y.Id == g.First().SyllabusId).Code));

    public Task<VehicleComponent?> GetComponentAsync(Guid vehicleId, Guid componentId, CancellationToken ct = default) =>
        Task.FromResult(Components.FirstOrDefault(c => c.Id == componentId && c.VehicleId == vehicleId));

    public Task<bool> HighlightKeyInUseAsync(Guid vehicleId, string highlightKey, Guid? exceptComponentId, CancellationToken ct = default) =>
        Task.FromResult(Components.Any(c => c.VehicleId == vehicleId && c.HighlightKey == highlightKey && c.Id != exceptComponentId));

    public void Add(VehicleComponent component) => Components.Add(component);

    public void Remove(VehicleComponent component) => Components.Remove(component);

    public Task<List<Syllabus>> ListSyllabiAsync(CancellationToken ct = default) => Task.FromResult(Syllabi.ToList());

    public Task<List<ApronMap>> ListMapsAsync(CancellationToken ct = default) => Task.FromResult(Maps.ToList());

    public Task<List<Scenario>> ListScenariosAsync(Guid? vehicleId, ExerciseGroup? group, CatalogStatus? status, CancellationToken ct = default) =>
        Task.FromResult(Scenarios.Select(Link)
            .Where(s => (vehicleId == null || s.VehicleId == vehicleId) && (group == null || s.ExerciseGroup == group) && (status == null || s.Status == status))
            .OrderBy(s => s.Vehicle.Code).ThenBy(s => s.Code).ToList());

    public Task<Scenario?> GetScenarioAsync(Guid scenarioId, CancellationToken ct = default) =>
        Task.FromResult(Scenarios.Where(s => s.Id == scenarioId).Select(Link).FirstOrDefault());

    private Scenario Link(Scenario s)
    {
        s.Vehicle = Vehicles.First(v => v.Id == s.VehicleId);
        s.Map = Maps.First(m => m.Id == s.MapId);
        s.Syllabus = Syllabi.First(y => y.Id == s.SyllabusId);
        return s;
    }

    public Task<int> CountApprovedExercisesUsingAsync(Guid scenarioId, CancellationToken ct = default) =>
        Task.FromResult(Stages.Where(st => st.ScenarioId == scenarioId && Approved.Contains(st.Version.Status)).Select(st => st.Version.ExerciseId).Distinct().Count());

    public Task<HashSet<string>> FaultCodesUsedByApprovedAsync(Guid scenarioId, CancellationToken ct = default) =>
        Task.FromResult(Stages.Where(st => st.ScenarioId == scenarioId && st.FaultCode != null && Approved.Contains(st.Version.Status)).Select(st => st.FaultCode!).ToHashSet());

    // ───────────────────────────── ISettingsRepository

    public Task<List<WeatherPreset>> ListPresetsAsync(CatalogStatus? status, CancellationToken ct = default) =>
        Task.FromResult(Presets.Where(p => status == null || p.Status == status).ToList());

    public Task<WeatherPreset?> GetPresetAsync(Guid presetId, CancellationToken ct = default) =>
        Task.FromResult(Presets.FirstOrDefault(p => p.Id == presetId));

    public Task<bool> PresetNameInUseAsync(string name, Guid? exceptPresetId, CancellationToken ct = default) =>
        Task.FromResult(Presets.Any(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase) && p.Id != exceptPresetId));

    public void Add(WeatherPreset preset) => Presets.Add(preset);

    public Task<int> CountApprovedVersionsUsingPresetAsync(Guid presetId, CancellationToken ct = default) =>
        Task.FromResult(Stages.Where(st => (st.StartWeatherPresetId == presetId || st.ChangeWeatherPresetId == presetId) && Approved.Contains(st.Version.Status))
            .Select(st => st.Version).Distinct().Count());

    public Task<List<ScoreRule>> ListScoreRulesAsync(CancellationToken ct = default) => Task.FromResult(ScoreRules.ToList());

    public Task<List<ApronMap>> ListMapsForUpdateAsync(CancellationToken ct = default) => Task.FromResult(Maps.ToList());

    public Task<List<Scenario>> ListActiveScenariosForUpdateAsync(CancellationToken ct = default) =>
        Task.FromResult(Scenarios.Where(s => s.Status == CatalogStatus.Active).Select(Link).ToList());

    public Task<List<string>> VehicleCodesAsync(CancellationToken ct = default) => Task.FromResult(Vehicles.Select(v => v.Code).ToList());

    // ───────────────────────────── IExerciseRepository

    private Exercise LinkExercise(Exercise e)
    {
        e.Owner = Users.First(u => u.Id == e.OwnerId);
        e.Versions = [.. Versions.Where(v => v.ExerciseId == e.Id)];
        foreach (var v in e.Versions)
        {
            v.Exercise = e;
            v.ReviewedBy = v.ReviewedById is { } r ? Users.First(u => u.Id == r) : null;
            foreach (var s in v.Stages)
            {
                s.Version = v;
                s.Scenario = Link(Scenarios.First(x => x.Id == s.ScenarioId));
                foreach (var rule in s.Rules) rule.ScoreRule = ScoreRules.FirstOrDefault(x => x.Id == rule.ScoreRuleId);
            }
        }
        return e;
    }

    public Task<List<Exercise>> ListWithVersionsAsync(CancellationToken ct = default) => Task.FromResult(Exercises.Select(LinkExercise).ToList());

    public Task<Exercise?> GetAsync(Guid exerciseId, CancellationToken ct = default) =>
        Task.FromResult(Exercises.Where(e => e.Id == exerciseId).Select(LinkExercise).FirstOrDefault());

    public Task<ExerciseVersion?> GetVersionAsync(Guid versionId, CancellationToken ct = default)
    {
        var v = Versions.FirstOrDefault(x => x.Id == versionId);
        if (v is not null) LinkExercise(Exercises.First(e => e.Id == v.ExerciseId));
        return Task.FromResult(v);
    }

    public Task<bool> NameInUseAsync(string name, Guid? exceptExerciseId, CancellationToken ct = default) =>
        Task.FromResult(Exercises.Any(e => string.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase) && e.Id != exceptExerciseId && e.Status == ExerciseStatus.Active));

    public Task<List<string>> CodesWithPrefixAsync(string prefix, CancellationToken ct = default) =>
        Task.FromResult(Exercises.Where(e => e.Code.StartsWith(prefix, StringComparison.Ordinal)).Select(e => e.Code).ToList());

    public void Add(Exercise exercise)
    {
        Exercises.Add(exercise);
        foreach (var v in exercise.Versions) Add(v);
    }

    public void Add(ExerciseVersion version)
    {
        if (!Versions.Contains(version)) Versions.Add(version);
    }

    public void Add(ExerciseStage stage)
    {
        var v = Versions.First(x => x.Id == stage.VersionId);
        if (!v.Stages.Contains(stage)) v.Stages.Add(stage);
    }

    public void RemoveStages(ExerciseVersion version) => version.Stages.Clear();

    public Task<(IReadOnlyList<ExerciseVersion> Items, int Total)> ListPendingAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var list = Versions.Where(v => v.Status == VersionStatus.Pending).OrderBy(v => v.SubmittedAt).ToList();
        foreach (var v in list) LinkExercise(Exercises.First(e => e.Id == v.ExerciseId));
        IReadOnlyList<ExerciseVersion> items = [.. list.Skip((page - 1) * pageSize).Take(pageSize)];
        return Task.FromResult((items, list.Count));
    }

    public Task<List<ClassExercise>> ListOpenClassExercisesAsync(Guid versionId, CancellationToken ct = default) =>
        Task.FromResult(ClassExercises.Where(c => c.VersionId == versionId && c.Status == ClassExerciseStatus.Open).ToList());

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
