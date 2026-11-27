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
        // tên lưu giữ chữ hoa (AGVS.CT-Duy) nên so bằng lower(); index duy nhất trên lower(username) (migration UsernameKeepsCase)
        var key = username.Trim().ToLowerInvariant();
        return db.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == key, ct);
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

    public async Task<HashSet<string>> ExistingUsernamesAsync(IReadOnlyCollection<string> usernames, CancellationToken ct = default)
    {
        var keys = usernames.Select(u => u.Trim().ToLowerInvariant()).Distinct().ToList();
        return new HashSet<string>(
            await db.Users.Where(u => keys.Contains(u.Username.ToLower())).Select(u => u.Username).ToListAsync(ct), StringComparer.OrdinalIgnoreCase);
    }

    public Task<List<string>> UsernamesStartingWithAsync(string prefix, CancellationToken ct = default)
    {
        var key = prefix.Trim().ToLowerInvariant();
        return db.Users.Where(u => u.Username.ToLower().StartsWith(key)).Select(u => u.Username).ToListAsync(ct);
    }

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

    /// <summary>Số xe lái được (F16D, F4D) đang dùng — không tính thiết bị kéo đẩy.</summary>
    public Task<int> CountActiveVehiclesAsync(CancellationToken ct = default) =>
        db.Vehicles.CountAsync(v => v.Status == CatalogStatus.Active
            && (v.Category == VehicleKind.TowbarTug || v.Category == VehicleKind.BaggageTractor), ct);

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

    /// <summary>Mã xe lái được (giới hạn tốc độ theo xe) — thiết bị kéo đẩy không có tốc độ riêng.</summary>
    public Task<List<string>> VehicleCodesAsync(CancellationToken ct = default) =>
        db.Vehicles.AsNoTracking()
            .Where(v => v.Category == VehicleKind.TowbarTug || v.Category == VehicleKind.BaggageTractor)
            .OrderBy(v => v.Code).Select(v => v.Code).ToListAsync(ct);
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

    public Task<List<Exercise>> ListForClientAsync(CancellationToken ct = default) =>
        db.Exercises.AsNoTracking().Include(e => e.Owner)
            .Include(e => e.Versions).ThenInclude(v => v.ReviewedBy)
            .Include(e => e.Versions).ThenInclude(v => v.Stages).ThenInclude(s => s.Rules).ThenInclude(r => r.ScoreRule)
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

internal sealed class SessionRepository(AgvsDbContext db) : ISessionRepository
{
    public Task<TrainingSession?> GetSessionAsync(Guid sessionId, CancellationToken ct = default) =>
        db.TrainingSessions.Include(s => s.Enrollment)
            .Include(s => s.Stages).ThenInclude(g => g.Steps)
            .Include(s => s.Stages).ThenInclude(g => g.Violations)
            .AsSplitQuery().FirstOrDefaultAsync(s => s.Id == sessionId, ct);

    public Task<ExerciseEnrollment?> GetEnrollmentAsync(Guid userId, Guid versionId, EnrollmentType type, CancellationToken ct = default) =>
        db.ExerciseEnrollments.FirstOrDefaultAsync(e => e.UserId == userId && e.VersionId == versionId && e.EnrollmentType == type, ct);

    public Task<List<ExerciseEnrollment>> ListEnrollmentsAsync(Guid userId, CancellationToken ct = default) =>
        db.ExerciseEnrollments.AsNoTracking().Where(e => e.UserId == userId).ToListAsync(ct);

    public void Add(TrainingSession session) => db.TrainingSessions.Add(session);

    public void Add(SessionStage stage) => db.SessionStages.Add(stage);

    public void Add(ExerciseEnrollment enrollment) => db.ExerciseEnrollments.Add(enrollment);

    public void RemoveStages(TrainingSession session)
    {
        db.SessionStages.RemoveRange(session.Stages); // vi phạm và bước xoá dây chuyền theo khoá ngoại
        session.Stages.Clear();
    }

