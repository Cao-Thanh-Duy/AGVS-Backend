using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Catalog.Validators;
using AGVS.BLL.Modules.Classes;
using AGVS.BLL.Modules.Client;
using AGVS.BLL.Modules.Settings;
using AGVS.BLL.Modules.Settings.Validators;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests.Client;

// Test case Report 5: ES-01 (SRS 3.12.1, Table 8 #6, #7), BR-11, BR-30, UC-49. Viết trước, cài đặt ở BE-09 (#94).
public class ClientContentServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 10, 8, 0, 0, TimeSpan.Zero);

    private readonly InMemoryStore _store = new InMemoryStore().WithReferenceData();
    private readonly ClientContentService _sut;
    private readonly CatalogService _catalog;
    private readonly User _t1 = new() { Username = "trainee01", FullName = "Nguyễn Văn An", Role = UserRole.Trainee, PasswordHash = "x" };
    private readonly User _t2 = new() { Username = "trainee02", FullName = "Lê Thị Bảo", Role = UserRole.Trainee, PasswordHash = "x" };
    private readonly User _ins = new() { Username = "instructor", FullName = "Trần Thị Bình", Role = UserRole.Instructor, PasswordHash = "x" };
    private readonly User _ins2 = new() { Username = "instructor2", FullName = "Phạm Văn Cường", Role = UserRole.Instructor, PasswordHash = "x" };
    private readonly User _mgr = new() { Username = "manager", FullName = "Lê Văn Quản", Role = UserRole.TrainingManager, PasswordHash = "x" };
    private readonly Scenario _pushback;

    public ClientContentServiceTests()
    {
        _store.Users.AddRange([_t1, _t2, _ins, _ins2, _mgr]);
        _pushback = _store.Scenarios.Single(s => s.Code == "S07-F16D-PushbackA320");
        var objective = new ScenarioObjective { ScenarioId = _pushback.Id, ObjectiveOrder = 1, ObjectiveType = "COMPLETE_STEPS" };
        objective.Steps.Add(new ScenarioStep { StepOrder = 1, Instruction = "Bật đèn xoay", CheckKey = "BEACON_ON" });
        _pushback.Objectives.Add(objective);

        var audit = new AuditTrail(_store, new FixedClock(Now));
        _catalog = new CatalogService(_store, _store, _store, _store, _store, audit, new UpdateVehicleRequestValidator(), new VehicleComponentInputValidator(),
            new UpdateScenarioRequestValidator(), new FixedClock(Now));
        var settings = new SettingsService(_store, _store, _store, _store, audit, new WeatherPresetInputValidator(), new ScoringSettingsValidator(),
            new SpeedLimitSettingsValidator(), new FixedClock(Now));
        var assignments = new AssignmentService(_store, _store, _store, _store, audit, new FixedClock(Now));
        _sut = new ClientContentService(_catalog, VehicleAuthoringSut.Create(_store), settings, _store, _store, assignments, _store, new FixedClock(Now));
    }

    [Fact]
    public async Task Phuong_tien_tu_them_di_danh_sach_rieng_va_doi_ma_phien_ban()
    {
        var before = (await _sut.GetContentAsync(null)).Package!;
        Assert.Empty(before.CustomVehicles);
        var model = new VehicleModel { FileName = "a.glb", FilePath = "a/b/model.glb", Sha256 = "x", Version = 1, UploadedBy = _mgr };
        var vehicle = new Vehicle
        {
            Code = "MOOC",
            Name = "Moóc hàng",
            Category = VehicleKind.Custom,
            ModelAssetKey = "",
            ModelSource = ModelSource.Uploaded,
            Type = ReferenceData.VehicleTypes[4],
            CurrentModel = model,
            CurrentModelId = model.Id,
            Status = VehicleStatus.Draft,
        };
        _store.Vehicles.Add(vehicle);
        Assert.Equal(before.ContentVersion, (await _sut.GetContentAsync(null)).ContentVersion); // bản nháp không ảnh hưởng Unity

        vehicle.Status = VehicleStatus.Active;
        var after = (await _sut.GetContentAsync(null)).Package!;
        Assert.Equal("MOOC", Assert.Single(after.CustomVehicles).Code);
        Assert.NotEqual(before.ContentVersion, after.ContentVersion);
        // Bản Unity cũ chỉ đọc vehicles / equipment: không được lẫn phương tiện nó không có prefab
        Assert.Equal(before.Vehicles.Select(v => v.Code), after.Vehicles.Select(v => v.Code));
        Assert.Equal(before.Equipment.Select(v => v.Code), after.Equipment.Select(v => v.Code));
    }

    // ───────────────────────────── dữ liệu mẫu

    private ExerciseVersion Version(
        string name, VersionStatus status = VersionStatus.Published, ExercisePurpose purpose = ExercisePurpose.Practice, User? owner = null,
        short number = 1, Exercise? exercise = null, Scenario? scenario = null, bool predefined = false)
    {
        var ex = exercise ?? new Exercise
        {
            OwnerId = (owner ?? _mgr).Id,
            Owner = owner ?? _mgr,
            Code = $"EX-{_store.Exercises.Count + 1:D4}",
            Name = name,
            Purpose = purpose,
            IsPredefined = predefined,
        };
        var v = new ExerciseVersion
        {
            ExerciseId = ex.Id,
            Exercise = ex,
            VersionNumber = number,
            LearningObjective = "Mục tiêu " + name,
            ReferenceProcedure = "M-096",
            Status = status,
            TimeLimitMin = 15,
            SpeedLimitKmh = 5,
            PassThreshold = 80,
        };
        var stage = new ExerciseStage
        {
            VersionId = v.Id,
            Version = v,
            StageNumber = 1,
            ScenarioId = (scenario ?? _pushback).Id,
            RouteCode = "PB-01",
            StartWeatherPresetId = ReferenceData.ClearPresetId,
            CompletionConditions = """[{"type":"FINAL_POSITION","feedbackWhenMissed":"a"}]""",
        };
        var scoreRule = _store.ScoreRules.Single(r => r.RuleKey == "OVERSPEED");
        stage.Rules.Add(new EvaluationRule
        {
            RuleOrder = 1,
            Kind = RuleKind.Mistake,
            ScoreRuleId = scoreRule.Id,
            TriggerEvent = "SPEED_ABOVE_LIMIT",
            DetectionMethod = "THRESHOLD",
            Severity = Severity.Major,
            Penalty = 10,
            FeedbackMessage = "Quá tốc",
            Source = "M-096",
        });
        v.Stages.Add(stage);
        ex.Versions.Add(v);
        if (status is VersionStatus.Ready or VersionStatus.Published) ex.CurrentVersionId = v.Id;
        if (!_store.Exercises.Contains(ex)) _store.Exercises.Add(ex);
        _store.Versions.Add(v);
        return v;
    }

    private static string[] Names(IEnumerable<ClientExerciseDto> list) => [.. list.Select(e => e.ExerciseName)];

    // ───────────────────────────── gói nội dung (ES-01, Table 8 #6)

    [Fact]
    public async Task ES01_Goi_noi_dung_co_xe_bo_phan_ban_do_giao_trinh_kich_ban_thoi_tiet_cham_diem_toc_do_su_co()
    {
        var result = await _sut.GetContentAsync(null);

        var p = result.Package!;
        Assert.StartsWith("c-", result.ContentVersion, StringComparison.Ordinal);
        Assert.Equal(result.ContentVersion, p.ContentVersion);
        Assert.Equal(Now, p.GeneratedAt);
        Assert.Equal(["F16D", "F4D"], p.Vehicles.Select(v => v.Code).Order());
        // thiết bị kéo đẩy đi riêng ở equipment (Duy 28/11: Unity phủ chữ bộ phận Portal sửa lên màn tìm hiểu thiết bị)
        Assert.Equal(["DOLLY_5FT", "TOWBAR_AERO", "TOWBAR_HYDRO"], p.Equipment.Select(v => v.Code).Order());
        Assert.Single(p.Maps);
        Assert.Equal(2, p.Syllabi.Count);
        Assert.Equal(31, p.Scenarios.Count);
        Assert.Equal("Bật đèn xoay", p.Scenarios.Single(s => s.Code == "S07-F16D-PushbackA320").Steps.Single().Instruction);
        Assert.Equal(5, p.WeatherPresets.Count);
        Assert.Equal(24, p.Scoring.Rules.Count); // + 7 loại Nguy hiểm riêng (Duy 09/12, contract.45)
        Assert.Equal(5, p.SpeedLimits.Limits.Count);
        Assert.Equal(7, p.Faults.Count);
    }

    [Fact]
    public async Task Xe_ngung_dung_va_kich_ban_cua_no_khong_co_trong_goi_preset_ngung_dung_bi_bo_BR09()
    {
        await _catalog.SetVehicleStatusAsync(_mgr.Id, ReferenceData.F4dId, new SetActiveStatusRequest(CatalogStatus.Retired));
        _store.Presets.Single(p => p.Name == "Sương mù dày").Status = CatalogStatus.Retired;

        var p = (await _sut.GetContentAsync(null)).Package!;

        Assert.Equal(["F16D"], p.Vehicles.Select(v => v.Code));
        Assert.Equal(13, p.Scenarios.Count);
        Assert.All(p.Scenarios, s => Assert.Equal("F16D", s.VehicleCode));
        Assert.DoesNotContain(p.WeatherPresets, w => w.Name == "Sương mù dày");
    }

    [Fact]
    public async Task Goi_co_ca_bo_phan_ngung_dung_kem_trang_thai_de_Unity_an()
    {
        _store.Components.AddRange(
            new VehicleComponent { VehicleId = ReferenceData.F16dId, Name = "Còi", Zone = "CABIN", Location = "Vô-lăng", Function = "Báo", HighlightKey = "coi" },
            new VehicleComponent { VehicleId = ReferenceData.F16dId, Name = "Đèn", Zone = "EXTERIOR", Location = "Nóc", Function = "Chiếu sáng", HighlightKey = "den", Status = CatalogStatus.Retired });

        var f16d = (await _sut.GetContentAsync(null)).Package!.Vehicles.Single(v => v.Code == "F16D");

        // Duy 28/11: Unity khớp bộ phận theo highlight key, bộ phận RETIRED gửi kèm status để Unity ẩn khỏi màn tìm hiểu
        Assert.Equal(2, f16d.Components.Count);
        Assert.Equal(CatalogStatus.Retired, f16d.Components.Single(c => c.HighlightKey == "den").Status);
        Assert.Equal(CatalogStatus.Active, f16d.Components.Single(c => c.HighlightKey == "coi").Status);
    }

    [Fact]
    public async Task Ma_phien_ban_on_dinh_khi_noi_dung_khong_doi_va_doi_khi_noi_dung_doi()
    {
        var first = (await _sut.GetContentAsync(null)).ContentVersion;
        var again = (await _sut.GetContentAsync(null)).ContentVersion;
        Assert.Equal(first, again);

        await _catalog.UpdateVehicleAsync(_mgr.Id, ReferenceData.F16dId,
            new UpdateVehicleRequest("BLISS-FOX F16D mới", null, [], null, "0"));
        var afterVehicle = (await _sut.GetContentAsync(null)).ContentVersion;
        Assert.NotEqual(first, afterVehicle);

        _store.Presets.Add(new WeatherPreset { Name = "Mưa phùn", Weather = Weather.Rain, Intensity = WeatherIntensity.Light, VisibilityM = 1500, SurfaceFriction = 0.85m });
        var afterPreset = (await _sut.GetContentAsync(null)).ContentVersion;
        Assert.NotEqual(afterVehicle, afterPreset);

        _store.ScoreRules.Single(r => r.RuleKey == "OVERSPEED").DefaultValue = 15;
        Assert.NotEqual(afterPreset, (await _sut.GetContentAsync(null)).ContentVersion);
    }

    [Theory]
    [InlineData("{v}")]                // mã trần như contentVersion Unity đã lưu
    [InlineData("\"{v}\"")]            // ETag chuẩn HTTP có ngoặc kép
    [InlineData("W/\"{v}\"")]          // ETag yếu
    [InlineData("\"khac\", \"{v}\"")]  // danh sách nhiều giá trị, có một giá trị khớp
    public async Task If_None_Match_khop_ma_phien_ban_thi_khong_doi(string template)
    {
        var version = (await _sut.GetContentAsync(null)).ContentVersion;

        var result = await _sut.GetContentAsync(template.Replace("{v}", version, StringComparison.Ordinal));

        Assert.Null(result.Package);
        Assert.Equal(version, result.ContentVersion);
    }

    [Fact]
    public async Task If_None_Match_cu_hoac_rong_thi_tra_goi_day_du()
    {
        var current = (await _sut.GetContentAsync(null)).ContentVersion;

        Assert.NotNull((await _sut.GetContentAsync("c-khongdung")).Package);
        Assert.NotNull((await _sut.GetContentAsync("   ")).Package);
        Assert.NotNull((await _sut.GetContentAsync("\"c-0000\"")).Package);
        Assert.Equal(current, (await _sut.GetContentAsync("c-khongdung")).ContentVersion);
    }

    // ───────────────────────────── bài học: mọi vai trò (Table 8 #7)

    [Fact]
    public async Task Bai_hoc_cho_moi_vai_tro_chi_gom_bai_PUBLISHED_dang_dung_kem_ket_qua_LEARN()
    {
        Version("Học đẩy lùi", purpose: ExercisePurpose.Learn);
        Version("Học nháp", VersionStatus.Draft, ExercisePurpose.Learn);
        var retired = Version("Học đã ngừng", purpose: ExercisePurpose.Learn);
        retired.Exercise.Status = ExerciseStatus.Retired;
        var learned = Version("Học khởi động", purpose: ExercisePurpose.Learn);
        _store.Enrollments.Add(new ExerciseEnrollment
        {
            UserId = _t1.Id,
            VersionId = learned.Id,
            EnrollmentType = EnrollmentType.Learn,
            Status = EnrollmentStatus.Completed,
            AttemptCount = 2,
            BestScore = 90,
        });

        var trainee = await _sut.GetExercisesAsync(_t1.Id);
        var instructor = await _sut.GetExercisesAsync(_ins.Id);

        Assert.Equal(["Học khởi động", "Học đẩy lùi"], Names(trainee.Learn).Order(StringComparer.Ordinal));
        Assert.Equal(2, instructor.Learn.Count);
        var done = trainee.Learn.Single(e => e.ExerciseName == "Học khởi động");
        Assert.Equal((EnrollmentType.Learn, EnrollmentStatus.Completed, 2, (int?)90), (done.Enrollment.Type, done.Enrollment.Status, done.Enrollment.AttemptCount, done.Enrollment.BestScore));
        var fresh = trainee.Learn.Single(e => e.ExerciseName == "Học đẩy lùi");
        Assert.Equal((EnrollmentStatus.NotStarted, 0, (Guid?)null), (fresh.Enrollment.Status, fresh.Enrollment.AttemptCount, fresh.Enrollment.EnrollmentId));
        Assert.Equal(done.Version.Id, learned.Id);
    }

    // ───────────────────────────── học viên: luyện tập và bài giao (UC-49, BR-11)

    [Fact]
    public async Task Hoc_vien_thay_thu_vien_luyen_tap_PUBLISHED_khong_thay_READY_nhap_hoac_bai_hoc_kem_ket_qua_tot_nhat_UC49()
    {
        var predefined = Version("Pushback hoàn chỉnh", predefined: true);
        predefined.Exercise.Purpose = ExercisePurpose.Practice;
        Version("Bài giảng viên đã publish", owner: _ins);
        Version("Bài READY chưa publish", VersionStatus.Ready, owner: _ins);
        Version("Bài nháp", VersionStatus.Draft, owner: _ins);
        Version("Bài học", purpose: ExercisePurpose.Learn);
        _store.Enrollments.Add(new ExerciseEnrollment
        {
            UserId = _t1.Id,
            VersionId = predefined.Id,
            EnrollmentType = EnrollmentType.Practice,
            Status = EnrollmentStatus.Passed,
            AttemptCount = 3,
            BestScore = 92,
            PassedAt = Now.AddDays(-1),
            LastAttemptAt = Now.AddHours(-3),
        });

        var delivery = await _sut.GetExercisesAsync(_t1.Id);

        Assert.Equal(["Bài giảng viên đã publish", "Pushback hoàn chỉnh"], Names(delivery.Predefined).Order(StringComparer.Ordinal));
        var mine = delivery.Predefined.Single(e => e.ExerciseName == "Pushback hoàn chỉnh");
        Assert.Equal((EnrollmentType.Practice, EnrollmentStatus.Passed, 3, (int?)92), (mine.Enrollment.Type, mine.Enrollment.Status, mine.Enrollment.AttemptCount, mine.Enrollment.BestScore));
        Assert.Equal(Now.AddDays(-1), mine.Enrollment.PassedAt);
        Assert.Null(mine.AssignmentId);
        Assert.Equal(EnrollmentStatus.NotStarted, delivery.Predefined.Single(e => e.ExerciseName != "Pushback hoàn chỉnh").Enrollment.Status);
        Assert.Empty(delivery.Demo);
        Assert.Empty(delivery.TestRun);
    }

    [Fact]
    public async Task Noi_dung_bai_day_du_giai_doan_quy_tac_dieu_kien_hoan_thanh_cho_Unity()
    {
        var v = Version("Pushback hoàn chỉnh");

        var e = Assert.Single((await _sut.GetExercisesAsync(_t1.Id)).Predefined);

        Assert.Equal(v.Id, e.Version.Id);
        Assert.Equal("Mục tiêu Pushback hoàn chỉnh", e.Version.LearningObjective);
        var stage = Assert.Single(e.Version.Stages);
        Assert.Equal(_pushback.Id, stage.ScenarioId);
        Assert.Equal("OVERSPEED", Assert.Single(stage.Rules).MistakeType);
        Assert.Equal(10, stage.Rules[0].Penalty);
        Assert.Single(stage.CompletionConditions);
    }

    [Fact]
    public async Task BR11_Bai_giao_chi_cua_lop_hoc_vien_la_thanh_vien_dang_mo_kem_lop_han_nop_va_trang_thai()
    {
        var v1 = Version("Bài giao A");
        var v2 = Version("Bài giao B");
        var cls = new TrainingClass { Code = "K7Q2M9", Name = "K18 - F16D", InstructorId = _ins.Id, Instructor = _ins };
        var other = new TrainingClass { Code = "B2C3D4", Name = "Lớp khác", InstructorId = _ins2.Id, Instructor = _ins2 };
        _store.Classes.AddRange([cls, other]);
        _store.Members.Add(new ClassMember { ClassId = cls.Id, UserId = _t1.Id, AddedById = _ins.Id });
        _store.Members.Add(new ClassMember { ClassId = other.Id, UserId = _t2.Id, AddedById = _ins2.Id });
        var open = new ClassExercise { ClassId = cls.Id, VersionId = v1.Id, AssignedById = _ins.Id, DueAt = Now.AddDays(5) };
        var cancelled = new ClassExercise { ClassId = cls.Id, VersionId = v2.Id, AssignedById = _ins.Id, Status = ClassExerciseStatus.Cancelled };
        var foreign = new ClassExercise { ClassId = other.Id, VersionId = v2.Id, AssignedById = _ins2.Id };
        _store.ClassExercises.AddRange([open, cancelled, foreign]);
        var enrollment = new ExerciseEnrollment
        {
            UserId = _t1.Id,
            VersionId = v1.Id,
            EnrollmentType = EnrollmentType.Assigned,
            Status = EnrollmentStatus.NotPassed,
            AttemptCount = 1,
            BestScore = 70,
            Late = true,
        };
        _store.Enrollments.Add(enrollment);
        // số liệu bài giao tính từ các lượt làm sau lúc giao
        _store.Sessions.Add(new TrainingSession
        {
            EnrollmentId = enrollment.Id,
            Mode = EnrollmentType.Assigned,
            StartedAt = open.CreatedAt.AddHours(1),
            EndedAt = open.CreatedAt.AddHours(2),
            Outcome = SessionOutcome.Failed,
            Score = 70,
            Late = true,
            ClientVersion = "1.0.0",
        });

        var mine = (await _sut.GetExercisesAsync(_t1.Id)).Assigned;
        var theirs = (await _sut.GetExercisesAsync(_t2.Id)).Assigned;

        var a = Assert.Single(mine);
        Assert.Equal(("Bài giao A", open.Id, "K18 - F16D", (DateTimeOffset?)Now.AddDays(5)), (a.ExerciseName, a.AssignmentId, a.ClassName, a.DueAt));
        Assert.Equal(v1.Id, a.Version.Id);
        Assert.Equal((EnrollmentType.Assigned, EnrollmentStatus.NotPassed, 1, true), (a.Enrollment.Type, a.Enrollment.Status, a.Enrollment.AttemptCount, a.Enrollment.Late));
        // contract.47: Unity sắp danh sách theo ngày tạo / sửa / giao
        Assert.Equal(_store.ClassExercises.Single(c => c.Id == open.Id).CreatedAt, a.AssignedAt);
        Assert.Equal((v1.Exercise.CreatedAt, v1.Exercise.UpdatedAt), (a.CreatedAt!.Value, a.UpdatedAt!.Value));
        Assert.Equal("Bài giao B", Assert.Single(theirs).ExerciseName); // lớp khác, bài giao của chính lớp đó
        Assert.Equal(other.Id, _store.ClassExercises.Single(c => c.Id == Assert.Single(theirs).AssignmentId).ClassId);
    }

    [Fact]
    public async Task Bai_giao_giu_dung_phien_ban_da_giao_du_bai_da_co_ban_nhap_moi_hon()
    {
        var v1 = Version("Bài giao A", VersionStatus.Ready);
        Version("Bài giao A", VersionStatus.Draft, number: 2, exercise: v1.Exercise);
        var cls = new TrainingClass { Code = "K7Q2M9", Name = "K18", InstructorId = _ins.Id, Instructor = _ins };
        _store.Classes.Add(cls);
        _store.Members.Add(new ClassMember { ClassId = cls.Id, UserId = _t1.Id, AddedById = _ins.Id });
        _store.ClassExercises.Add(new ClassExercise { ClassId = cls.Id, VersionId = v1.Id, AssignedById = _ins.Id });

        var a = Assert.Single((await _sut.GetExercisesAsync(_t1.Id)).Assigned);

        Assert.Equal((v1.Id, 1), (a.Version.Id, a.Version.VersionNumber));
    }

    // ───────────────────────────── giảng viên và Training Manager: demo, chạy thử (BR-30)

    [Fact]
    public async Task BR30_Giang_vien_thay_demo_bai_cua_minh_va_bai_PUBLISHED_chay_thu_ban_nhap_RETURNED_READY_cua_minh()
    {
        Version("Bài published của người khác");
        Version("Bài ready của người khác", VersionStatus.Ready, owner: _ins2);
        Version("Bài học", purpose: ExercisePurpose.Learn);
        Version("Nháp của tôi", VersionStatus.Draft, owner: _ins);
        Version("Trả lại của tôi", VersionStatus.Returned, owner: _ins);
        Version("Ready của tôi", VersionStatus.Ready, owner: _ins);
        Version("Chờ duyệt của tôi", VersionStatus.Pending, owner: _ins);
        Version("Nháp của người khác", VersionStatus.Draft, owner: _ins2);
        Version("Đã ngừng của tôi", VersionStatus.Retired, owner: _ins);

        var d = await _sut.GetExercisesAsync(_ins.Id);

        // Duy 06/12: bài READY của người khác không hiện với giảng viên
        Assert.Equal(["Bài published của người khác", "Ready của tôi"], Names(d.Demo).Order(StringComparer.Ordinal));
        Assert.Equal(["Nháp của tôi", "Ready của tôi", "Trả lại của tôi"], Names(d.TestRun).Order(StringComparer.Ordinal));
        Assert.All(d.Demo, e => Assert.Equal(EnrollmentType.Demo, e.Enrollment.Type));
        Assert.All(d.TestRun, e => Assert.Equal(EnrollmentType.TestRun, e.Enrollment.Type));
        Assert.Empty(d.Predefined);
        Assert.Empty(d.Assigned);
    }

    [Fact]
    public async Task Training_Manager_demo_moi_bai_da_duyet_chay_thu_chi_ban_nhap_cua_chinh_minh_kem_ket_qua_TEST_RUN()
    {
        var mine = Version("Nháp của quản lý", VersionStatus.Draft, owner: _mgr);
        Version("Nháp của giảng viên", VersionStatus.Draft, owner: _ins);
        Version("Ready của giảng viên", VersionStatus.Ready, owner: _ins);
        _store.Enrollments.Add(new ExerciseEnrollment
        {
            UserId = _mgr.Id,
            VersionId = mine.Id,
            EnrollmentType = EnrollmentType.TestRun,
            Status = EnrollmentStatus.Passed,
            AttemptCount = 2,
            BestScore = 88,
        });

        var d = await _sut.GetExercisesAsync(_mgr.Id);

        Assert.Equal(["Ready của giảng viên"], Names(d.Demo));
        var t = Assert.Single(d.TestRun);
        Assert.Equal(("Nháp của quản lý", 2, (int?)88), (t.ExerciseName, t.Enrollment.AttemptCount, t.Enrollment.BestScore));
    }

    [Fact]
    public async Task Training_Manager_thay_bai_cho_duyet_cua_moi_tac_gia_de_chay_thu_giang_vien_khong_thay()
    {
        Version("Chờ duyệt của giảng viên", VersionStatus.Pending, owner: _ins);
        Version("Chờ duyệt của giảng viên khác", VersionStatus.Pending, owner: _ins2);
        Version("Nháp của giảng viên", VersionStatus.Draft, owner: _ins);
        Version("Bài học chờ duyệt", VersionStatus.Pending, purpose: ExercisePurpose.Learn);
        var v1 = Version("Bài đã duyệt có bản mới", VersionStatus.Ready, owner: _ins);
        Version("Bài đã duyệt có bản mới", VersionStatus.Pending, number: 2, exercise: v1.Exercise, owner: _ins);

        var mgr = await _sut.GetExercisesAsync(_mgr.Id);
        var ins = await _sut.GetExercisesAsync(_ins.Id);
        var trainee = await _sut.GetExercisesAsync(_t1.Id);

        Assert.Equal(["Bài đã duyệt có bản mới", "Chờ duyệt của giảng viên", "Chờ duyệt của giảng viên khác"], Names(mgr.Review).Order(StringComparer.Ordinal));
        Assert.All(mgr.Review, e => Assert.Equal((EnrollmentType.TestRun, VersionStatus.Pending), (e.Enrollment.Type, e.Version.Status)));
        Assert.All(mgr.Review, e => Assert.NotNull(e.TestRunIssues));
        Assert.Equal(2, mgr.Review.Single(e => e.ExerciseName == "Bài đã duyệt có bản mới").Version.VersionNumber);
        // Duy 06/12: Unity ghi tên người soạn ở Bài chờ duyệt
        Assert.Equal(_ins.FullName, mgr.Review.Single(e => e.ExerciseName == "Chờ duyệt của giảng viên").OwnerName);
        Assert.Equal(_ins2.FullName, mgr.Review.Single(e => e.ExerciseName == "Chờ duyệt của giảng viên khác").OwnerName);
        Assert.Empty(ins.Review);
        Assert.Empty(trainee.Review);
    }

    [Fact]
    public async Task Bai_chay_thu_kem_van_de_con_thieu_bai_khac_khong_co()
    {
        Version("Nháp thiếu của tôi", VersionStatus.Draft, owner: _ins);
        Version("Bài published của người khác");

        var d = await _sut.GetExercisesAsync(_ins.Id);

        var t = Assert.Single(d.TestRun);
        Assert.NotEmpty(t.TestRunIssues!);
        Assert.All(t.TestRunIssues!, m => Assert.StartsWith("Giai đoạn 1: ", m, StringComparison.Ordinal));
        Assert.All(d.Demo, e => Assert.Null(e.TestRunIssues));
    }

    [Fact]
    public async Task Moi_phien_ban_moi_nhat_cua_bai_chi_xuat_hien_mot_lan_mot_danh_sach()
    {
        var v1 = Version("Bài hai phiên bản", VersionStatus.Published, owner: _ins);
        Version("Bài hai phiên bản", VersionStatus.Draft, number: 2, exercise: v1.Exercise, owner: _ins);

        var instructor = await _sut.GetExercisesAsync(_ins.Id);
        var trainee = await _sut.GetExercisesAsync(_t1.Id);

        Assert.Equal(v1.Id, Assert.Single(instructor.Demo).Version.Id);     // bản đã duyệt hiện hành
        Assert.Equal(2, Assert.Single(instructor.TestRun).Version.VersionNumber); // bản nháp mới của chính mình
        Assert.Equal(v1.Id, Assert.Single(trainee.Predefined).Version.Id);   // học viên chỉ thấy bản đã publish
    }

    [Fact]
    public async Task Bai_dung_kich_ban_cua_xe_ngung_dung_bi_an_khoi_moi_danh_sach()
    {
        var f4dScenario = _store.Scenarios.First(s => s.VehicleId == ReferenceData.F4dId);
        Version("Bài F4D", scenario: f4dScenario, owner: _ins);
        Version("Bài F16D", owner: _ins);
        await _catalog.SetVehicleStatusAsync(_mgr.Id, ReferenceData.F4dId, new SetActiveStatusRequest(CatalogStatus.Retired));

        Assert.Equal(["Bài F16D"], Names((await _sut.GetExercisesAsync(_t1.Id)).Predefined));
        Assert.Equal(["Bài F16D"], Names((await _sut.GetExercisesAsync(_ins.Id)).Demo));
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
