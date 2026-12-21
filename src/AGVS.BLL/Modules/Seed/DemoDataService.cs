using AGVS.BLL.Common;
using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Classes;
using AGVS.BLL.Modules.Classes.Dtos;
using AGVS.BLL.Modules.Courses;
using AGVS.BLL.Modules.Exercises;
using AGVS.BLL.Modules.Exercises.Dtos;
using AGVS.BLL.Modules.Results;
using AGVS.BLL.Modules.Results.Dtos;
using AGVS.BLL.Modules.Sessions;
using AGVS.BLL.Modules.Sessions.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AGVS.BLL.Modules.Seed;

/// <summary>
/// Dữ liệu demo giống hệ thống đang dùng thật (Duy 21/12): 5 khoá học (2 đã kết thúc, 2 đang học, 1 sắp mở), 20 lớp, ~150 học viên,
/// 5 giảng viên, 2 quản lý đào tạo, bài giao có hạn nộp, bài tự soạn ở đủ trạng thái, phiên tập trong 12 tuần (điểm, lỗi, đường chạy,
/// nhận xét) và nhật ký.
/// <para>
/// Mọi thao tác đi qua chính các service nghiệp vụ (lớp, giao bài, soạn / duyệt bài, nộp phiên, nhận xét) với đồng hồ lùi về quá khứ
/// (<see cref="DemoClock"/>), nên điểm do <see cref="SessionScorer"/> chấm, enrollment, trễ hạn, audit đều nhất quán như dữ liệu thật.
/// Ngẫu nhiên có hạt giống cố định: chạy lại trên CSDL trống ra cùng một bộ dữ liệu. Chỉ chạy khi Seed:Enabled, Seed:DemoData và CSDL
/// chưa có học viên nào ngoài tài khoản nhóm.
/// </para>
/// </summary>
public sealed class DemoDataService(
    IServiceScopeFactory scopes,
    IOptions<SeedOptions> options,
    TimeProvider realClock,
    ILogger<DemoDataService> logger)
{
    /// <summary>Số ngày dữ liệu demo trải ra tính tới hôm nay.</summary>
    public const int SpanDays = 84;
    private const int Seed = 2711;
    private const string ClientVersion = "1.0.0";
    private const string EmailDomain = "hv.agvs.vn";
    /// <summary>Giờ Việt Nam = UTC+7: phiên tập trong giờ hành chính.</summary>
    private static readonly TimeSpan Vn = TimeSpan.FromHours(7);

    private readonly Random rng = new(Seed);
    private DateTimeOffset now;
    private DateTimeOffset day0;
    private readonly List<(Guid SessionId, Guid InstructorId, DateTimeOffset EndedAt, bool Passed, int Score)> commentable = [];
    private readonly Dictionary<Guid, DateTimeOffset> lastLogin = [];
    private readonly HashSet<(Guid, DateOnly)> loginDays = [];
    private int sessionCount;

    private sealed record Trainee(Guid Id, string Username, double Skill);

    // Tên lớp dạng "G<số> - <tên>" (Duy 20/12: tên lớp đồng nhất); Course = mã khoá của lớp.
    // Archive: lớp của khoá đã kết thúc, lưu trữ ở ngày ArchiveDay; Planned: lớp sắp mở (có học viên, chưa giao bài); Team: có 2 học viên của nhóm
    private sealed record ClassPlan(string Name, string Course, string Description, string InstructorUsername, string Vehicle, int Size, int DayCreated,
        bool Archive = false, int ArchiveDay = 0, bool Planned = false, bool Team = false);

    private sealed record Assigned(Guid AssignmentId, Guid VersionId, DateTimeOffset At, DateTimeOffset? Due);

    public async Task SeedAsync(CancellationToken ct = default)
    {
        var opt = options.Value;
        if (!opt.Enabled || !opt.DemoData) return;
        now = realClock.GetUtcNow();
        day0 = new DateTimeOffset(now.UtcDateTime.Date, TimeSpan.Zero).AddDays(-SpanDays);

        await using (var check = scopes.CreateAsyncScope())
        {
            var users = check.ServiceProvider.GetRequiredService<IUserRepository>();
            var (_, trainees) = await users.ListAsync(new UserQuery(1, 1, null, null, UserRole.Trainee, null), ct);
            if (trainees > DemoTeam.Accounts.Count(a => a.Role == UserRole.Trainee)) return;
            if (await users.GetByUsernameAsync(DemoTeam.Admin, ct) is null) return; // chưa có tài khoản nhóm (seed tắt hoặc CSDL cũ)
        }

        logger.LogInformation("Seed demo: bắt đầu tạo dữ liệu {Days} ngày…", SpanDays);
        var staff = await CreateStaffAsync(opt.DemoPassword, ct);
        var pool = await CreateTraineesAsync(opt.DemoPassword, ct);
        var catalog = await LoadCatalogAsync(ct);
        var custom = await CreateCustomExercisesAsync(staff, catalog, ct);
        var classes = await CreateClassesAsync(staff, pool, catalog, custom, ct);
        await PlaySessionsAsync(classes, catalog, ct);
        await CommentAsync(ct);
        await FinishUsersAsync(staff, pool, opt.DemoPassword, ct);
        logger.LogInformation("Seed demo: xong — {Trainees} học viên, {Classes} lớp, {Sessions} phiên tập", pool.Count, classes.Count, sessionCount);
    }

    /// <summary>
    /// Duy 09/12: nạp lại lượt làm demo sau khi xoá lượt chấm theo luật cũ (migration XoaLuotLamTruoc0812). Giữ nguyên tài khoản, lớp,
    /// bài, bài giao; dựng lại kế hoạch lớp từ CSDL rồi cho học viên demo (email @hv.agvs.vn, không gồm tài khoản nhóm) làm bài giao và
    /// tự luyện trong <see cref="SpanDays"/> ngày qua chính <see cref="SessionService"/> — điểm chấm theo luật hiện tại. Chỉ chạy khi
    /// Seed:Enabled, Seed:DemoData và chưa học viên demo nào có lượt làm (chạy lại không thêm trùng).
    /// </summary>
    public async Task RefillSessionsAsync(CancellationToken ct = default)
    {
        var opt = options.Value;
        if (!opt.Enabled || !opt.DemoData) return;
        now = realClock.GetUtcNow();
        day0 = new DateTimeOffset(now.UtcDateTime.Date, TimeSpan.Zero).AddDays(-SpanDays);

        var plans = new List<(ClassPlan Plan, Guid ClassId, Guid InstructorId, List<Trainee> Members, List<Assigned> Assignments)>();
        await using (var scope = scopes.CreateAsyncScope())
        {
            var sp = scope.ServiceProvider;
            var classRepo = sp.GetRequiredService<IClassRepository>();
            var sessionRepo = sp.GetRequiredService<ISessionRepository>();
            var exercises = sp.GetRequiredService<IExerciseRepository>();
            var trainees = new Dictionary<Guid, Trainee>();
            var (items, _) = await classRepo.ListClassesAsync(null, null, null, 1, 1000, ct);
            foreach (var c in items.OrderBy(c => c.CreatedAt))
            {
                var members = new List<Trainee>();
                foreach (var m in await classRepo.ListMembersAsync(c.Id, ct))
                {
                    if (m.User.Role != UserRole.Trainee || m.User.Email?.EndsWith("@" + EmailDomain, StringComparison.OrdinalIgnoreCase) != true) continue;
                    if (!trainees.TryGetValue(m.UserId, out var t))
                    {
                        // đã có lượt làm (sau khi xoá) → không nạp lại để không chồng dữ liệu
                        if ((await sessionRepo.ListEnrollmentsAsync(m.UserId, ct)).Any(e => e.AttemptCount > 0)) return;
                        t = trainees[m.UserId] = new Trainee(m.UserId, m.User.Username, Math.Clamp(Normal(0.6, 0.16), 0.25, 0.96));
                    }
                    members.Add(t);
                }
                if (members.Count == 0) continue;

                var assignments = (await classRepo.ListAssignmentsAsync(c.Id, ct))
                    .Where(a => a.Status != ClassExerciseStatus.Cancelled && a.MaxAttempts is null)
                    .OrderBy(a => a.CreatedAt).ToList();
                if (assignments.Count == 0) continue;
                var first = await exercises.GetVersionAsync(assignments[0].VersionId, ct);
                var vehicle = first?.Stages.FirstOrDefault()?.Scenario?.VehicleId == AGVS.DAL.Postgres.ReferenceData.F16dId ? "F16D" : "F4D";
                var plan = new ClassPlan(c.Name, "", c.Description ?? "", "", vehicle, members.Count, 0, c.Status == ClassStatus.Archived);
                plans.Add((plan, c.Id, c.InstructorId, members,
                    [.. assignments.Select(a => new Assigned(a.Id, a.VersionId, a.CreatedAt, a.DueAt))]));
            }
        }
        if (plans.Count == 0) return;

        logger.LogInformation("Seed demo: nạp lại lượt làm cho {Classes} lớp…", plans.Count);
        var catalog = await LoadCatalogAsync(ct);
        await PlaySessionsAsync(plans, catalog, ct);
        await CommentAsync(ct);
        logger.LogInformation("Seed demo: đã nạp lại {Sessions} lượt làm", sessionCount);
    }

    // ───────────────────────────── người dùng

    private static readonly string[] Ho = ["Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Huỳnh", "Phan", "Vũ", "Võ", "Đặng", "Bùi", "Đỗ", "Hồ", "Ngô", "Dương", "Lý", "Trương", "Đinh"];
    private static readonly string[] DemNam = ["Văn", "Minh", "Quốc", "Thanh", "Hữu", "Đức", "Hoàng", "Gia", "Anh", "Thành", "Công", "Tuấn", "Ngọc"];
    private static readonly string[] DemNu = ["Thị", "Ngọc", "Thu", "Minh", "Phương", "Thanh", "Bảo", "Khánh"];
    private static readonly string[] TenNam = ["An", "Bình", "Cường", "Dũng", "Duy", "Đạt", "Hải", "Hiếu", "Hùng", "Huy", "Khang", "Khoa", "Kiên", "Lâm", "Long", "Nam", "Nghĩa", "Phát", "Phong", "Phúc", "Quân", "Quang", "Sơn", "Tài", "Thắng", "Thịnh", "Toàn", "Trí", "Trung", "Tuấn", "Việt", "Vinh"];
    private static readonly string[] TenNu = ["Anh", "Giang", "Hà", "Hương", "Linh", "Mai", "Ngân", "Nhi", "Thảo", "Trang", "Vy", "Yến"];

    private async Task<Dictionary<string, Guid>> CreateStaffAsync(string password, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var sp = scope.ServiceProvider;
        var users = sp.GetRequiredService<IUserRepository>();
        var clock = new DemoClock(day0.AddDays(-10).Add(TimeSpan.FromHours(2)));
        var audit = new AuditTrail(sp.GetRequiredService<IAuditLogRepository>(), clock);
        var admin = await users.GetByUsernameAsync(DemoTeam.Admin, ct) ?? throw new InvalidOperationException("Thiếu AGVS.Admin");
        var hash = sp.GetRequiredService<IPasswordHasher>().Hash(password);

        var result = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
        foreach (var a in DemoTeam.Accounts)
            result[a.Username] = (await users.GetByUsernameAsync(a.Username, ct))!.Id;

        (string Name, UserRole Role)[] extra =
        [
            ("Trần Thị Bình", UserRole.Instructor),
            ("Lê Hoàng Phúc", UserRole.Instructor),
            ("Nguyễn Hoàng Long", UserRole.Instructor),
            ("Võ Thị Hạnh", UserRole.Instructor),
            ("Phạm Minh Tuấn", UserRole.TrainingManager),
        ];
        var taken = new List<string>(await users.UsernamesStartingWithAsync(UsernameGenerator.Prefix, ct));
        foreach (var (name, role) in extra)
        {
            var user = NewUser(UsernameGenerator.NextAvailable(UsernameGenerator.Base(name)!, taken), name, role, hash, clock.Now);
            taken.Add(user.Username);
            users.Add(user);
            audit.Record(admin, AuditActions.UserCreated, "USER", user.Id.ToString(), new { user.Username, Role = role.ToString() });
            result[user.Username] = user.Id;
            clock.Now = clock.Now.AddMinutes(7);
        }
        await sp.GetRequiredService<IUnitOfWork>().SaveChangesAsync(ct);
        return result;
    }

    private async Task<List<Trainee>> CreateTraineesAsync(string password, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var sp = scope.ServiceProvider;
        var users = sp.GetRequiredService<IUserRepository>();
        var clock = new DemoClock(day0.AddDays(-6).Add(TimeSpan.FromHours(3)));
        var audit = new AuditTrail(sp.GetRequiredService<IAuditLogRepository>(), clock);
        var admin = (await users.GetByUsernameAsync(DemoTeam.Admin, ct))!;
        var hash = sp.GetRequiredService<IPasswordHasher>().Hash(password);
        var taken = new List<string>(await users.UsernamesStartingWithAsync(UsernameGenerator.Prefix, ct));

        var pool = new List<Trainee>();
        foreach (var a in DemoTeam.Accounts.Where(a => a.Role == UserRole.Trainee))
            pool.Add(new Trainee((await users.GetByUsernameAsync(a.Username, ct))!.Id, a.Username, 0.78));

        var lastBatch = 0;
        var names = new List<string> { "Nguyễn Văn An", "Nguyễn Văn An", "Trần Minh Đức", "Lê Thị Mai" }; // trùng tên có chủ ý → AGVS.NV-An2
        while (names.Count < TraineeCount)
        {
            var female = rng.NextDouble() < 0.18;
            var dem = female ? DemNu[rng.Next(DemNu.Length)] : DemNam[rng.Next(DemNam.Length)];
            var ten = female ? TenNu[rng.Next(TenNu.Length)] : TenNam[rng.Next(TenNam.Length)];
            var full = rng.NextDouble() < 0.12
                ? $"{Ho[rng.Next(Ho.Length)]} {Ho[rng.Next(Ho.Length)]} {dem} {ten}" // tên 4 chữ
                : $"{Ho[rng.Next(Ho.Length)]} {dem} {ten}";
            names.Add(full);
        }

        // Admin import theo đợt trước mỗi đợt khoá: K15 + K16, K17 + K18, K19
        foreach (var (name, i) in names.Select((n, i) => (n, i)))
        {
            if (ImportBatches.Contains(i))
            {
                audit.Record(admin, AuditActions.UsersImported, "USER", null, new { Created = i - lastBatch, Skipped = 0 });
                lastBatch = i;
                clock.Now = At(i == ImportBatches[0] ? 30 : 77, 9.2);
            }
            var user = NewUser(UsernameGenerator.NextAvailable(UsernameGenerator.Base(name)!, taken), name, UserRole.Trainee, hash, clock.Now);
            taken.Add(user.Username);
            users.Add(user);
            pool.Add(new Trainee(user.Id, user.Username, Math.Clamp(Normal(0.6, 0.16), 0.25, 0.96)));
            clock.Now = clock.Now.AddSeconds(20);
        }
        audit.Record(admin, AuditActions.UsersImported, "USER", null, new { Created = names.Count - lastBatch, Skipped = 0 });
        await sp.GetRequiredService<IUnitOfWork>().SaveChangesAsync(ct);
        return pool;
    }

    /// <summary>Học viên ngoài 2 tài khoản nhóm (Duy 21/12: khoảng 150 học viên): K15 + K16 56, K17 + K18 68, K19 24.</summary>
    private const int TraineeCount = 148;
    private static readonly int[] ImportBatches = [56, 124];

    private static User NewUser(string username, string fullName, UserRole role, string hash, DateTimeOffset createdAt) => new()
    {
        Id = Guid.CreateVersion7(),
        Username = username,
        FullName = fullName,
        Email = $"{username[UsernameGenerator.Prefix.Length..].Replace('-', '.').ToLowerInvariant()}@{EmailDomain}",
        Role = role,
        PasswordHash = hash,
        CreatedAt = createdAt,
    };

    // ───────────────────────────── bài tập

    private sealed record Catalog(
        Dictionary<string, List<Exercise>> Learn, Dictionary<string, List<Exercise>> Practice, Dictionary<Guid, Dictionary<int, Guid>> StepIds);

    private async Task<Catalog> LoadCatalogAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var sp = scope.ServiceProvider;
        var all = await sp.GetRequiredService<IExerciseRepository>().ListForClientAsync(ct);
        var predefined = all.Where(e => e.IsPredefined && e.CurrentVersionId is not null).OrderBy(e => e.Code).ToList();
        string VehicleOf(Exercise e) => e.Versions.First(v => v.Id == e.CurrentVersionId).Stages.First().Scenario.Vehicle.Code;
        var learn = predefined.Where(e => e.Purpose == ExercisePurpose.Learn).GroupBy(VehicleOf).ToDictionary(g => g.Key, g => g.ToList());
        var practice = predefined.Where(e => e.Purpose == ExercisePurpose.Practice).GroupBy(VehicleOf).ToDictionary(g => g.Key, g => g.ToList());
        var scenarioIds = predefined.SelectMany(e => e.Versions).SelectMany(v => v.Stages).Select(s => s.ScenarioId).Distinct().ToList();
        var stepIds = await sp.GetRequiredService<ISessionRepository>().StepIdsByScenarioAsync(scenarioIds, ct);
        return new Catalog(learn, practice, stepIds);
    }

    /// <summary>Bài tự soạn (nhân bản bài luyện tập — BR-39) ở đủ trạng thái: READY, PUBLISHED, RETURNED, PENDING, DRAFT.</summary>
    private async Task<Dictionary<string, Guid>> CreateCustomExercisesAsync(Dictionary<string, Guid> staff, Catalog catalog, CancellationToken ct)
    {
        var result = new Dictionary<string, Guid>();
        var tuan = staff.Keys.First(k => k.EndsWith("PM-Tuan", StringComparison.OrdinalIgnoreCase));
        var binh = staff.Keys.First(k => k.EndsWith("TT-Binh", StringComparison.OrdinalIgnoreCase));
        var phuc = staff.Keys.First(k => k.EndsWith("LH-Phuc", StringComparison.OrdinalIgnoreCase));
        var f16 = catalog.Practice.GetValueOrDefault("F16D") ?? [];
        var f4 = catalog.Practice.GetValueOrDefault("F4D") ?? [];
        if (f16.Count < 3 || f4.Count < 3) return result;

        // (khoá, tác giả, bài gốc, tên, ngày nộp hoặc null = nháp, quyết định duyệt)
        (string Key, string Author, Exercise Source, string Name, int Day, string? Review, string? Reason)[] plan =
        [
            ("k18a", DemoTeam.Instructor, f16[2], "Đẩy lùi A320 có sự cố — lớp G10", 56, "approve", null),
            ("tm", DemoTeam.Manager, f16[^1], "Bài tổng hợp F16D ca đêm", 64, "publish", null),
            ("returned", DemoTeam.Instructor, f4[^1], "Kéo dolly đường công vụ — G09", 62, "return",
                "Giai đoạn 3 (nối rơ-moóc) thiếu quy tắc \"Dây xích / cần kéo không ổn định\" — đoàn dolly vừa nối dễ lắc; thêm quy tắc này ở tab Quy tắc của giai đoạn 3 rồi nộp lại."),
            ("pending", binh, f4[2], "Lùi dolly vào ô — bài ôn tập G14", 80, null, null),
            ("draft", phuc, f16[1], "Kéo tiến A320 vào vị trí 30 — nháp", 0, null, null),
        ];

        foreach (var p in plan)
        {
            await using var scope = scopes.CreateAsyncScope();
            var sp = scope.ServiceProvider;
            var clock = new DemoClock(At(Math.Max(1, p.Day == 0 ? SpanDays - 3 : p.Day - 2), 9.5));
            var exercises = Create<ExerciseService>(sp, clock, true);
            var author = staff[p.Author];
            var detail = await exercises.DuplicateAsync(author, p.Source.Id, new DuplicateExerciseRequest(p.Name), ct);
            result[p.Key] = detail.Id;
            if (p.Day == 0) continue;

            var versionId = detail.LatestVersion.Id;
            if (p.Key == "returned")
                // Lý do trả lại phải sửa được trên W-08: bỏ quy tắc tuỳ chọn CHAIN_UNSTABLE của giai đoạn 3 (S09-F4D nối rơ-moóc) trước khi nộp
                versionId = (await exercises.SaveDraftAsync(author, detail.Id, WithoutRule(detail.LatestVersion, 3, "CHAIN_UNSTABLE"), ct)).Id;

            clock.Now = At(p.Day, 10.2);
            await exercises.SubmitAsync(author, versionId, new SubmitRequest("Nộp duyệt"), ct);
            if (p.Review is null || p.Author == DemoTeam.Manager && p.Review != "publish") continue;

            clock.Now = At(p.Day + 1, 8.7);
            var manager = staff[p.Author == DemoTeam.Manager ? tuan : DemoTeam.Manager];
            if (p.Review == "return")
                await exercises.ReviewAsync(manager, versionId, new ReviewDecisionRequest(ReviewDecision.Return, p.Reason), ct);
            else if (p.Review == "approve")
                await exercises.ReviewAsync(manager, versionId, new ReviewDecisionRequest(ReviewDecision.Approve, null), ct);
            else
            {
                // Training Manager tự soạn: Training Manager khác (Tuấn) duyệt, rồi chính tác giả đăng vào thư viện luyện tập (Duy 06/12)
                await exercises.ReviewAsync(manager, versionId, new ReviewDecisionRequest(ReviewDecision.Approve, null), ct);
                await exercises.PublishAsync(author, versionId, ct);
            }
        }
        return result;
    }

    private static ExerciseVersionInput WithoutRule(ExerciseVersionDto v, int stageNumber, string mistakeType) =>
        new(v.Name, v.LearningObjective, v.ReferenceProcedure, v.TimeOfDay, v.TimeLimitMin, v.SpeedLimitKmh, v.PassThreshold,
            [.. v.Stages.Select(st => st.StageNumber != stageNumber ? st : st with { Rules = [.. st.Rules.Where(r => r.MistakeType != mistakeType)] })],
            v.RowVersion);

    // ───────────────────────────── lớp và giao bài

    private async Task<List<(ClassPlan Plan, Guid ClassId, Guid InstructorId, List<Trainee> Members, List<Assigned> Assignments)>> CreateClassesAsync(
        Dictionary<string, Guid> staff, List<Trainee> pool, Catalog catalog, Dictionary<string, Guid> custom, CancellationToken ct)
    {
        string Staff(string suffix) => staff.Keys.First(k => k.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));
        string Binh = Staff("TT-Binh"), Phuc = Staff("LH-Phuc"), Long = Staff("NH-Long"), Hanh = Staff("VT-Hanh"), Hoang = DemoTeam.Instructor;
        // Duy 21/12: 5 khoá, 20 lớp — K15, K16 đã kết thúc (lớp lưu trữ), K17, K18 đang học, K19 sắp mở (lớp PLANNED, chưa giao bài)
        ClassPlan[] plans =
        [
            new("G01 - Xe đầu kéo F4D cơ bản", "K15", "Khoá K15 — làm quen F4D, khởi động, tiến lùi, đỗ xe.", Binh, "F4D", 7, 1, Archive: true, ArchiveDay: 41),
            new("G02 - Kéo dolly F4D", "K15", "Khoá K15 — nối dolly, kéo đoàn dolly trên đường công vụ.", Long, "F4D", 7, 1, Archive: true, ArchiveDay: 41),
            new("G03 - Vận hành F4D ca đêm", "K15", "Khoá K15 — vận hành F4D ban đêm, đèn và cảnh báo.", Binh, "F4D", 7, 2, Archive: true, ArchiveDay: 41),
            new("G04 - F4D và xe nâng ULD", "K15", "Khoá K15 — đưa dolly ULD tới xe nâng, rời về điểm chờ.", Hanh, "F4D", 7, 2, Archive: true, ArchiveDay: 41),
            new("G05 - Đẩy lùi tàu bay F16D", "K16", "Khoá K16 — kiểm tra xe và cần kéo, nối cần, đẩy lùi theo PB-01.", Phuc, "F16D", 7, 8, Archive: true, ArchiveDay: 48),
            new("G06 - Kéo tiến tàu bay F16D", "K16", "Khoá K16 — kéo tiến A320 vào vị trí đỗ.", Hoang, "F16D", 7, 8, Archive: true, ArchiveDay: 48),
            new("G07 - Lắp và tháo cần kéo", "K16", "Khoá K16 — lắp cần tại bãi, chuyển cần, tháo cần sau kéo.", Phuc, "F16D", 7, 9, Archive: true, ArchiveDay: 48),
            new("G08 - F16D xử lý sự cố", "K16", "Khoá K16 — xử lý sự cố khi đẩy lùi: vật cản, mất liên lạc.", Long, "F16D", 7, 9, Archive: true, ArchiveDay: 48),
            new("G09 - Vận hành xe đầu kéo F4D", "K17", "Khoá K17, nhóm A — xe đầu kéo F4D: dolly, ULD, đường công vụ.", Hoang, "F4D", 8, 36, Team: true),
            new("G10 - Kéo đẩy tàu bay F16D", "K17", "Khoá K17, nhóm B — đẩy lùi / kéo tiến A320 bằng BLISS-FOX F16D.", Hoang, "F16D", 8, 36, Team: true),
            new("G11 - F4D đường công vụ", "K17", "Khoá K17, nhóm C — kéo đoàn dolly trên đường công vụ, nhường tàu bay.", Binh, "F4D", 8, 37),
            new("G12 - F16D đẩy lùi theo PB-01", "K17", "Khoá K17, nhóm D — đẩy lùi theo tuyến PB-01, giao tiếp với tổ lái.", Phuc, "F16D", 8, 37),
            new("G13 - F4D và băng chuyền", "K17", "Khoá K17, nhóm E — đưa dolly tới băng chuyền hành lý, tháo dolly.", Hanh, "F4D", 8, 38),
            new("G14 - Xe đầu kéo F4D cơ bản", "K18", "Khoá K18 — làm quen F4D, tiến lùi, đỗ xe, lùi dolly vào ô.", Binh, "F4D", 7, 57),
            new("G15 - Đẩy lùi tàu bay F16D", "K18", "Khoá K18 — kiểm tra xe và cần kéo, nối cần, đẩy lùi theo PB-01.", Long, "F16D", 7, 57),
            new("G16 - F4D ca đêm và thời tiết xấu", "K18", "Khoá K18 — F4D ban đêm, mưa và sương.", Hanh, "F4D", 7, 58),
            new("G17 - F16D kéo tiến và tháo cần", "K18", "Khoá K18 — kéo tiến A320, tháo cần sau kéo.", Phuc, "F16D", 7, 58),
            new("G18 - Xe đầu kéo F4D (sắp mở)", "K19", "Khoá K19 — lớp F4D, bắt đầu tuần tới.", Long, "F4D", 8, 80, Planned: true),
            new("G19 - Kéo đẩy tàu bay F16D (sắp mở)", "K19", "Khoá K19 — lớp F16D, bắt đầu tuần tới.", Hoang, "F16D", 8, 80, Planned: true),
            new("G20 - Vận hành tổng hợp (sắp mở)", "K19", "Khoá K19 — lớp tổng hợp F4D, bắt đầu tuần tới.", Hanh, "F4D", 8, 81, Planned: true),
        ];

        var courses = await CreateCoursesAsync(ct);
        var team = pool.Take(2).ToList();
        var others = pool.Skip(2).ToList();
        var cursor = 0;
        var result = new List<(ClassPlan, Guid, Guid, List<Trainee>, List<Assigned>)>();
        foreach (var plan in plans)
        {
            await using var scope = scopes.CreateAsyncScope();
            var sp = scope.ServiceProvider;
            var clock = new DemoClock(At(plan.DayCreated, 8.4));
            var classes = Create<ClassService>(sp, clock, true);
            var assignments = Create<AssignmentService>(sp, clock, true);
            var instructorId = staff[plan.InstructorUsername];

            var cls = await classes.CreateAsync(instructorId,
                new ClassInput(plan.Name, plan.Description, !plan.Archive, null, courses[plan.Course], plan.Planned), ct);
            // học viên lần lượt theo thứ tự đợt nhập (K15 + K16, K17 + K18, K19) nên lớp không có người tạo tài khoản sau ngày mở lớp
            List<Trainee> members = [.. others.Skip(cursor).Take(plan.Size - (plan.Team ? team.Count : 0))];
            cursor += members.Count;
            if (plan.Team) members.InsertRange(0, team); // Lanh, An ở cả G09 và G10
            clock.Now = clock.Now.AddHours(1.5);
            await classes.AddMembersAsync(instructorId, cls.Id, new AddMembersRequest([.. members.Select(m => m.Username)]), ct);

            var list = new List<Assigned>();
            var practice = catalog.Practice.GetValueOrDefault(plan.Vehicle) ?? [];
            // lớp sắp mở chưa giao bài được (contract.56)
            var picks = plan.Planned ? [] : PickAssignments(plan, practice, custom);
            foreach (var (exerciseId, day, dueDays) in picks)
            {
                if (day >= SpanDays) continue;
                clock.Now = At(day, 7.8 + rng.NextDouble());
                var due = At(day + dueDays, 16.5);
                var a = await assignments.AssignAsync(instructorId, cls.Id, new AssignExerciseRequest(exerciseId, due), ct);
                list.Add(new Assigned(a.Id, a.ExerciseVersionId, clock.Now, due));
            }
            if (plan.Archive)
            {
                clock.Now = At(plan.ArchiveDay, 15.2);
                await classes.ArchiveAsync(instructorId, cls.Id, ct);
            }
            result.Add((plan, cls.Id, instructorId, members, list));
        }
        await EndOldCourseAsync(courses["K15"], 42, ct);
        await EndOldCourseAsync(courses["K16"], 49, ct);
        return result;
    }

    private List<(Guid ExerciseId, int Day, int DueDays)> PickAssignments(
        ClassPlan plan, List<Exercise> practice, Dictionary<string, Guid> custom)
    {
        // chỉ giao bài luyện tập / tự soạn: bài học (LEARN) chỉ chạy ở chế độ học, không nộp được phiên ASSIGNED
        var start = plan.DayCreated;
        Guid P(int i) => practice[Math.Min(i, practice.Count - 1)].Id;
        var picks = new List<(Guid, int, int)>
        {
            (P(0), start + 3, 9),
            (P(1), start + 11, 10),
            (P(2), start + 19, 10),
        };
        if (plan.Name.StartsWith("G10", StringComparison.Ordinal) && custom.TryGetValue("k18a", out var k18a))
            picks.Add((k18a, Math.Max(start + 22, 58), 12)); // sau khi bài tự soạn được duyệt (ngày 57)
        // lớp đã lưu trữ: bài cuối phải hết hạn trước ngày lưu trữ; lớp đang học: bài cuối còn mở, hạn nộp sau hôm nay
        picks.Add(plan.Archive
            ? (P(3), start + 27, Math.Max(3, plan.ArchiveDay - start - 28))
            : (P(3), Math.Min(SpanDays - 5, start + 28), 12));
        return picks;
    }

    // ───────────────────────────── phiên tập

    private async Task PlaySessionsAsync(
        List<(ClassPlan Plan, Guid ClassId, Guid InstructorId, List<Trainee> Members, List<Assigned> Assignments)> classes,
        Catalog catalog, CancellationToken ct)
    {
        var byTrainee = classes
            .SelectMany(c => c.Members.Select(m => (Trainee: m, Class: c)))
            .GroupBy(x => x.Trainee.Id);
        foreach (var group in byTrainee)
        {
            var trainee = group.First().Trainee;
            await using var scope = scopes.CreateAsyncScope();
            var sp = scope.ServiceProvider;
            var clock = new DemoClock(day0);
            var sessions = Create<SessionService>(sp, clock, false);
            var exercises = sp.GetRequiredService<IExerciseRepository>();
            var user = (await sp.GetRequiredService<IUserRepository>().GetByIdAsync(trainee.Id, ct))!;
            var versions = new Dictionary<Guid, ExerciseVersion>();
            async Task<ExerciseVersion> Version(Guid id) =>
                versions.TryGetValue(id, out var v) ? v : versions[id] = (await exercises.GetVersionAsync(id, ct))!;

            var plays = new List<(DateTimeOffset At, EnrollmentType Mode, Guid VersionId, Guid? AssignmentId, double Eff, Guid InstructorId)>();
            var vehicles = new HashSet<string>();
            foreach (var (_, c) in group)
            {
                if (c.Plan.Planned) continue; // lớp sắp mở: học viên chưa học
                vehicles.Add(c.Plan.Vehicle);
                foreach (var a in c.Assignments)
                {
                    if (rng.NextDouble() < 0.08) continue; // bỏ không làm
                    var attempts = 0;
                    var eff = trainee.Skill;
                    // ~15 % để sát hạn mới làm → có lượt nộp trễ (BR-27)
                    var t = rng.NextDouble() < 0.15 && a.Due is { } dueAt
                        ? dueAt.AddHours(-30 + rng.NextDouble() * 70)
                        : a.At.AddHours(4 + rng.NextDouble() * 60);
                    var limit = Min(now.AddHours(-2), (a.Due ?? now).AddDays(c.Plan.Archive ? 0 : 2.5));
                    while (attempts < 4 && t < limit)
                    {
                        plays.Add((WorkHours(t), EnrollmentType.Assigned, a.VersionId, a.AssignmentId, eff, c.InstructorId));
                        attempts++;
                        // người giỏi thường dừng sau lượt đạt; điểm tăng dần qua mỗi lượt
                        if (rng.NextDouble() < 0.45 + eff * 0.45) break;
                        eff = Math.Min(0.98, eff + 0.07 + rng.NextDouble() * 0.05);
                        t = t.AddHours(18 + rng.NextDouble() * 70);
                    }
                }
            }
            // Tự luyện ngoài lớp: bài học (LEARN) mấy tuần đầu khoá, luyện tập (PRACTICE) về sau — tính từ lớp đầu tiên của học viên
            var first = group.Where(x => !x.Class.Plan.Planned).Select(x => x.Class.Plan.DayCreated).DefaultIfEmpty(SpanDays).Min();
            foreach (var vehicle in vehicles)
            {
                var learn = catalog.Learn.GetValueOrDefault(vehicle) ?? [];
                for (var i = rng.Next(1, 5); i > 0 && learn.Count > 0; i--)
                    plays.Add((WorkHours(day0.AddDays(Math.Min(SpanDays - 1, first + rng.Next(1, 20))).AddHours(rng.NextDouble() * 9)), EnrollmentType.Learn,
                        learn[rng.Next(Math.Min(learn.Count, 6))].CurrentVersionId!.Value, null, trainee.Skill, Guid.Empty));
                var practice = catalog.Practice.GetValueOrDefault(vehicle) ?? [];
                for (var i = rng.Next(0, 3); i > 0 && practice.Count > 0; i--)
                    plays.Add((WorkHours(day0.AddDays(Math.Min(SpanDays - 1, first + rng.Next(12, 40))).AddHours(rng.NextDouble() * 9)), EnrollmentType.Practice,
                        practice[rng.Next(practice.Count)].CurrentVersionId!.Value, null, trainee.Skill + 0.05, Guid.Empty));
            }

            foreach (var play in plays.Where(p => p.At < now.AddHours(-1)).OrderBy(p => p.At))
            {
                var version = await Version(play.VersionId);
                var progress = (play.At - day0).TotalDays / SpanDays;
                var eff = Math.Clamp(play.Eff + progress * 0.08, 0.2, 0.99);
                var (record, batches) = BuildRecord(play.Mode, version, play.AssignmentId, play.At, eff, catalog.StepIds);

                Login(user, record.StartedAt.AddMinutes(-3 - rng.Next(8)), "launcher");
                clock.Now = record.EndedAt;
                var (result, _) = await sessions.SubmitAsync(trainee.Id, record, ct);
                foreach (var batch in batches) await sessions.UploadTelemetryAsync(trainee.Id, record.SessionId, batch, ct);
                sessionCount++;
                if (play.Mode == EnrollmentType.Assigned && result.Outcome != SessionOutcome.Aborted)
                    commentable.Add((record.SessionId, play.InstructorId, record.EndedAt, result.Outcome == SessionOutcome.Passed, result.Score));
            }
            await sp.GetRequiredService<IUnitOfWork>().SaveChangesAsync(ct);
        }
    }

    private (SessionRecord Record, List<TelemetryBatch> Batches) BuildRecord(
        EnrollmentType mode, ExerciseVersion version, Guid? assignmentId, DateTimeOffset startedAt, double eff,
        Dictionary<Guid, Dictionary<int, Guid>> stepIds)
    {
        var sessionId = Guid.CreateVersion7();
        var samples = new List<TelemetrySampleDto>();
        var stages = new List<SessionStageRecord>();
        var offset = 0.0;
        var leaves = rng.NextDouble() < 0.035; // bỏ giữa chừng → ABORTED
        var endReason = EndReason.Completed;
        double? reaction = null;
        var stageList = version.Stages.OrderBy(s => s.StageNumber).ToList();
        // Duy 15/12: thời gian làm trải quanh thời gian ước tính (người giỏi nhanh hơn, có người chậm quá ước tính) để xếp loại
        // theo thời gian có ý nghĩa; trước đây lượt demo nào cũng chỉ hết khoảng nửa thời gian ước tính
        var pace = Math.Clamp(1.4 - 0.75 * eff + Normal(0, 0.15), 0.5, 1.7);

        foreach (var (stage, index) in stageList.Select((s, i) => (s, i)))
        {
            var code = stage.Scenario.Code;
            var orders = stepIds.GetValueOrDefault(stage.ScenarioId)?.Keys.OrderBy(o => o).ToList() ?? [];
            var idle = 20 + orders.Count * (8 + rng.NextDouble() * 9) * (1.4 - eff * 0.5);
            var (wobble, speed) = (0.3 + (1 - eff) * 2.8, 0.92 + (1 - eff) * 0.55);
            var (track, duration) = DemoTracks.Build(code, offset, idle, wobble, speed, rng);
            var target = stage.Scenario.EstimatedMinutes * 60 * pace * (0.92 + rng.NextDouble() * 0.16);
            if (duration < target)
            {
                // chậm hơn: đứng lâu hơn ở các bước kiểm tra đầu giai đoạn
                idle += target - duration;
                (track, duration) = DemoTracks.Build(code, offset, idle, wobble, speed, rng);
            }
            samples.AddRange(track);

            var steps = orders.ToDictionary(o => o, o => new StepProgressRecord(o, StepProgressState.DoneInOrder,
                (decimal)Math.Round(offset + idle * (orders.IndexOf(o) + 1) / (orders.Count + 1), 1)));
            var rules = stage.Rules.OrderBy(r => r.RuleOrder).ToList();
            var violations = new List<ViolationRecord>();
            var critical = rng.NextDouble() < (1 - eff) * 0.05 && rules.Any(r => Key(r) == ExerciseService.CriticalCollisionKey);
            var n = Poisson(Math.Max(0.15, (1 - eff) * 6.5));
            // loại lỗi luôn Nguy hiểm (va chạm tàu bay, gãy cần, gập đoàn…) không bốc ngẫu nhiên — chỉ va chạm theo tỉ lệ ở trên
            var mistakes = rules.Select((r, i) => (Rule: r, Index: i)).Where(x => Key(x.Rule) is { } k && !AGVS.DAL.Postgres.ReferenceData.AlwaysCriticalRules.Contains(k)).ToList();
            for (var k = 0; k < n && mistakes.Count > 0; k++)
            {
                var pick = Weighted(mistakes, x => Weight(Key(x.Rule)!, stage.FaultCode is not null));
                var at = offset + rng.NextDouble() * duration;
                var key = Key(pick.Rule)!;
                int? stepOrder = null;
                if (key is "STEP_MISSING" or "STEP_ORDER" && orders.Count > 0)
                {
                    stepOrder = orders[rng.Next(orders.Count)];
                    steps[stepOrder.Value] = steps[stepOrder.Value] with
                    {
                        State = key == "STEP_MISSING" ? StepProgressState.Skipped : StepProgressState.DoneOutOfOrder,
                        PerformedAtSec = key == "STEP_MISSING" ? null : steps[stepOrder.Value].PerformedAtSec,
                    };
                    at = (double)(steps[stepOrder.Value].PerformedAtSec ?? (decimal)at);
                }
                var (x, z) = Near(track, at);
                var cruise = DemoTracks.CruiseKmh(code);
                violations.Add(new ViolationRecord((decimal)Math.Round(at, 1), x, z, key, Severity.Minor, pick.Index, null,
                    key == "COLLISION" ? Pick("cọc tiêu", "xe băng chuyền", "dolly đỗ", "biển báo") : null,
                    key == "OVERSPEED" ? (decimal)Math.Round(cruise + 3 + rng.NextDouble() * 6, 1) : null,
                    key == "OFF_ROUTE" ? (decimal)Math.Round(2 + rng.NextDouble() * 3.5, 1) : null,
                    key == "EMERGENCY_TIMEOUT" ? (decimal)Math.Round(6 + rng.NextDouble() * 6, 1) : null,
                    stepOrder));
            }
            if (critical)
            {
                var at = offset + duration * (0.5 + rng.NextDouble() * 0.4);
                var (x, z) = Near(track, at);
                var idx = rules.FindIndex(r => Key(r) == ExerciseService.CriticalCollisionKey);
                violations.Add(new ViolationRecord((decimal)Math.Round(at, 1), x, z, ExerciseService.CriticalCollisionKey, Severity.Critical, idx, null,
                    Pick("cánh tàu bay A320", "càng mũi A320", "nhân viên mặt đất"), null, null, null, null));
                endReason = EndReason.CriticalMistake;
            }

            var conditions = ConditionCount(stage);
            var met = Enumerable.Range(0, conditions).ToList();
            if (met.Count > 0 && (critical || rng.NextDouble() < (1 - eff) * 0.07)) met.RemoveAt(rng.Next(met.Count));

            decimal? faultAt = null;
            if (stage.FaultCode is not null)
            {
                faultAt = (decimal)Math.Round(offset + idle + (duration - idle) * 0.45, 1);
                reaction = 1.5 + (1 - eff) * 7 + rng.NextDouble() * 2;
            }
            stages.Add(new SessionStageRecord(stage.StageNumber, stage.ScenarioId, stage.FaultCode, faultAt, stage.StartWeatherPresetId,
                stage.ChangeWeatherPresetId is null ? null : (decimal)Math.Round(offset + duration * 0.5, 1),
                met, null, [.. steps.Values.OrderBy(s => s.StepOrder)], violations,
                StartedAtSec: (decimal)Math.Round(offset, 1), DurationSec: (decimal)Math.Round(duration, 1)));
            offset += duration + 8;

            if (critical) break;
            if (leaves && index == stageList.Count / 2) { endReason = EndReason.Left; break; }
        }

        var ended = startedAt.AddSeconds(offset);
        var batches = samples.Chunk(SessionService.MaxSamplesPerBatch)
            .Select((chunk, i) => new TelemetryBatch(sessionId, i, [.. chunk])).ToList();
        var record = new SessionRecord(sessionId, mode, version.Id, assignmentId, startedAt, ended, endReason, false, version.TimeOfDay,
            stageList[0].StartWeatherPresetId, reaction is null ? null : (decimal)Math.Round(reaction.Value, 1), null, ClientVersion, batches.Count, stages);
        return (record, batches);
    }

    private static string? Key(EvaluationRule rule) => rule.Kind == RuleKind.Mistake ? rule.ScoreRule?.RuleKey : null;

    private static double Weight(string key, bool hasFault) => key switch
    {
        "OVERSPEED" => 3,
        "OFF_ROUTE" => 3,
        "STEP_MISSING" => 2.4,
        "STEP_ORDER" => 2,
        "STOP_POSITION" => 2.2,
        "LIGHTS" => 1.4,
        "PARKING_BRAKE" => 1.6,
        "TOW_ANGLE" => 1.3,
        "CHAIN_UNSTABLE" => 1.1,
        "SIGNAL_IGNORED" => 0.8,
        "COLLISION" => 0.7,
        "EMERGENCY_TIMEOUT" => hasFault ? 1.5 : 0,
        "TIME_LIMIT" => 0.25,
        _ => 0.8,
    };

    private static int ConditionCount(ExerciseStage stage)
    {
        if (string.IsNullOrWhiteSpace(stage.CompletionConditions)) return 0;
        return System.Text.Json.Nodes.JsonNode.Parse(stage.CompletionConditions) is System.Text.Json.Nodes.JsonArray a ? a.Count : 0;
    }

    private static (decimal? X, decimal? Z) Near(List<TelemetrySampleDto> track, double atSec)
    {
        if (track.Count == 0) return (null, null);
        var best = track.MinBy(s => Math.Abs((double)s.T - atSec))!;
        return (best.X, best.Z);
    }

    // ───────────────────────────── nhận xét, đăng nhập, hoàn tất tài khoản

    private static readonly string[] GoodComments =
    [
        "Thao tác chắc tay, giữ tốc độ đúng giới hạn suốt tuyến. Tiếp tục phát huy.",
        "Kiểm tra trước vận hành đầy đủ, đúng thứ tự. Lần sau chú ý quan sát gương khi lùi.",
        "Đạt yêu cầu. Dừng đúng vị trí, phối hợp tín hiệu tốt.",
    ];

    private static readonly string[] FixComments =
    [
        "Còn vượt tốc ở đoạn gần tàu bay — nhớ giới hạn 5 km/h trong khu vực này.",
        "Bỏ sót bước kiểm tra phanh tay trước khi rời xe. Xem lại mục 8.4 giáo trình.",
        "Lệch khỏi vạch dẫn khi vào cua, giảm tốc sớm hơn và đánh lái đều tay.",
        "Phản ứng với sự cố còn chậm. Ôn lại quy trình dừng khẩn cấp rồi tập lại bài này.",
    ];

    private async Task CommentAsync(CancellationToken ct)
    {
        foreach (var batch in commentable.Where(_ => rng.NextDouble() < 0.12).Chunk(40))
        {
            await using var scope = scopes.CreateAsyncScope();
            var sp = scope.ServiceProvider;
            var clock = new DemoClock(now);
            var results = Create<ResultService>(sp, clock, true);
            foreach (var c in batch)
            {
                clock.Now = Min(now.AddMinutes(-30), c.EndedAt.AddHours(3 + rng.NextDouble() * 30));
                var text = c.Passed ? GoodComments[rng.Next(GoodComments.Length)] : FixComments[rng.Next(FixComments.Length)];
                await results.CommentAsync(c.InstructorId, c.SessionId, new CommentSessionRequest(text), ct);
            }
        }
    }

    /// <summary>Ghi một lượt đăng nhập (mỗi người mỗi ngày một dòng LOGIN) — ghi vào nhật ký ở bước cuối.</summary>
    private void Login(User user, DateTimeOffset at, string client)
    {
        if (!loginDays.Add((user.Id, DateOnly.FromDateTime(at.ToOffset(Vn).DateTime)))) return;
        if (!lastLogin.TryGetValue(user.Id, out var prev) || prev < at) lastLogin[user.Id] = at;
        pendingLogins.Add((user.Id, user.Role, at, client));
    }

    private readonly List<(Guid UserId, UserRole Role, DateTimeOffset At, string Client)> pendingLogins = [];

    private async Task FinishUsersAsync(Dictionary<string, Guid> staff, List<Trainee> pool, string password, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var sp = scope.ServiceProvider;
        var users = sp.GetRequiredService<IUserRepository>();
        var auditRepo = sp.GetRequiredService<IAuditLogRepository>();
        var clock = new DemoClock(now);
        var audit = new AuditTrail(auditRepo, clock);

        foreach (var (userId, role, at, client) in pendingLogins)
        {
            auditRepo.Add(new AuditLog
            {
                UserId = userId,
                Role = role.ToString(),
                Action = AuditActions.Login,
                TargetType = "USER",
                TargetId = userId.ToString(),
                Detail = $$"""{"client":"{{client}}"}""",
                OccurredAt = at,
            });
        }
        // Cán bộ đăng nhập Portal các ngày làm việc
        foreach (var id in staff.Values)
        {
            var user = (await users.GetByIdAsync(id, ct))!;
            for (var d = 0; d <= SpanDays; d++)
            {
                var at = At(d, 7.6 + rng.NextDouble() * 1.5);
                if (at > now || at.ToOffset(Vn).DayOfWeek is DayOfWeek.Sunday || rng.NextDouble() < 0.18) continue;
                if (user.Role == UserRole.Admin && rng.NextDouble() < 0.5) continue;
                auditRepo.Add(new AuditLog
                {
                    UserId = id,
                    Role = user.Role.ToString(),
                    Action = AuditActions.Login,
                    TargetType = "USER",
                    TargetId = id.ToString(),
                    Detail = """{"client":"portal"}""",
                    OccurredAt = at,
                });
                lastLogin[id] = at;
            }
        }
        foreach (var (id, at) in lastLogin)
            if (await users.GetByIdAsync(id, ct) is { } u) u.LastLoginAt = at;

        // 2 học viên nghỉ học → Admin vô hiệu hoá; 1 tài khoản mới tạo hôm qua chưa đổi mật khẩu
        var admin = (await users.GetByUsernameAsync(DemoTeam.Admin, ct))!;
        foreach (var t in pool.Skip(pool.Count - 9).Take(2))
        {
            var u = (await users.GetByIdAsync(t.Id, ct))!;
            u.Status = UserStatus.Inactive;
            clock.Now = At(SpanDays - 6, 9.3);
            audit.Record(admin, AuditActions.UserDeactivated, "USER", u.Id.ToString(), new { u.Username });
        }
        clock.Now = now.AddDays(-1);
        var taken = await users.UsernamesStartingWithAsync(UsernameGenerator.Prefix, ct);
        const string newName = "Đặng Quốc Khánh";
        var fresh = NewUser(UsernameGenerator.NextAvailable(UsernameGenerator.Base(newName)!, taken), newName, UserRole.Trainee,
            sp.GetRequiredService<IPasswordHasher>().Hash(password), clock.Now);
        fresh.MustChangePassword = true;
        users.Add(fresh);
        audit.Record(admin, AuditActions.UserCreated, "USER", fresh.Id.ToString(), new { fresh.Username, Role = "Trainee" });
        await sp.GetRequiredService<IUnitOfWork>().SaveChangesAsync(ct);
    }

    /// <summary>Duy 21/12: 5 khoá — K15, K16 đã kết thúc, K17, K18 đang học, K19 sắp mở (bắt đầu tuần tới).</summary>
    private async Task<Dictionary<string, Guid>> CreateCoursesAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var sp = scope.ServiceProvider;
        var manager = await sp.GetRequiredService<IUserRepository>().GetByUsernameAsync(DemoTeam.Manager, ct)
            ?? throw new InvalidOperationException("Thiếu tài khoản Training Manager của nhóm");
        var clock = new DemoClock(At(-5, 9));
        var service = Create<CourseService>(sp, clock, true);
        var result = new Dictionary<string, Guid>();
        (string Code, string Name, string Note, int CreatedDay, int StartDay, int Weeks)[] plans =
        [
            ("K15", "Khoá K15 — Xe đầu kéo F4D", "Khoá F4D: khởi động, tiến lùi, kéo dolly, đưa ULD tới xe nâng.", -5, 0, 6),
            ("K16", "Khoá K16 — Kéo đẩy tàu bay F16D", "Khoá F16D: kiểm tra xe và cần kéo, nối cần, đẩy lùi / kéo tiến A320.", -3, 7, 6),
            ("K17", "Khoá K17 — Vận hành xe kéo đẩy", "Khoá tổng hợp F4D và F16D, năm lớp.", 30, 35, 10),
            ("K18", "Khoá K18 — Xe kéo đẩy cơ bản", "Khoá cơ bản F4D và F16D, bốn lớp.", 52, 56, 8),
            ("K19", "Khoá K19 — Xe kéo đẩy nâng cao", "Khoá sắp mở: đã xếp lớp, chưa giao bài.", 78, SpanDays + 7, 10),
        ];
        foreach (var c in plans)
        {
            clock.Now = At(c.CreatedDay, 9);
            var start = DateOnly.FromDateTime(At(c.StartDay, 8).UtcDateTime);
            var dto = await service.CreateAsync(manager.Id, new CourseInput(c.Code, c.Name, c.Note, start, start.AddDays(c.Weeks * 7), null), ct);
            result[c.Code] = dto.Id;
        }
        return result;
    }

    /// <summary>Kết thúc khoá đã học xong sau khi lưu trữ các lớp của nó.</summary>
    private async Task EndOldCourseAsync(Guid courseId, int day, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var sp = scope.ServiceProvider;
        var manager = await sp.GetRequiredService<IUserRepository>().GetByUsernameAsync(DemoTeam.Manager, ct);
        if (manager is null) return;
        await Create<CourseService>(sp, new DemoClock(At(day, 9)), true).EndAsync(manager.Id, courseId, ct);
    }

    // ───────────────────────────── tiện ích

    /// <summary>Service nghiệp vụ dùng đồng hồ demo (và audit theo đồng hồ đó) thay cho giờ thật.</summary>
    private static T Create<T>(IServiceProvider sp, DemoClock clock, bool withAudit) where T : class =>
        withAudit
            ? ActivatorUtilities.CreateInstance<T>(sp, clock, new AuditTrail(sp.GetRequiredService<IAuditLogRepository>(), clock))
            : ActivatorUtilities.CreateInstance<T>(sp, clock);

    /// <summary>Ngày thứ <paramref name="day"/> của khoảng demo, <paramref name="hourVn"/> giờ Việt Nam.</summary>
    private DateTimeOffset At(int day, double hourVn) => day0.AddDays(day).AddHours(hourVn).Subtract(Vn);

    /// <summary>Đưa về giờ tập (7:30 – 17:00 giờ Việt Nam), Chủ nhật lùi sang thứ Hai.</summary>
    private DateTimeOffset WorkHours(DateTimeOffset t)
    {
        var local = t.ToOffset(Vn);
        var date = local.Date;
        if (local.DayOfWeek == DayOfWeek.Sunday) date = date.AddDays(1);
        var hour = 7.5 + rng.NextDouble() * 9.5;
        return new DateTimeOffset(date, Vn).AddHours(hour).ToUniversalTime();
    }

    private static DateTimeOffset Min(DateTimeOffset a, DateTimeOffset b) => a < b ? a : b;

    private string Pick(params string[] items) => items[rng.Next(items.Length)];

    private int Poisson(double lambda)
    {
        var l = Math.Exp(-lambda);
        var k = 0;
        var p = 1.0;
        do { k++; p *= rng.NextDouble(); } while (p > l);
        return k - 1;
    }

    private double Normal(double mean, double sd) =>
        mean + sd * Math.Sqrt(-2 * Math.Log(1 - rng.NextDouble())) * Math.Cos(2 * Math.PI * rng.NextDouble());

    private T Weighted<T>(IReadOnlyList<T> items, Func<T, double> weight)
    {
        var total = items.Sum(weight);
        if (total <= 0) return items[rng.Next(items.Count)];
        var r = rng.NextDouble() * total;
        foreach (var item in items)
        {
            r -= weight(item);
            if (r <= 0) return item;
        }
        return items[^1];
    }
}

/// <summary>Đồng hồ chỉnh tay cho seed demo: service nghiệp vụ ghi thời điểm quá khứ như lúc thao tác thật.</summary>
public sealed class DemoClock(DateTimeOffset start) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = start;

    public override DateTimeOffset GetUtcNow() => Now;
}