    public async Task<Dictionary<Guid, Dictionary<int, Guid>>> StepIdsByScenarioAsync(IReadOnlyCollection<Guid> scenarioIds, CancellationToken ct = default)
    {
        var rows = await db.ScenarioSteps.AsNoTracking().Where(st => scenarioIds.Contains(st.Objective.ScenarioId))
            .Select(st => new { st.Objective.ScenarioId, st.StepOrder, st.Id }).ToListAsync(ct);
        return rows.GroupBy(r => r.ScenarioId).ToDictionary(g => g.Key, g => g.ToDictionary(r => (int)r.StepOrder, r => r.Id));
    }

    public Task<bool> TelemetryExistsAsync(Guid sessionId, int sequence, CancellationToken ct = default) =>
        db.SessionTelemetry.AnyAsync(t => t.SessionId == sessionId && t.Sequence == sequence, ct);

    public void Add(SessionTelemetry batch) => db.SessionTelemetry.Add(batch);

    public Task<List<TrainingSession>> ListStaleSessionsAsync(DateTimeOffset cutoff, int limit, CancellationToken ct = default) =>
        db.TrainingSessions.Include(s => s.Enrollment)
            .Where(s => s.Outcome == SessionOutcome.InProgress && (s.LastHeartbeatAt ?? s.StartedAt) < cutoff)
            .OrderBy(s => s.StartedAt).Take(limit).ToListAsync(ct);
}

internal sealed class ClassRepository(AgvsDbContext db) : IClassRepository
{
    private IQueryable<ClassExercise> Assignments() =>
        db.ClassExercises.Include(a => a.Class).Include(a => a.Version).ThenInclude(v => v.Exercise).Include(a => a.AssignedBy);

