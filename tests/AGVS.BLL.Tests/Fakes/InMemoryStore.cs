using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Tests.Fakes;

/// <summary>Kho giả trong bộ nhớ thay cho DAL — test BLL không cần CSDL. Dùng chung cho mọi test service.</summary>
public sealed partial class InMemoryStore : IUserRepository, IRefreshTokenRepository, ILaunchTicketRepository, IAuditLogRepository, ICatalogRepository, ISettingsRepository, IExerciseRepository, IClassRepository, ISessionRepository, IResultRepository, IReleaseRepository, IUnitOfWork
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
    public List<ScoringWeight> ScoringWeights { get; } = [];
    public List<Exercise> Exercises { get; } = [];
    public List<ExerciseVersion> Versions { get; } = [];
    public List<ClassExercise> ClassExercises { get; } = [];
    public List<TrainingClass> Classes { get; } = [];
    /// <summary>Khoá học; có sẵn "Khoá chung" như migration (lớp tạo trong test không gán khoá thuộc khoá này).</summary>
    public List<Course> Courses { get; } =
    [
        new Course { Id = AGVS.DAL.Postgres.ReferenceData.DefaultCourseId, Code = AGVS.DAL.Postgres.ReferenceData.DefaultCourseCode, Name = "Khoá chung" },
    ];
    public List<ClassMember> Members { get; } = [];
    public List<ExerciseEnrollment> Enrollments { get; } = [];
    public List<TrainingSession> Sessions { get; } = [];
    public List<SessionTelemetry> Telemetry { get; } = [];
    public List<Release> Releases { get; } = [];
    public int SaveCount { get; private set; }
    /// <summary>Đặt true để lần lưu kế tiếp giả lập sửa đồng thời.</summary>
    public bool FailNextSaveWithConflict { get; set; }
    /// <summary>Số lần lưu kế tiếp giả lập vi phạm khoá duy nhất (yêu cầu khác cùng lúc đã ghi trước).</summary>
    public int FailSavesWithUniqueViolation { get; set; }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.Id == id));

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => string.Equals(u.Username, username.Trim(), StringComparison.OrdinalIgnoreCase)));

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
        Task.FromResult(Users.Select(u => u.Username).Where(n => usernames.Contains(n, StringComparer.OrdinalIgnoreCase)).ToHashSet(StringComparer.OrdinalIgnoreCase));

    public Task<List<string>> UsernamesStartingWithAsync(string prefix, CancellationToken ct = default) =>
        Task.FromResult(Users.Select(u => u.Username).Where(n => n.StartsWith(prefix.Trim(), StringComparison.OrdinalIgnoreCase)).ToList());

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

    public Task<bool> IsSessionActiveAsync(Guid userId, Guid sessionId, DateTimeOffset now, CancellationToken ct = default) =>
        Task.FromResult(Tokens.Any(t => t.UserId == userId && t.SessionId == sessionId && t.RevokedAt is null && t.ExpiresAt > now));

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

    public Task<List<Vehicle>> ListVehiclesAsync(VehicleStatus? status, CancellationToken ct = default, bool trash = false) =>
        Task.FromResult(Vehicles.Where(v => (status == null || v.Status == status) && (trash ? v.DeletedAt != null : v.DeletedAt == null)).OrderBy(v => v.Code).ToList());

    public Task<Vehicle?> GetVehicleAsync(Guid vehicleId, bool withComponents, CancellationToken ct = default)
    {
        var v = Vehicles.FirstOrDefault(x => x.Id == vehicleId);
        if (v is not null && withComponents) v.Components = [.. Components.Where(c => c.VehicleId == v.Id)];
        return Task.FromResult(v);
    }

    public Task<int> CountActiveVehiclesAsync(CancellationToken ct = default) =>
        Task.FromResult(Vehicles.Count(v => v.Status == VehicleStatus.Active && v.Category.IsDrivable()));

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
    public Task<List<ScoringWeight>> ListScoringWeightsAsync(CancellationToken ct = default) =>
        Task.FromResult(ScoringWeights.OrderBy(w => w.DisplayOrder).ToList());

    public Task<List<ApronMap>> ListMapsForUpdateAsync(CancellationToken ct = default) => Task.FromResult(Maps.ToList());

    public Task<List<Scenario>> ListActiveScenariosForUpdateAsync(CancellationToken ct = default) =>
        Task.FromResult(Scenarios.Where(s => s.Status == CatalogStatus.Active).Select(Link).ToList());

    public Task<List<string>> VehicleCodesAsync(CancellationToken ct = default) => Task.FromResult(Vehicles.Where(v => v.Category.IsDrivable()).Select(v => v.Code).ToList());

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

    public Task<List<Exercise>> ListForClientAsync(CancellationToken ct = default) => Task.FromResult(Exercises.Select(LinkExercise).ToList());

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

    public Task RemoveAsync(Exercise exercise, CancellationToken ct = default)
    {
        var versionIds = exercise.Versions.Select(v => v.Id).ToHashSet();
        var enrollmentIds = Enrollments.Where(e => versionIds.Contains(e.VersionId)).Select(e => e.Id).ToHashSet();
        Sessions.RemoveAll(s => enrollmentIds.Contains(s.EnrollmentId));
        Enrollments.RemoveAll(e => enrollmentIds.Contains(e.Id));
        Stages.RemoveAll(s => versionIds.Contains(s.VersionId));
        Versions.RemoveAll(v => versionIds.Contains(v.Id));
        Exercises.Remove(exercise);
        return Task.CompletedTask;
    }

    public Task<bool> InUseAsync(IReadOnlyCollection<Guid> versionIds, CancellationToken ct = default) =>
        Task.FromResult(ClassExercises.Any(c => versionIds.Contains(c.VersionId))
            || Enrollments.Any(e => versionIds.Contains(e.VersionId) && e.EnrollmentType is not (EnrollmentType.TestRun or EnrollmentType.Demo)));

    public Task<(IReadOnlyList<ExerciseVersion> Items, int Total)> ListPendingAsync(int page, int pageSize, Guid? excludeOwnerId = null, bool newestFirst = false, string? search = null, Guid? vehicleId = null, CancellationToken ct = default)
    {
        var list = Versions.Where(v => v.Status == VersionStatus.Pending && (excludeOwnerId == null || Exercises.First(e => e.Id == v.ExerciseId).OwnerId != excludeOwnerId)).OrderBy(v => v.SubmittedAt).ToList();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            list = [.. list.Where(v => Exercises.First(e => e.Id == v.ExerciseId) is var e
                && (e.Name.Contains(s, StringComparison.OrdinalIgnoreCase) || e.Code.Contains(s, StringComparison.OrdinalIgnoreCase)))];
        }
        if (vehicleId is not null)
            list = [.. list.Where(v => v.Stages.Any(st => Scenarios.First(sc => sc.Id == st.ScenarioId).VehicleId == vehicleId))];
        if (newestFirst) list.Reverse();
        foreach (var v in list) LinkExercise(Exercises.First(e => e.Id == v.ExerciseId));
        IReadOnlyList<ExerciseVersion> items = [.. list.Skip((page - 1) * pageSize).Take(pageSize)];
        return Task.FromResult((items, list.Count));
    }

    public Task<List<ClassExercise>> ListOpenClassExercisesAsync(Guid versionId, CancellationToken ct = default) =>
        Task.FromResult(ClassExercises.Where(c => c.VersionId == versionId && c.Status == ClassExerciseStatus.Open).ToList());

    // ───────────────────────────── IClassRepository

    private TrainingClass LinkClass(TrainingClass c)
    {
        c.Instructor = Users.First(u => u.Id == c.InstructorId);
        if (c.CourseId == Guid.Empty) c.CourseId = AGVS.DAL.Postgres.ReferenceData.DefaultCourseId; // như giá trị mặc định của cột
        c.Course = Courses.First(x => x.Id == c.CourseId);
        return c;
    }

    private ClassExercise LinkAssignment(ClassExercise a)
    {
        a.Class = LinkClass(Classes.First(c => c.Id == a.ClassId));
        a.Version = Versions.First(v => v.Id == a.VersionId);
        a.Version.Exercise = Exercises.First(e => e.Id == a.Version.ExerciseId);
        a.AssignedBy = Users.First(u => u.Id == a.AssignedById);
        return a;
    }

    public Task<TrainingClass?> GetByCodeAsync(string code, CancellationToken ct = default) =>
        Task.FromResult(Classes.Where(c => string.Equals(c.Code, code.Trim(), StringComparison.OrdinalIgnoreCase)).Select(LinkClass).FirstOrDefault());

    public Task<TrainingClass?> GetClassAsync(Guid classId, CancellationToken ct = default) =>
        Task.FromResult(Classes.Where(c => c.Id == classId).Select(LinkClass).FirstOrDefault());

    public Task<(IReadOnlyList<TrainingClass> Items, int Total)> ListClassesAsync(Guid? instructorId, ClassStatus? status, string? q, int page, int pageSize, CancellationToken ct = default, Guid? courseId = null)
    {
        var rows = Classes.Select(LinkClass).Where(c => (instructorId == null || c.InstructorId == instructorId) && (status == null || c.Status == status)
                && (courseId == null || c.CourseId == courseId)
                && (string.IsNullOrWhiteSpace(q) || c.Name.Contains(q.Trim(), StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id).Select(LinkClass).ToList();
        IReadOnlyList<TrainingClass> items = [.. rows.Skip((page - 1) * pageSize).Take(pageSize)];
        return Task.FromResult((items, rows.Count));
    }

    public Task<Dictionary<Guid, ClassCounts>> ClassCountsAsync(IReadOnlyCollection<Guid> classIds, CancellationToken ct = default) =>
        Task.FromResult(classIds.ToDictionary(id => id, id => new ClassCounts(
            Members.Count(m => m.ClassId == id), ClassExercises.Count(a => a.ClassId == id && a.Status == ClassExerciseStatus.Open))));

    public Task<bool> ClassCodeExistsAsync(string code, CancellationToken ct = default) =>
        Task.FromResult(Classes.Any(c => string.Equals(c.Code, code, StringComparison.OrdinalIgnoreCase)));

    public Task<bool> ClassNameInUseAsync(Guid instructorId, string name, Guid? exceptClassId, CancellationToken ct = default) =>
        Task.FromResult(Classes.Any(c => c.InstructorId == instructorId && c.Id != exceptClassId && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)));

    public void Add(TrainingClass trainingClass) => Classes.Add(trainingClass);

    public Task<Course?> GetCourseAsync(Guid courseId, CancellationToken ct = default) => Task.FromResult(Courses.FirstOrDefault(c => c.Id == courseId));

    public Task<List<Course>> ListCoursesAsync(CourseStatus? status, string? q, CancellationToken ct = default) =>
        Task.FromResult(Courses.Where(c => (status == null || c.Status == status) && (string.IsNullOrWhiteSpace(q)
                || c.Name.Contains(q.Trim(), StringComparison.OrdinalIgnoreCase) || c.Code.Contains(q.Trim(), StringComparison.OrdinalIgnoreCase)))
            .OrderBy(c => c.Status).ThenByDescending(c => c.CreatedAt).ToList());

    public Task<bool> CourseCodeInUseAsync(string code, Guid? exceptCourseId, CancellationToken ct = default) =>
        Task.FromResult(Courses.Any(c => c.Id != exceptCourseId && c.Code == code));

    public Task<bool> CourseNameInUseAsync(string name, Guid? exceptCourseId, CancellationToken ct = default) =>
        Task.FromResult(Courses.Any(c => c.Id != exceptCourseId && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)));

    public Task<Dictionary<Guid, CourseCounts>> CourseCountsAsync(IReadOnlyCollection<Guid> courseIds, CancellationToken ct = default)
    {
        foreach (var c in Classes) LinkClass(c);
        return Task.FromResult(courseIds.ToDictionary(id => id, id =>
        {
            var list = Classes.Where(c => c.CourseId == id).ToList();
            var trainees = Members.Where(m => list.Any(c => c.Id == m.ClassId)).Select(m => m.UserId).Distinct().Count();
            return new CourseCounts(list.Count, list.Count(c => c.Status == ClassStatus.Active), trainees);
        }));
    }

    public Task<List<TrainingClass>> ListCourseClassesAsync(Guid courseId, Guid? instructorId, CancellationToken ct = default) =>
        Task.FromResult(Classes.Select(LinkClass).Where(c => c.CourseId == courseId && (instructorId == null || c.InstructorId == instructorId))
            .OrderBy(c => c.Status).ThenBy(c => c.Name).ToList());

    public void Add(Course course) => Courses.Add(course);

    public Task<List<ClassMember>> ListMembersAsync(Guid classId, CancellationToken ct = default)
    {
        var rows = Members.Where(m => m.ClassId == classId).OrderBy(m => m.JoinedAt).ToList();
        foreach (var m in rows)
        {
            m.User = Users.First(u => u.Id == m.UserId);
            m.AddedBy = Users.First(u => u.Id == m.AddedById);
        }
        return Task.FromResult(rows);
    }

    public Task<ClassMember?> GetMemberAsync(Guid classId, Guid userId, CancellationToken ct = default) =>
        Task.FromResult(Members.FirstOrDefault(m => m.ClassId == classId && m.UserId == userId));

    public void Add(ClassMember member) => Members.Add(member);

    public void Remove(ClassMember member) => Members.Remove(member);

    public Task<List<User>> FindUsersByUsernamesAsync(IReadOnlyCollection<string> usernames, CancellationToken ct = default) =>
        Task.FromResult(Users.Where(u => usernames.Contains(u.Username, StringComparer.OrdinalIgnoreCase)).ToList());

    public Task<List<ClassMember>> ListMembershipsAsync(Guid userId, CancellationToken ct = default)
    {
        var rows = Members.Where(m => m.UserId == userId).OrderBy(m => m.JoinedAt).ToList();
        foreach (var m in rows) m.Class = LinkClass(Classes.First(c => c.Id == m.ClassId));
        return Task.FromResult(rows);
    }

    public Task<List<ClassExercise>> ListAssignmentsAsync(Guid classId, CancellationToken ct = default) =>
        Task.FromResult(ClassExercises.Where(a => a.ClassId == classId).OrderByDescending(a => a.CreatedAt).Select(LinkAssignment).ToList());

    public Task<ClassExercise?> GetAssignmentAsync(Guid assignmentId, CancellationToken ct = default) =>
        Task.FromResult(ClassExercises.Where(a => a.Id == assignmentId).Select(LinkAssignment).FirstOrDefault());

    public Task<ClassExercise?> FindAssignmentAsync(Guid classId, Guid versionId, CancellationToken ct = default) =>
        Task.FromResult(ClassExercises.Where(a => a.ClassId == classId && a.VersionId == versionId).Select(LinkAssignment).FirstOrDefault());

    public Task<List<ClassExercise>> ListOpenAssignmentsAsync(Guid classId, CancellationToken ct = default) =>
        Task.FromResult(ClassExercises.Where(a => a.ClassId == classId && a.Status == ClassExerciseStatus.Open).Select(LinkAssignment).ToList());

    public Task<List<ClassExercise>> ListOpenAssignmentsForUserAsync(Guid userId, CancellationToken ct = default)
    {
        var classIds = Members.Where(m => m.UserId == userId).Select(m => m.ClassId).ToHashSet();
        return Task.FromResult(ClassExercises.Where(a => classIds.Contains(a.ClassId) && a.Status == ClassExerciseStatus.Open)
            .OrderBy(a => a.CreatedAt).Select(LinkAssignment).ToList());
    }

    public void Add(ClassExercise assignment) => ClassExercises.Add(assignment);

    public Task<List<ExerciseEnrollment>> GetAssignedEnrollmentsAsync(Guid versionId, IReadOnlyCollection<Guid> userIds, CancellationToken ct = default) =>
        Task.FromResult(Enrollments.Where(e => e.VersionId == versionId && e.EnrollmentType == EnrollmentType.Assigned && userIds.Contains(e.UserId)).ToList());

    public Task<List<ExerciseEnrollment>> GetAssignedEnrollmentsForUserAsync(Guid userId, IReadOnlyCollection<Guid> versionIds, CancellationToken ct = default) =>
        Task.FromResult(Enrollments.Where(e => e.UserId == userId && e.EnrollmentType == EnrollmentType.Assigned && versionIds.Contains(e.VersionId)).ToList());

    public void Add(ExerciseEnrollment enrollment) => Enrollments.Add(enrollment);

    public Task<List<ClassExercise>> ListTraineeAssignmentsAsync(Guid traineeId, Guid versionId, CancellationToken ct = default) =>
        Task.FromResult(ClassExercises.Where(a => a.VersionId == versionId && a.Status != ClassExerciseStatus.Cancelled
                && Members.Any(m => m.ClassId == a.ClassId && m.UserId == traineeId))
            .Select(a => { a.Class ??= Classes.First(c => c.Id == a.ClassId); a.AssignedBy ??= Users.First(u => u.Id == a.AssignedById); return a; })
            .OrderBy(a => a.CreatedAt).ToList());

    public Task<int> CountPassedAsync(ClassExercise assignment, IReadOnlyCollection<Guid> userIds, CancellationToken ct = default) =>
        Task.FromResult(Sessions.Select(LinkSession).Where(s => s.Enrollment.VersionId == assignment.VersionId && s.Enrollment.EnrollmentType == EnrollmentType.Assigned
            && userIds.Contains(s.Enrollment.UserId) && s.Outcome == SessionOutcome.Passed
            && (s.ClassExerciseId == assignment.Id || (s.ClassExerciseId == null && s.StartedAt >= assignment.CreatedAt))
            && !Members.Any(m => m.ClassId == assignment.ClassId && m.UserId == s.Enrollment.UserId && (s.EndedAt ?? s.StartedAt) < m.JoinedAt))
            .Select(s => s.Enrollment.UserId).Distinct().Count());

    // ───────────────────────────── ISessionRepository

    private TrainingSession LinkSession(TrainingSession s)
    {
        s.Enrollment = Enrollments.First(e => e.Id == s.EnrollmentId);
        return s;
    }

    public Task<TrainingSession?> GetSessionAsync(Guid sessionId, CancellationToken ct = default) =>
        Task.FromResult(Sessions.Where(s => s.Id == sessionId).Select(LinkSession).FirstOrDefault());

    public Task<ExerciseEnrollment?> GetEnrollmentAsync(Guid userId, Guid versionId, EnrollmentType type, CancellationToken ct = default) =>
        Task.FromResult(Enrollments.FirstOrDefault(e => e.UserId == userId && e.VersionId == versionId && e.EnrollmentType == type));

    public Task<List<ExerciseEnrollment>> ListEnrollmentsAsync(Guid userId, CancellationToken ct = default) =>
        Task.FromResult(Enrollments.Where(e => e.UserId == userId).ToList());

    public void Add(TrainingSession session) => Sessions.Add(session);

    public void Add(SessionStage stage)
    {
        var session = Sessions.First(x => x.Id == stage.SessionId);
        if (!session.Stages.Contains(stage)) session.Stages.Add(stage);
    }

    public void RemoveStages(TrainingSession session) => session.Stages.Clear();

    public Task<Dictionary<Guid, Dictionary<int, Guid>>> StepIdsByScenarioAsync(IReadOnlyCollection<Guid> scenarioIds, CancellationToken ct = default) =>
        Task.FromResult(Scenarios.Where(sc => scenarioIds.Contains(sc.Id)).ToDictionary(sc => sc.Id,
            sc => sc.Objectives.SelectMany(o => o.Steps).ToDictionary(st => (int)st.StepOrder, st => st.Id)));

    public Task<bool> TelemetryExistsAsync(Guid sessionId, int sequence, CancellationToken ct = default) =>
        Task.FromResult(Telemetry.Any(t => t.SessionId == sessionId && t.Sequence == sequence));

    public void Add(SessionTelemetry batch) => Telemetry.Add(batch);

    public Task<List<TrainingSession>> ListStaleSessionsAsync(DateTimeOffset cutoff, int limit, CancellationToken ct = default) =>
        Task.FromResult(Sessions.Where(x => x.Outcome == SessionOutcome.InProgress && (x.LastHeartbeatAt ?? x.StartedAt) < cutoff)
            .Take(limit).Select(LinkSession).ToList());

    // ───────────────────────────── IResultRepository

    private ExerciseVersion LinkVersion(ExerciseVersion v)
    {
        v.Exercise = Exercises.First(e => e.Id == v.ExerciseId);
        foreach (var st in v.Stages) st.Scenario = Scenarios.First(sc => sc.Id == st.ScenarioId);
        return v;
    }

    private TrainingSession LinkSessionFull(TrainingSession s)
    {
        s.Enrollment = Enrollments.First(e => e.Id == s.EnrollmentId);
        s.Enrollment.User = Users.First(u => u.Id == s.Enrollment.UserId);
        s.Enrollment.Version = LinkVersion(Versions.First(v => v.Id == s.Enrollment.VersionId));
        s.WeatherPreset = s.WeatherPresetId is { } presetId ? Presets.FirstOrDefault(x => x.Id == presetId) : null;
        s.CommentedBy = s.CommentedById is { } by ? Users.FirstOrDefault(u => u.Id == by) : null;
        var rules = s.Enrollment.Version.Stages.SelectMany(st => st.Rules).ToDictionary(r => r.Id);
        foreach (var v in s.Stages.SelectMany(st => st.Violations)) v.Rule = v.RuleId is { } id && rules.TryGetValue(id, out var r) ? r : null;
        var steps = Scenarios.SelectMany(sc => sc.Objectives).SelectMany(o => o.Steps).ToDictionary(st => st.Id);
        foreach (var p in s.Stages.SelectMany(st => st.Steps)) p.Step = steps[p.StepId];
        foreach (var st in s.Stages) st.Session = s;
        s.ClassExercise = s.ClassExerciseId is { } aid ? ClassExercises.Where(a => a.Id == aid).Select(LinkAssignment).FirstOrDefault() : null;
        return s;
    }

    public Task<List<ClassExercise>> ListAssignmentsAsync(Guid? instructorId, Guid? classId, Guid? exerciseId, CancellationToken ct = default) =>
        Task.FromResult(ClassExercises.Where(a => a.Status != ClassExerciseStatus.Cancelled).Select(LinkAssignment)
            .Where(a => (instructorId == null || a.Class.InstructorId == instructorId) && (classId == null || a.ClassId == classId)
                && (exerciseId == null || a.Version.ExerciseId == exerciseId))
            .ToList());

    public Task<List<ClassMember>> ListMembersAsync(IReadOnlyCollection<Guid> classIds, CancellationToken ct = default)
    {
        var users = Users.ToDictionary(u => u.Id);
        var rows = Members.Where(m => classIds.Contains(m.ClassId)).ToList();
        foreach (var m in rows) m.User = users[m.UserId];
        return Task.FromResult(rows);
    }

    public Task<List<ExerciseEnrollment>> ListSelfEnrollmentsAsync(
        IReadOnlyCollection<Guid>? userIds, Guid? exerciseId, CancellationToken ct = default) =>
        Task.FromResult(Enrollments.Where(e => e.EnrollmentType is EnrollmentType.Learn or EnrollmentType.Practice && e.AttemptCount > 0)
            .Select(e =>
            {
                // như Include của EF: gắn người dùng, phiên bản (kèm bài) theo khoá
                e.User ??= Users.Single(u => u.Id == e.UserId);
                e.Version ??= Versions.Single(v => v.Id == e.VersionId);
                return e;
            })
            .Where(e => e.User.Role == UserRole.Trainee
                && (userIds is null || userIds.Contains(e.UserId)) && (exerciseId is null || e.Version.ExerciseId == exerciseId)).ToList());

    public Task<Dictionary<Guid, Guid>> LatestSessionIdsAsync(IReadOnlyCollection<Guid> enrollmentIds, CancellationToken ct = default) =>
        Task.FromResult(Sessions.Where(s => enrollmentIds.Contains(s.EnrollmentId) && s.Outcome != SessionOutcome.InProgress)
            .GroupBy(s => s.EnrollmentId).ToDictionary(g => g.Key, g => g.OrderByDescending(s => s.StartedAt).First().Id));

    public Task<List<SessionAttempt>> ListAttemptsAsync(IReadOnlyCollection<Guid> enrollmentIds, CancellationToken ct = default) =>
        Task.FromResult(Sessions.Where(s => enrollmentIds.Contains(s.EnrollmentId) && s.Outcome != SessionOutcome.InProgress)
            .OrderBy(s => s.StartedAt)
            .Select(s => new SessionAttempt(s.EnrollmentId, s.Id, s.StartedAt, s.EndedAt, s.Score, s.Outcome, s.Late, !string.IsNullOrEmpty(s.InstructorComment),
                s.InstructorComment, Users.FirstOrDefault(u => u.Id == s.CommentedById)?.FullName, s.CommentedAt, s.ClassExerciseId,
                s.Stages.Count > 0 && s.Stages.All(st => st.DurationSec != null) ? s.Stages.Sum(st => st.DurationSec) : null,
                Versions.Where(v => v.Id == Enrollments.Single(e => e.Id == s.EnrollmentId).VersionId)
                    .SelectMany(v => v.Stages).Sum(st => (int)(st.Scenario ?? Scenarios.Single(x => x.Id == st.ScenarioId)).EstimatedMinutes)))
            .ToList());

    public Task<List<ExerciseEnrollment>> ListAssignedEnrollmentsAsync(
        IReadOnlyCollection<Guid> versionIds, IReadOnlyCollection<Guid> userIds, CancellationToken ct = default)
    {
        var users = userIds.ToHashSet();
        return Task.FromResult(Enrollments.Where(e => e.EnrollmentType == EnrollmentType.Assigned && versionIds.Contains(e.VersionId)
            && users.Contains(e.UserId)).ToList());
    }

    public Task<List<MistakeCount>> CountMistakesAsync(
        IReadOnlyCollection<Guid> enrollmentIds, DateTimeOffset? from, DateTimeOffset? to, Guid? classExerciseId = null, CancellationToken ct = default) =>
        Task.FromResult(Sessions.Where(s => enrollmentIds.Contains(s.EnrollmentId)
            && (classExerciseId == null || s.ClassExerciseId == classExerciseId || s.ClassExerciseId == null) && (from == null || s.StartedAt >= from) && (to == null || s.StartedAt <= to))
            .SelectMany(s => s.Stages.SelectMany(st => st.Violations).Select(v => (s.EnrollmentId, v.MistakeType)))
            .GroupBy(x => x).Select(g => new MistakeCount(g.Key.EnrollmentId, g.Key.MistakeType, g.Count())).ToList());

    public Task<TrainingSession?> GetSessionDetailAsync(Guid sessionId, CancellationToken ct = default) =>
        Task.FromResult(Sessions.Where(s => s.Id == sessionId).Select(LinkSessionFull).FirstOrDefault());

    public Task<TrainingSession?> GetSessionForUpdateAsync(Guid sessionId, CancellationToken ct = default) =>
        Task.FromResult(Sessions.Where(s => s.Id == sessionId).Select(LinkSessionFull).FirstOrDefault());

    public Task<List<SessionTelemetry>> ListTelemetryAsync(Guid sessionId, CancellationToken ct = default) =>
        Task.FromResult(Telemetry.Where(t => t.SessionId == sessionId).OrderBy(t => t.Sequence).ToList());

    public Task<bool> IsInInstructorClassAsync(Guid instructorId, Guid userId, CancellationToken ct = default) =>
        Task.FromResult(Members.Any(m => m.UserId == userId && Classes.Any(c => c.Id == m.ClassId && c.InstructorId == instructorId)));

    public Task<bool> IsAssignedByAsync(Guid actorId, Guid traineeId, Guid versionId, CancellationToken ct = default) =>
        Task.FromResult(ClassExercises.Any(a => a.AssignedById == actorId && a.VersionId == versionId && a.Status != ClassExerciseStatus.Cancelled
            && Members.Any(m => m.ClassId == a.ClassId && m.UserId == traineeId)));

    public Task<List<Guid>> ListTraineeIdsAsync(Guid? instructorId, Guid? classId, CancellationToken ct = default)
    {
        var classIds = Classes.Where(c => (instructorId == null || c.InstructorId == instructorId) && (classId == null || c.Id == classId))
            .Select(c => c.Id).ToHashSet();
        var trainees = Users.Where(u => u.Role == UserRole.Trainee).Select(u => u.Id).ToHashSet();
        return Task.FromResult(Members.Where(m => classIds.Contains(m.ClassId) && trainees.Contains(m.UserId)).Select(m => m.UserId).Distinct().ToList());
    }

    private IEnumerable<TrainingSession> SessionsOf(IReadOnlyCollection<Guid>? userIds) =>
        Sessions.Where(s => userIds == null || userIds.Contains(Enrollments.First(e => e.Id == s.EnrollmentId).UserId));

    private bool IsTraineeSession(TrainingSession s) =>
        Users.First(u => u.Id == Enrollments.First(e => e.Id == s.EnrollmentId).UserId).Role == UserRole.Trainee;

    public Task<List<TrainingSession>> ListSessionsAsync(
        IReadOnlyCollection<Guid>? userIds, SessionOutcome? outcome, bool endedOnly, bool traineesOnly, int limit, EnrollmentType? mode = null, CancellationToken ct = default) =>
        Task.FromResult(SessionsOf(userIds).Where(s => (outcome == null || s.Outcome == outcome) && (!endedOnly || s.Outcome != SessionOutcome.InProgress)
                && (!traineesOnly || IsTraineeSession(s)) && (mode == null || s.Mode == mode))
            .OrderByDescending(s => s.StartedAt).ThenBy(s => s.Id).Take(limit).Select(LinkSessionFull).ToList());

    public Task<int> CountTraineeSessionsAsync(IReadOnlyCollection<Guid>? userIds, SessionOutcome outcome, EnrollmentType? mode = null, CancellationToken ct = default) =>
        Task.FromResult(SessionsOf(userIds).Count(s => s.Outcome == outcome && IsTraineeSession(s) && (mode == null || s.Mode == mode)));

    public Task<Guid?> GetClassInstructorIdAsync(Guid classId, CancellationToken ct = default) =>
        Task.FromResult(Classes.Where(c => c.Id == classId).Select(c => (Guid?)c.InstructorId).FirstOrDefault());

    public Task<string?> GetClassNameAsync(Guid classId, CancellationToken ct = default) =>
        Task.FromResult(Classes.Where(c => c.Id == classId).Select(c => c.Name).FirstOrDefault());

    public Task<List<ExerciseEnrollment>> ListEnrollmentsWithVersionAsync(Guid userId, CancellationToken ct = default)
    {
        var rows = Enrollments.Where(e => e.UserId == userId).ToList();
        foreach (var e in rows) e.Version = LinkVersion(Versions.First(v => v.Id == e.VersionId));
        return Task.FromResult(rows);
    }

    public Task<int> CountActiveUsersAsync(CancellationToken ct = default) => Task.FromResult(Users.Count(u => u.Status == UserStatus.Active));

    public Task<int> CountLatestVersionsAsync(VersionStatus status, Guid? ownerId, CancellationToken ct = default, Guid? excludeOwnerId = null) =>
        Task.FromResult(Exercises.Count(e => (ownerId == null || e.OwnerId == ownerId) && (excludeOwnerId == null || e.OwnerId != excludeOwnerId)
            && Versions.Where(v => v.ExerciseId == e.Id).OrderByDescending(v => v.VersionNumber).Select(v => (VersionStatus?)v.Status).FirstOrDefault() == status));

    public Task<int> CountActiveClassesAsync(Guid? instructorId, CancellationToken ct = default) =>
        Task.FromResult(Classes.Count(c => c.Status == ClassStatus.Active && (instructorId == null || c.InstructorId == instructorId)));

    public Task<int> CountOpenAssignmentsAsync(Guid? instructorId, CancellationToken ct = default) =>
        Task.FromResult(ClassExercises.Count(a => a.Status == ClassExerciseStatus.Open
            && (instructorId == null || Classes.First(c => c.Id == a.ClassId).InstructorId == instructorId)));

    // ───────────────────────────── IReleaseRepository

    public Task<Release?> GetLatestAsync(ReleaseApp app, CancellationToken ct = default) =>
        Task.FromResult(Releases.Where(r => r.App == app && r.Status == ReleaseStatus.Published).OrderByDescending(r => r.ReleasedAt).FirstOrDefault());

    Task<bool> IReleaseRepository.AnyAsync(CancellationToken ct) => Task.FromResult(Releases.Count > 0);

    Task<bool> IReleaseRepository.AddDownloadAsync(ReleaseApp app, string version, string fileName, CancellationToken ct)
    {
        var r = Releases.FirstOrDefault(x => x.App == app && x.Version == version && x.FileName == fileName);
        if (r is not null) r.DownloadCount++;
        return Task.FromResult(r is not null);
    }

    Task<long> IReleaseRepository.CountDownloadsAsync(ReleaseApp app, CancellationToken ct) =>
        Task.FromResult(Releases.Where(r => r.App == app).Sum(r => r.DownloadCount));

    public void Add(Release release) => Releases.Add(release);

    Task<(IReadOnlyList<Release> Items, int Total)> IReleaseRepository.ListAsync(ReleaseApp? app, bool trash, int page, int pageSize, CancellationToken ct)
    {
        var q = Releases.Where(r => r.PurgedAt == null && (r.DeletedAt != null) == trash && (app is null || r.App == app)).OrderByDescending(r => r.ReleasedAt).ToList();
        return Task.FromResult<(IReadOnlyList<Release>, int)>(([.. q.Skip((page - 1) * pageSize).Take(pageSize)], q.Count));
    }

    Task<Release?> IReleaseRepository.GetAsync(Guid id, CancellationToken ct) => Task.FromResult(Releases.FirstOrDefault(r => r.Id == id));

    public Task<List<Release>> ListPublishedAsync(ReleaseApp app, CancellationToken ct = default) =>
        Task.FromResult(Releases.Where(r => r.App == app && r.Status == ReleaseStatus.Published).ToList());

    public Task<Release?> GetPreviousAsync(ReleaseApp app, DateTimeOffset before, CancellationToken ct = default) =>
        Task.FromResult(Releases.Where(r => r.App == app && r.Status == ReleaseStatus.Superseded && r.ReleasedAt < before && r.DeletedAt == null && r.PurgedAt == null)
            .OrderByDescending(r => r.ReleasedAt).FirstOrDefault());

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        if (FailNextSaveWithConflict)
        {
            FailNextSaveWithConflict = false;
            throw new ConcurrencyConflictException(new InvalidOperationException("giả lập"));
        }
        if (FailSavesWithUniqueViolation > 0)
        {
            FailSavesWithUniqueViolation--;
            throw new UniqueViolationException(new InvalidOperationException("giả lập"));
        }
        SaveCount++;
        return Task.FromResult(0);
    }
}