    public Task<TrainingClass?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return db.Classes.Include(c => c.Instructor).FirstOrDefaultAsync(c => c.Code == normalized, ct);
    }

    public Task<TrainingClass?> GetClassAsync(Guid classId, CancellationToken ct = default) =>
        db.Classes.Include(c => c.Instructor).FirstOrDefaultAsync(c => c.Id == classId, ct);

    public async Task<(IReadOnlyList<TrainingClass> Items, int Total)> ListClassesAsync(
        Guid? instructorId, ClassStatus? status, string? q, int page, int pageSize, CancellationToken ct = default)
    {
        var rows = db.Classes.AsNoTracking().Include(c => c.Instructor)
            .Where(c => (instructorId == null || c.InstructorId == instructorId) && (status == null || c.Status == status));
        if (!string.IsNullOrWhiteSpace(q)) rows = rows.Where(c => EF.Functions.ILike(c.Name, $"%{q.Trim()}%"));
        var total = await rows.CountAsync(ct);
        var items = await rows.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public async Task<Dictionary<Guid, ClassCounts>> ClassCountsAsync(IReadOnlyCollection<Guid> classIds, CancellationToken ct = default)
    {
        var members = await db.ClassMembers.Where(m => classIds.Contains(m.ClassId)).GroupBy(m => m.ClassId)
            .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count, ct);
        var open = await db.ClassExercises.Where(a => classIds.Contains(a.ClassId) && a.Status == ClassExerciseStatus.Open).GroupBy(a => a.ClassId)
            .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count, ct);
        return classIds.ToDictionary(id => id, id => new ClassCounts(members.GetValueOrDefault(id), open.GetValueOrDefault(id)));
    }

    public Task<bool> ClassCodeExistsAsync(string code, CancellationToken ct = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return db.Classes.AnyAsync(c => c.Code == normalized, ct);
    }

    public Task<bool> ClassNameInUseAsync(Guid instructorId, string name, Guid? exceptClassId, CancellationToken ct = default) =>
        db.Classes.AnyAsync(c => c.InstructorId == instructorId && c.Id != exceptClassId && EF.Functions.ILike(c.Name, name), ct);

    public void Add(TrainingClass trainingClass) => db.Classes.Add(trainingClass);

    public Task<List<ClassMember>> ListMembersAsync(Guid classId, CancellationToken ct = default) =>
        db.ClassMembers.Include(m => m.User).Include(m => m.AddedBy).Where(m => m.ClassId == classId)
            .OrderBy(m => m.JoinedAt).ThenBy(m => m.User.Username).ToListAsync(ct);

    public Task<ClassMember?> GetMemberAsync(Guid classId, Guid userId, CancellationToken ct = default) =>
        db.ClassMembers.FirstOrDefaultAsync(m => m.ClassId == classId && m.UserId == userId, ct);

    public void Add(ClassMember member) => db.ClassMembers.Add(member);

    public void Remove(ClassMember member) => db.ClassMembers.Remove(member);

    public Task<List<User>> FindUsersByUsernamesAsync(IReadOnlyCollection<string> usernames, CancellationToken ct = default)
    {
        var keys = usernames.Select(u => u.Trim().ToLowerInvariant()).Distinct().ToList();
        return db.Users.Where(u => keys.Contains(u.Username.ToLower())).ToListAsync(ct);
    }

    public Task<List<ClassMember>> ListMembershipsAsync(Guid userId, CancellationToken ct = default) =>
        db.ClassMembers.AsNoTracking().Include(m => m.Class).ThenInclude(c => c.Instructor)
            .Where(m => m.UserId == userId).OrderBy(m => m.JoinedAt).ToListAsync(ct);

    public Task<List<ClassExercise>> ListAssignmentsAsync(Guid classId, CancellationToken ct = default) =>
        Assignments().Where(a => a.ClassId == classId).OrderByDescending(a => a.CreatedAt).ThenBy(a => a.Id).ToListAsync(ct);

    public Task<ClassExercise?> GetAssignmentAsync(Guid assignmentId, CancellationToken ct = default) =>
        Assignments().FirstOrDefaultAsync(a => a.Id == assignmentId, ct);

    public Task<ClassExercise?> FindAssignmentAsync(Guid classId, Guid versionId, CancellationToken ct = default) =>
        Assignments().FirstOrDefaultAsync(a => a.ClassId == classId && a.VersionId == versionId, ct);

    public Task<List<ClassExercise>> ListOpenAssignmentsAsync(Guid classId, CancellationToken ct = default) =>
        Assignments().Where(a => a.ClassId == classId && a.Status == ClassExerciseStatus.Open).ToListAsync(ct);

    public Task<List<ClassExercise>> ListOpenAssignmentsForUserAsync(Guid userId, CancellationToken ct = default) =>
        Assignments().AsNoTracking()
            .Where(a => a.Status == ClassExerciseStatus.Open && db.ClassMembers.Any(m => m.ClassId == a.ClassId && m.UserId == userId))
            .OrderBy(a => a.CreatedAt).ThenBy(a => a.Id).ToListAsync(ct);

    public void Add(ClassExercise assignment) => db.ClassExercises.Add(assignment);

    public Task<List<ExerciseEnrollment>> GetAssignedEnrollmentsAsync(Guid versionId, IReadOnlyCollection<Guid> userIds, CancellationToken ct = default) =>
        db.ExerciseEnrollments.Where(e => e.VersionId == versionId && e.EnrollmentType == EnrollmentType.Assigned && userIds.Contains(e.UserId)).ToListAsync(ct);

    public Task<List<ExerciseEnrollment>> GetAssignedEnrollmentsForUserAsync(Guid userId, IReadOnlyCollection<Guid> versionIds, CancellationToken ct = default) =>
        db.ExerciseEnrollments.AsNoTracking()
            .Where(e => e.UserId == userId && e.EnrollmentType == EnrollmentType.Assigned && versionIds.Contains(e.VersionId)).ToListAsync(ct);

    public void Add(ExerciseEnrollment enrollment) => db.ExerciseEnrollments.Add(enrollment);

    public Task<int> CountPassedAsync(Guid versionId, IReadOnlyCollection<Guid> userIds, CancellationToken ct = default) =>
        db.ExerciseEnrollments.CountAsync(e => e.VersionId == versionId && e.EnrollmentType == EnrollmentType.Assigned
            && e.Status == EnrollmentStatus.Passed && userIds.Contains(e.UserId), ct);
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
    public async Task<bool> AddDownloadAsync(ReleaseApp app, string version, string fileName, CancellationToken ct = default) =>
        await db.Releases.Where(r => r.App == app && r.Version == version && r.FileName == fileName)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.DownloadCount, r => r.DownloadCount + 1), ct) > 0;

    public async Task<long> CountDownloadsAsync(ReleaseApp app, CancellationToken ct = default) =>
        await db.Releases.Where(r => r.App == app).SumAsync(r => (long?)r.DownloadCount, ct) ?? 0;

    public Task<Release?> GetLatestAsync(ReleaseApp app, CancellationToken ct = default) =>
        db.Releases.AsNoTracking().Where(r => r.App == app && r.Status == ReleaseStatus.Published).OrderByDescending(r => r.ReleasedAt).FirstOrDefaultAsync(ct);

    public Task<bool> AnyAsync(CancellationToken ct = default) => db.Releases.AnyAsync(ct);

    public void Add(Release release) => db.Releases.Add(release);

    public async Task<(IReadOnlyList<Release> Items, int Total)> ListAsync(ReleaseApp? app, int page, int pageSize, CancellationToken ct = default)
    {
        var q = db.Releases.AsNoTracking().Include(r => r.PublishedBy).AsQueryable();
        if (app is { } a) q = q.Where(r => r.App == a);
        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(r => r.ReleasedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<Release?> GetAsync(Guid id, CancellationToken ct = default) =>
        db.Releases.Include(r => r.PublishedBy).FirstOrDefaultAsync(r => r.Id == id, ct);

    public Task<List<Release>> ListPublishedAsync(ReleaseApp app, CancellationToken ct = default) =>
        db.Releases.Where(r => r.App == app && r.Status == ReleaseStatus.Published).ToListAsync(ct);

    public Task<Release?> GetPreviousAsync(ReleaseApp app, DateTimeOffset before, CancellationToken ct = default) =>
        db.Releases.Include(r => r.PublishedBy)
            .Where(r => r.App == app && r.Status == ReleaseStatus.Superseded && r.ReleasedAt < before)
            .OrderByDescending(r => r.ReleasedAt).FirstOrDefaultAsync(ct);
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
        catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: Npgsql.PostgresErrorCodes.UniqueViolation })
        {
            throw new UniqueViolationException(ex);
        }
    }
}

internal sealed class ResultRepository(AgvsDbContext db) : IResultRepository
{
    public Task<List<ClassExercise>> ListAssignmentsAsync(Guid? instructorId, Guid? classId, Guid? exerciseId, CancellationToken ct = default) =>
        db.ClassExercises.AsNoTracking().Include(a => a.Class).Include(a => a.Version).ThenInclude(v => v.Exercise)
            .Where(a => a.Status != ClassExerciseStatus.Cancelled
                && (instructorId == null || a.Class.InstructorId == instructorId)
                && (classId == null || a.ClassId == classId)
                && (exerciseId == null || a.Version.ExerciseId == exerciseId))
            .ToListAsync(ct);

    public Task<List<ClassMember>> ListMembersAsync(IReadOnlyCollection<Guid> classIds, CancellationToken ct = default) =>
        db.ClassMembers.AsNoTracking().Include(m => m.User).Where(m => classIds.Contains(m.ClassId)).ToListAsync(ct);

    public Task<List<ExerciseEnrollment>> ListAssignedEnrollmentsAsync(
        IReadOnlyCollection<Guid> versionIds, IReadOnlyCollection<Guid> userIds, CancellationToken ct = default) =>
        db.ExerciseEnrollments.AsNoTracking()
            .Where(e => e.EnrollmentType == EnrollmentType.Assigned && versionIds.Contains(e.VersionId) && userIds.Contains(e.UserId))
            .ToListAsync(ct);

    public Task<List<ExerciseEnrollment>> ListSelfEnrollmentsAsync(
        IReadOnlyCollection<Guid>? userIds, Guid? exerciseId, CancellationToken ct = default) =>
        db.ExerciseEnrollments.AsNoTracking()
            .Include(e => e.User).Include(e => e.Version).ThenInclude(v => v.Exercise)
            .Where(e => (e.EnrollmentType == EnrollmentType.Learn || e.EnrollmentType == EnrollmentType.Practice)
                && e.AttemptCount > 0 && e.User.Role == UserRole.Trainee
                && (userIds == null || userIds.Contains(e.UserId))
                && (exerciseId == null || e.Version.ExerciseId == exerciseId))
            .ToListAsync(ct);

    public async Task<Dictionary<Guid, Guid>> LatestSessionIdsAsync(IReadOnlyCollection<Guid> enrollmentIds, CancellationToken ct = default)
    {
        if (enrollmentIds.Count == 0) return [];
        var rows = await db.TrainingSessions.AsNoTracking()
            .Where(s => enrollmentIds.Contains(s.EnrollmentId) && s.Outcome != SessionOutcome.InProgress)
            .GroupBy(s => s.EnrollmentId)
            .Select(g => g.OrderByDescending(s => s.StartedAt).Select(s => new { s.EnrollmentId, s.Id }).First())
            .ToListAsync(ct);
        return rows.ToDictionary(r => r.EnrollmentId, r => r.Id);
    }

    public async Task<List<MistakeCount>> CountMistakesAsync(
        IReadOnlyCollection<Guid> enrollmentIds, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct = default)
    {
        var rows = await db.ViolationEvents.AsNoTracking()
            .Where(v => enrollmentIds.Contains(v.SessionStage.Session.EnrollmentId)
                && (from == null || v.SessionStage.Session.StartedAt >= from)
                && (to == null || v.SessionStage.Session.StartedAt <= to))
            .GroupBy(v => new { v.SessionStage.Session.EnrollmentId, v.MistakeType })
            .Select(g => new { g.Key.EnrollmentId, g.Key.MistakeType, Count = g.Count() })
            .ToListAsync(ct);
        return [.. rows.Select(r => new MistakeCount(r.EnrollmentId, r.MistakeType, r.Count))];
    }

    public Task<TrainingSession?> GetSessionDetailAsync(Guid sessionId, CancellationToken ct = default) =>
        db.TrainingSessions.AsNoTracking()
            .Include(s => s.WeatherPreset)
            .Include(s => s.Enrollment).ThenInclude(e => e.User)
            .Include(s => s.Enrollment).ThenInclude(e => e.Version).ThenInclude(v => v.Exercise)
            .Include(s => s.Enrollment).ThenInclude(e => e.Version).ThenInclude(v => v.Stages).ThenInclude(st => st.Scenario)
            .Include(s => s.Stages).ThenInclude(g => g.Steps).ThenInclude(p => p.Step)
            .Include(s => s.Stages).ThenInclude(g => g.Violations).ThenInclude(v => v.Rule)
            .AsSplitQuery().FirstOrDefaultAsync(s => s.Id == sessionId, ct);

    public Task<TrainingSession?> GetSessionForUpdateAsync(Guid sessionId, CancellationToken ct = default) =>
        db.TrainingSessions.Include(s => s.Enrollment).ThenInclude(e => e.User)
            .Include(s => s.Enrollment).ThenInclude(e => e.Version).ThenInclude(v => v.Exercise)
            .Include(s => s.Enrollment).ThenInclude(e => e.Version).ThenInclude(v => v.Stages).ThenInclude(st => st.Scenario)
            .AsSplitQuery().FirstOrDefaultAsync(s => s.Id == sessionId, ct);

    public Task<List<SessionTelemetry>> ListTelemetryAsync(Guid sessionId, CancellationToken ct = default) =>
        db.SessionTelemetry.AsNoTracking().Where(t => t.SessionId == sessionId).OrderBy(t => t.Sequence).ToListAsync(ct);

    public Task<bool> IsInInstructorClassAsync(Guid instructorId, Guid userId, CancellationToken ct = default) =>
        db.ClassMembers.AnyAsync(m => m.UserId == userId && m.Class.InstructorId == instructorId, ct);

    public Task<bool> IsAssignedByAsync(Guid actorId, Guid traineeId, Guid versionId, CancellationToken ct = default) =>
        db.ClassExercises.AnyAsync(a => a.AssignedById == actorId && a.VersionId == versionId && a.Status != ClassExerciseStatus.Cancelled
            && db.ClassMembers.Any(m => m.ClassId == a.ClassId && m.UserId == traineeId), ct);

    public Task<List<Guid>> ListTraineeIdsAsync(Guid? instructorId, Guid? classId, CancellationToken ct = default) =>
        db.ClassMembers.AsNoTracking()
            .Where(m => (instructorId == null || m.Class.InstructorId == instructorId) && (classId == null || m.ClassId == classId)
                && m.User.Role == UserRole.Trainee)
            .Select(m => m.UserId).Distinct().ToListAsync(ct);

    private IQueryable<TrainingSession> Sessions(IReadOnlyCollection<Guid>? userIds) =>
        db.TrainingSessions.AsNoTracking().Where(s => userIds == null || userIds.Contains(s.Enrollment.UserId));

    public Task<List<TrainingSession>> ListSessionsAsync(
        IReadOnlyCollection<Guid>? userIds, SessionOutcome? outcome, bool endedOnly, bool traineesOnly, int limit, CancellationToken ct = default) =>
        Sessions(userIds)
            .Include(s => s.Enrollment).ThenInclude(e => e.User)
            .Include(s => s.Enrollment).ThenInclude(e => e.Version).ThenInclude(v => v.Exercise)
            .Include(s => s.Enrollment).ThenInclude(e => e.Version).ThenInclude(v => v.Stages).ThenInclude(st => st.Scenario)
            .Where(s => (outcome == null || s.Outcome == outcome) && (!endedOnly || s.Outcome != SessionOutcome.InProgress)
                && (!traineesOnly || s.Enrollment.User.Role == UserRole.Trainee))
            .OrderByDescending(s => s.StartedAt).ThenBy(s => s.Id).Take(limit)
            .AsSplitQuery().ToListAsync(ct);

    public Task<int> CountTraineeSessionsAsync(IReadOnlyCollection<Guid>? userIds, SessionOutcome outcome, CancellationToken ct = default) =>
        Sessions(userIds).CountAsync(s => s.Outcome == outcome && s.Enrollment.User.Role == UserRole.Trainee, ct);

    public Task<Guid?> GetClassInstructorIdAsync(Guid classId, CancellationToken ct = default) =>
        db.Classes.Where(c => c.Id == classId).Select(c => (Guid?)c.InstructorId).FirstOrDefaultAsync(ct);

    public Task<List<ExerciseEnrollment>> ListEnrollmentsWithVersionAsync(Guid userId, CancellationToken ct = default) =>
        db.ExerciseEnrollments.AsNoTracking()
            .Include(e => e.Version).ThenInclude(v => v.Exercise)
            .Include(e => e.Version).ThenInclude(v => v.Stages).ThenInclude(st => st.Scenario)
            .Where(e => e.UserId == userId).AsSplitQuery().ToListAsync(ct);

    public Task<int> CountActiveUsersAsync(CancellationToken ct = default) => db.Users.CountAsync(u => u.Status == UserStatus.Active, ct);

    public Task<int> CountLatestVersionsAsync(VersionStatus status, Guid? ownerId, CancellationToken ct = default) =>
        db.Exercises.CountAsync(e => (ownerId == null || e.OwnerId == ownerId)
            && e.Versions.OrderByDescending(v => v.VersionNumber).Select(v => v.Status).FirstOrDefault() == status, ct);

    public Task<int> CountActiveClassesAsync(Guid? instructorId, CancellationToken ct = default) =>
        db.Classes.CountAsync(c => c.Status == ClassStatus.Active && (instructorId == null || c.InstructorId == instructorId), ct);

    public Task<int> CountOpenAssignmentsAsync(Guid? instructorId, CancellationToken ct = default) =>
        db.ClassExercises.CountAsync(a => a.Status == ClassExerciseStatus.Open && (instructorId == null || a.Class.InstructorId == instructorId), ct);
}

internal sealed class ManualRepository(AgvsDbContext db) : IManualRepository
{
    public Task<Syllabus?> GetSyllabusAsync(Guid syllabusId, CancellationToken ct = default) =>
        db.Syllabi.AsNoTracking().FirstOrDefaultAsync(s => s.Id == syllabusId, ct);

    public Task<List<Syllabus>> ListSyllabiAsync(CancellationToken ct = default) =>
        db.Syllabi.AsNoTracking().OrderBy(s => s.Code).ToListAsync(ct);

    private IQueryable<ManualEdition> Current(bool withDetails)
    {
        var q = db.ManualEditions.AsNoTracking().Include(e => e.UploadedBy).AsQueryable();
        if (withDetails) q = q.Include(e => e.Pages).Include(e => e.Sections).Include(e => e.Quotes).AsSplitQuery();
        return q.Where(e => e.CreatedAt == db.ManualEditions.Where(o => o.SyllabusId == e.SyllabusId).Max(o => o.CreatedAt));
    }

    public Task<ManualEdition?> GetCurrentAsync(Guid syllabusId, bool withDetails, CancellationToken ct = default) =>
        Current(withDetails).FirstOrDefaultAsync(e => e.SyllabusId == syllabusId, ct);

    public Task<List<ManualEdition>> ListCurrentAsync(CancellationToken ct = default) => Current(true).ToListAsync(ct);

    public Task<ManualEdition?> FindAsync(Guid syllabusId, string issue, string revision, CancellationToken ct = default) =>
        db.ManualEditions.Include(e => e.Pages)
            .FirstOrDefaultAsync(e => e.SyllabusId == syllabusId && e.Issue == issue && e.Revision == revision, ct);

    public async Task<ManualPage?> GetPageAsync(Guid syllabusId, short pageIndex, CancellationToken ct = default)
    {
        var edition = await Current(false).Where(e => e.SyllabusId == syllabusId).Select(e => (Guid?)e.Id).FirstOrDefaultAsync(ct);
        return edition is null ? null
            : await db.ManualPages.AsNoTracking().FirstOrDefaultAsync(p => p.EditionId == edition && p.PageIndex == pageIndex, ct);
    }

    public void Add(ManualEdition edition) => db.ManualEditions.Add(edition);
    public void Remove(ManualEdition edition) => db.ManualEditions.Remove(edition);

    public async Task<List<ReferenceText>> ListReferenceTextsAsync(CancellationToken ct = default)
    {
        var scenarios = await db.Scenarios.AsNoTracking().Where(s => s.ManualSection != null)
            .Select(s => new ReferenceText(s.ManualSection!, s.Syllabus.Code)).ToListAsync(ct);
        var steps = await db.ScenarioSteps.AsNoTracking().Where(s => s.ManualReference != null)
            .Select(s => new ReferenceText(s.ManualReference!, s.Objective.Scenario.Syllabus.Code)).ToListAsync(ct);
        // bài tập: giáo trình mặc định lấy theo kịch bản stage đầu (mọi stage cùng xe → cùng giáo trình, BR-37)
        var versions = await db.ExerciseVersions.AsNoTracking()
            .Select(v => new ReferenceText(v.ReferenceProcedure, v.Stages.OrderBy(st => st.StageNumber).Select(st => st.Scenario.Syllabus.Code).FirstOrDefault()))
            .ToListAsync(ct);
        var rules = await db.EvaluationRules.AsNoTracking()
            .Select(r => new ReferenceText(r.Source, r.Stage.Scenario.Syllabus.Code)).ToListAsync(ct);
        var zones = await db.Maps.AsNoTracking().Select(m => m.SpeedZones).ToListAsync(ct);
        var zoneSources = zones.SelectMany(json =>
            System.Text.Json.JsonDocument.Parse(json).RootElement.EnumerateArray()
                .Where(z => z.TryGetProperty("source", out var src) && src.ValueKind == System.Text.Json.JsonValueKind.String)
                .Select(z => new ReferenceText(z.GetProperty("source").GetString()!, null)).ToList());
        return [.. scenarios, .. steps, .. versions, .. rules, .. zoneSources];
    }

    public Task<List<Scenario>> ListScenariosWithStepsAsync(IReadOnlyCollection<Guid> scenarioIds, CancellationToken ct = default) =>
        db.Scenarios.AsNoTracking().Include(s => s.Syllabus).Include(s => s.Objectives).ThenInclude(o => o.Steps)
            .Where(s => scenarioIds.Contains(s.Id)).AsSplitQuery().ToListAsync(ct);
}
