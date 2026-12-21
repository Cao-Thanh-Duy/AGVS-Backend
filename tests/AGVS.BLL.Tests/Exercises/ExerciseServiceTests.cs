using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Exercises;
using AGVS.BLL.Modules.Exercises.Dtos;
using AGVS.BLL.Modules.Exercises.Validators;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests.Exercises;

// Viết trước (#80), cài đặt ở #39 + BE-08. Test case Report 5: EXV-01 … EXV-03 (Unit Test), TC-ST-01 … TC-ST-06 (SDD Table 21),
// EM-01 … EM-05, TC-F08-01 … 03. Luật: BR-10, BR-12, BR-16, BR-19, BR-20, BR-23, BR-24, BR-34, BR-37, BR-39.
public class ExerciseServiceTests
{
    private readonly InMemoryStore _store = new InMemoryStore().WithReferenceData();
    private readonly ExerciseService _sut;
    private readonly User _instructor = new() { Username = "instructor", FullName = "Trần Thị Bình", Role = UserRole.Instructor, PasswordHash = "x" };
    private readonly User _other = new() { Username = "instructor2", FullName = "Phạm Văn Cường", Role = UserRole.Instructor, PasswordHash = "x" };
    private readonly User _manager = new() { Username = "manager", FullName = "Lê Văn Quản", Role = UserRole.TrainingManager, PasswordHash = "x" };
    private readonly User _manager2 = new() { Username = "manager2", FullName = "Đỗ Thị Duyệt", Role = UserRole.TrainingManager, PasswordHash = "x" };
    private readonly Scenario _pushback;   // S07-F16D
    private readonly Scenario _towbar;     // S06-F16D (cùng xe F16D)
    private readonly Scenario _f4d;        // S01-F4D (xe khác)

    public ExerciseServiceTests()
    {
        _store.Users.AddRange([_instructor, _other, _manager, _manager2]);
        _pushback = WithSteps("S07-F16D-PushbackA320");
        _towbar = WithSteps(ReferenceData.Scenarios.First(s => s.VehicleId == ReferenceData.F16dId && s.Code != "S07-F16D-PushbackA320").Code);
        _f4d = WithSteps(ReferenceData.Scenarios.First(s => s.VehicleId == ReferenceData.F4dId).Code);
        _sut = new ExerciseService(_store, _store, _store, _store, _store, new AuditTrail(_store, TimeProvider.System),
            new ExerciseVersionInputValidator(), TimeProvider.System);
    }

    private Scenario WithSteps(string code)
    {
        var s = _store.Scenarios.Single(x => x.Code == code);
        var o = new ScenarioObjective { ScenarioId = s.Id, ObjectiveOrder = 1, ObjectiveType = "COMPLETE_STEPS" };
        o.Steps.Add(new ScenarioStep { StepOrder = 1, Instruction = "Bật đèn xoay", CheckKey = "BEACON_ON" });
        o.Steps.Add(new ScenarioStep { StepOrder = 2, Instruction = "Thực hiện thao tác chính", CheckKey = "MAIN" });
        s.Objectives.Add(o);
        return s;
    }

    private static async Task<AppException> Fails(Func<Task> act) => await Assert.ThrowsAsync<AppException>(act);

    // ───────────────────────────── dữ liệu mẫu

    private static EvaluationRuleDto Rule(string mistakeType = "OVERSPEED", int penalty = 10, Severity severity = Severity.Major) =>
        new(RuleKind.Mistake, mistakeType, "SPEED_ABOVE_LIMIT", DetectionMethod.Threshold, 5, 2, null, null, severity, penalty,
            "Vượt quá 5 km/h khi đẩy tàu bay", "M-096 8.5");

    private static EvaluationRuleDto CriticalCollision() =>
        new(RuleKind.Mistake, "COLLISION_CRITICAL", "CONTACT_AIRCRAFT", DetectionMethod.Contact, null, null, null, null, Severity.Critical, 100,
            "Va chạm tàu bay", "M-096 8.5");

    private static ExerciseStageDto Stage(Scenario scenario, int number = 1, string? faultCode = null) =>
        new(number, scenario.Id, "STAND-20-NOSE", true, AttachedAtStart.TowbarAndAircraft, "PB-01", "STAND-20", [1, 2],
            faultCode is null ? null : new StageFaultDto(faultCode, new TriggerDto(TriggerKind.StepReached, StepOrder: 2)),
            ReferenceData.ClearPresetId, null, RulesFor(scenario),
            [new CompletionConditionDto(CompletionType.FinalPosition, "STAND-20", 0.5m, null, "Dừng sai vị trí")]);

    /// <summary>Quy tắc hợp lệ của kịch bản (BE-RULES): OVERSPEED nếu kịch bản chấm quá tốc, va chạm tàu bay, rồi các quy tắc bắt buộc còn lại.</summary>
    private static List<EvaluationRuleDto> RulesFor(Scenario scenario)
    {
        var options = CatalogService.ReadRuleOptions(scenario.RuleOptions);
        var rules = new List<EvaluationRuleDto>();
        if (options.Any(o => o.RuleKey == "OVERSPEED")) rules.Add(Rule());
        rules.Add(CriticalCollision());
        rules.AddRange(options.Where(o => o.Requirement == RuleRequirement.Required && o.RuleKey != "COLLISION_CRITICAL")
            .Select(o => RuleTemplates.Build(o.RuleKey, ReferenceData.AlwaysCriticalRules.Contains(o.RuleKey) ? 100 : 10, "M-096")));
        return rules;
    }

    private ExerciseVersionInput Input(string name = "Đẩy lùi A320 ban đêm", params ExerciseStageDto[] stages) =>
        new(name, "Đẩy lùi A320 an toàn theo tuyến PB-01", "VJC-VJAA-M-096 mục 8.5", TimeOfDay.Night, 15, 5, 80,
            stages.Length == 0 ? [Stage(_pushback)] : stages, null);

    private async Task<ExerciseDetailDto> Draft(User author, ExerciseVersionInput? input = null) =>
        await _sut.CreateAsync(author.Id, input ?? Input());

    private async Task<Guid> Ready(User author, string name = "Đẩy lùi A320 ban đêm")
    {
        var d = await Draft(author, Input(name));
        await _sut.SubmitAsync(author.Id, d.LatestVersion.Id, new SubmitRequest(null));
        // Training Manager cũng phải chờ một Training Manager khác duyệt (Duy 06/12).
        var reviewer = author.Id == _manager.Id ? _manager2 : _manager;
        await _sut.ReviewAsync(reviewer.Id, d.LatestVersion.Id, new ReviewDecisionRequest(ReviewDecision.Approve, null));
        return d.LatestVersion.Id;
    }

    private ExerciseVersion Version(Guid id) => _store.Versions.Single(v => v.Id == id);

    // ───────────────────────────── trọng số giai đoạn + hệ số nhóm lỗi (hội đồng 12/12)

    [Fact]
    public async Task Trong_so_giai_doan_trong_khoang_mac_dinh_theo_cai_dat_he_so_nhom_chup_vao_phien_ban()
    {
        _store.ScoringWeights.Single(w => w.Key == MistakeGroups.Safety).Value = 1.5m;

        // không gửi trọng số → mặc định của Training Manager (1); quá tối đa (5) → 400 theo đúng giai đoạn
        var d = await Draft(_instructor);
        Assert.Equal(1, d.LatestVersion.Stages[0].Weight);
        var bad = await Fails(() => _sut.CreateAsync(_instructor.Id, Input("Quá trọng số", Stage(_pushback) with { Weight = 6 })));
        Assert.Equal(ErrorCodes.OutOfRange, bad.Code);
        Assert.Contains(bad.Details, x => x.Field == "stages[0].weight");

        var ok = await _sut.CreateAsync(_instructor.Id, Input("Trọng số 3", Stage(_pushback) with { Weight = 3 }));
        var v = ok.LatestVersion;
        Assert.Equal(3, v.Stages[0].Weight);
        Assert.Equal(1.5m, v.GroupWeights![MistakeGroups.Safety]);
        // quá tốc độ (An toàn) điểm trừ 10 → thật 15, mức độ theo số thật
        var overspeed = v.Stages[0].Rules.Single(r => r.MistakeType == "OVERSPEED");
        Assert.Equal((10, 15, MistakeGroups.Safety), (overspeed.Penalty, overspeed.WeightedPenalty, overspeed.Group));
        Assert.Equal(Severity.Severe, overspeed.Severity);

        // đổi hệ số sau khi lưu: phiên bản đã lưu giữ bản chụp cũ
        _store.ScoringWeights.Single(w => w.Key == MistakeGroups.Safety).Value = 2m;
        Assert.Equal(1.5m, WeightMath.Read(Version(v.Id).GroupWeights)[MistakeGroups.Safety]);
    }

    // ───────────────────────────── bài nháp đủ điều kiện chạy thử (Duy 28/11)

    [Fact]
    public async Task Danh_sach_dem_van_de_con_thieu_cua_ban_dang_soan()
    {
        var full = await Draft(_instructor, Input("Bài đủ"));
        var stage = Stage(_pushback) with { Rules = [] };
        var thieu = await Draft(_instructor, Input("Bài thiếu quy tắc", stage) with { LearningObjective = "" });
        var ready = Version(await Ready(_instructor, "Bài đã duyệt"));

        var items = (await _sut.ListAsync(_instructor.Id, new ListExercisesRequest())).Items;

        Assert.Equal(0, items.Single(x => x.Id == full.Id).DraftIssueCount);
        Assert.True(items.Single(x => x.Id == thieu.Id).DraftIssueCount >= 2);
        Assert.Null(items.Single(x => x.Id == ready.ExerciseId).DraftIssueCount);
        Assert.Contains("Giai đoạn 1: Cần ít nhất một quy tắc chấm",
            ExerciseService.CompletenessMessages(_store.Versions.Single(v => v.ExerciseId == thieu.Id)));
    }

    // ───────────────────────────── xoá bài nháp (Duy 28/11)

    [Fact]
    public async Task Xoa_bai_nhap_cua_minh_xoa_ca_phien_ban_va_luot_chay_thu()
    {
        var d = await Draft(_instructor);
        var enrollment = new ExerciseEnrollment { UserId = _instructor.Id, VersionId = d.LatestVersion.Id, EnrollmentType = EnrollmentType.TestRun };
        _store.Enrollments.Add(enrollment);
        _store.Sessions.Add(new TrainingSession { Id = Guid.NewGuid(), EnrollmentId = enrollment.Id, Mode = EnrollmentType.TestRun, ClientVersion = "1.0.4" });

        await _sut.DeleteAsync(_instructor.Id, d.Id);

        Assert.Empty(_store.Exercises);
        Assert.Empty(_store.Versions);
        Assert.Empty(_store.Enrollments);
        Assert.Empty(_store.Sessions);
        Assert.Contains(_store.Audit, a => a.Action == "EXERCISE_DELETED");
    }

    [Fact]
    public async Task Xoa_duoc_bai_bi_tra_lai()
    {
        var d = await Draft(_instructor);
        await _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null));
        await _sut.ReviewAsync(_manager.Id, d.LatestVersion.Id, new ReviewDecisionRequest(ReviewDecision.Return, "Thiếu bước kiểm tra chốt cắt"));

        await _sut.DeleteAsync(_instructor.Id, d.Id);

        Assert.Empty(_store.Exercises);
    }

    [Fact]
    public async Task Khong_xoa_bai_cua_nguoi_khac_ke_ca_Training_Manager()
    {
        var d = await Draft(_instructor);

        Assert.Equal("FORBIDDEN", (await Fails(() => _sut.DeleteAsync(_other.Id, d.Id))).Code);
        Assert.Equal("FORBIDDEN", (await Fails(() => _sut.DeleteAsync(_manager.Id, d.Id))).Code);
        Assert.Single(_store.Exercises);
    }

    [Fact]
    public async Task Khong_xoa_bai_dang_cho_duyet()
    {
        var pending = await Draft(_instructor, Input("Bài chờ duyệt"));
        await _sut.SubmitAsync(_instructor.Id, pending.LatestVersion.Id, new SubmitRequest(null));

        Assert.Equal("INVALID_STATE", (await Fails(() => _sut.DeleteAsync(_instructor.Id, pending.Id))).Code);
        Assert.Single(_store.Exercises);
    }

    [Fact]
    public async Task Xoa_duoc_bai_san_sang_giao_cua_minh_khi_chua_giao_lop()
    {
        var ready = Version(await Ready(_instructor, "Bài đã duyệt"));
        var trial = new ExerciseEnrollment { UserId = _instructor.Id, VersionId = ready.Id, EnrollmentType = EnrollmentType.TestRun };
        _store.Enrollments.Add(trial);

        await _sut.DeleteAsync(_instructor.Id, ready.ExerciseId);

        Assert.Empty(_store.Exercises);
        Assert.Empty(_store.Enrollments);
    }

    [Fact]
    public async Task Khong_xoa_bai_san_sang_giao_da_giao_lop_hoac_cua_nguoi_khac()
    {
        var ready = Version(await Ready(_instructor, "Bài đã giao lớp"));
        _store.ClassExercises.Add(new ClassExercise { ClassId = Guid.NewGuid(), VersionId = ready.Id, AssignedById = _instructor.Id });

        Assert.Equal("INVALID_STATE", (await Fails(() => _sut.DeleteAsync(_instructor.Id, ready.ExerciseId))).Code);
        Assert.Equal("FORBIDDEN", (await Fails(() => _sut.DeleteAsync(_other.Id, ready.ExerciseId))).Code);
        Assert.Single(_store.Exercises);
    }

    [Fact]
    public async Task Khong_xoa_bai_da_dang()
    {
        var ready = Version(await Ready(_manager, "Bài đã đăng"));
        await _sut.PublishAsync(_manager.Id, ready.Id);

        Assert.Equal("INVALID_STATE", (await Fails(() => _sut.DeleteAsync(_manager.Id, ready.ExerciseId))).Code);
    }

    // ───────────────────────────── soạn bài (3.6.1, 3.6.2)

    [Fact]
    public async Task QA_Tao_bai_cung_luc_trung_ma_thi_lay_ma_moi_roi_luu_lai()
    {
        _store.FailSavesWithUniqueViolation = 1; // yêu cầu khác vừa ghi trước cùng mã EX-0001

        var d = await Draft(_instructor);

        Assert.Equal("EX-0002", d.Code);
        Assert.Equal(1, _store.SaveCount);
    }

    [Fact]
    public async Task QA_Trung_ma_mai_khong_het_thi_409_DUPLICATE_khong_500()
    {
        _store.FailSavesWithUniqueViolation = 99;

        var ex = await Fails(() => Draft(_instructor));

        Assert.Equal("DUPLICATE", ex.Code);
        Assert.Equal(AppErrorKind.Conflict, ex.Kind);
    }

    [Fact]
    public async Task EM01_Tao_bai_nhieu_stage_luu_DRAFT_dung_thu_tu_va_ghi_audit()
    {
        var d = await Draft(_instructor, Input("Bài hai stage", Stage(_towbar, 1), Stage(_pushback, 2, "SHEAR_PIN_SHEARED")));

        Assert.Equal(VersionStatus.Draft, d.LatestVersion.Status);
        Assert.Equal(1, d.LatestVersion.VersionNumber);
        Assert.Equal("F16D", d.VehicleCode);                       // xe suy từ kịch bản (BR-37)
        Assert.Equal(ExercisePurpose.Custom, d.Purpose);
        Assert.Equal([_towbar.Id, _pushback.Id], d.LatestVersion.Stages.Select(s => s.ScenarioId));
        Assert.Equal("SHEAR_PIN_SHEARED", d.LatestVersion.Stages[1].Fault!.FaultCode);
        Assert.StartsWith("EX-", d.Code, StringComparison.Ordinal);
        Assert.Contains(_store.Audit, a => a.Action == "EXERCISE_SAVED");
    }

    [Fact]
    public async Task EM02_Cac_stage_phai_cung_mot_xe_BR37()
    {
        var ex = await Fails(() => Draft(_instructor, Input("Lẫn xe", Stage(_pushback, 1), Stage(_f4d, 2))));
        Assert.Equal("STAGES_VEHICLE_MISMATCH", ex.Code);
        Assert.Equal(AppErrorKind.BusinessRule, ex.Kind);
        Assert.Empty(_store.Exercises);
    }

    [Fact]
    public async Task Cac_giai_doan_phai_theo_cung_ban_giao_trinh()
    {
        // Duy 27/11: bộ kịch bản theo một bản giáo trình — kịch bản dựng theo bản M-096 khác không ghép chung bài được
        var newer = new Syllabus { Id = Guid.CreateVersion7(), Code = "VJC-VJAA-M-096", Title = "M-096", Issue = "04", Revision = "00", IssueDate = new DateOnly(2027, 1, 1) };
        _store.Syllabi.Add(newer);
        _towbar.SyllabusId = newer.Id;

        var ex = await Fails(() => Draft(_instructor, Input("Lẫn bản giáo trình", Stage(_pushback, 1), Stage(_towbar, 2))));

        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "stages");
        Assert.Empty(_store.Exercises);
    }

    [Fact]
    public async Task Quy_trinh_tham_chieu_khong_bat_buoc()
    {
        // tham chiếu giáo trình của bài suy từ kịch bản; ô quy trình tham chiếu để trống vẫn lưu và nộp được
        var detail = await Draft(_instructor, Input() with { ReferenceProcedure = null });
        var problems = await _sut.ValidateAsync(_instructor.Id, detail.LatestVersion.Id);

        Assert.Equal("", detail.LatestVersion.ReferenceProcedure);
        Assert.DoesNotContain(problems.Problems, p => p.Field == "referenceProcedure");
    }

    [Fact]
    public async Task EM03_Su_co_chi_chon_trong_kich_ban_cua_stage_BR10()
    {
        // S07-F16D không cho WARNING_LIGHT
        var ex = await Fails(() => Draft(_instructor, Input("Sai sự cố", Stage(_pushback, 1, "WARNING_LIGHT"))));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "stages[0].fault.faultCode");
    }

    [Fact]
    public async Task Loai_loi_ngoai_bang_cua_kich_ban_bi_tu_choi_BE_RULES()
    {
        // S01-F16D (kiểm tra xe, không chạy xe): bài học Unity không ghi quá tốc → không gắn OVERSPEED được
        var stage = Stage(_towbar) with { Rules = [.. RulesFor(_towbar), Rule("OVERSPEED")] };
        var ex = await Fails(() => Draft(_instructor, Input("Kiểm tra xe có quá tốc", stage)));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field.EndsWith(".mistakeType", StringComparison.Ordinal) && d.Message.Contains("OVERSPEED"));
    }

    [Fact]
    public async Task Quy_tac_den_chi_khi_dem_mua_suong_va_xu_ly_su_co_chi_khi_co_su_co_BE_RULES()
    {
        var lights = Rule("LIGHTS", 5);
        // ban ngày, trời quang: chưa cần đèn pha
        var dayInput = Input("Ban ngày có đèn", Stage(_pushback) with { Rules = [.. RulesFor(_pushback), lights] }) with { TimeOfDay = TimeOfDay.Day };
        var ex = await Fails(() => Draft(_instructor, dayInput));
        Assert.Contains(ex.Details, d => d.Message.Contains("ban đêm, mưa hoặc sương mù"));
        // ban đêm: được
        var night = await Draft(_instructor, Input("Ban đêm có đèn", Stage(_pushback) with { Rules = [.. RulesFor(_pushback), lights] }));
        Assert.Contains(night.LatestVersion.Stages[0].Rules, r => r.MistakeType == "LIGHTS");

        var timeout = Rule("EMERGENCY_TIMEOUT", 20);
        ex = await Fails(() => Draft(_instructor, Input("Xử lý sự cố khi không có sự cố", Stage(_pushback) with { Rules = [.. RulesFor(_pushback), timeout] })));
        Assert.Contains(ex.Details, d => d.Message.Contains("có sự cố"));
        var withFault = Stage(_pushback, faultCode: "SHEAR_PIN_SHEARED") with { Rules = [.. RulesFor(_pushback), timeout] };
        Assert.Contains((await Draft(_instructor, Input("Có sự cố", withFault))).LatestVersion.Stages[0].Rules, r => r.MistakeType == "EMERGENCY_TIMEOUT");
    }

    [Fact]
    public async Task Thieu_quy_tac_bat_buoc_cua_kich_ban_la_thieu_noi_dung_BE_RULES()
    {
        // S07 bắt buộc TOW_ANGLE: bỏ đi thì lưu nháp được nhưng nộp bị từ chối, nêu đúng quy tắc thiếu
        var stage = Stage(_pushback) with { Rules = [.. RulesFor(_pushback).Where(r => r.MistakeType != "TOW_ANGLE")] };
        var d = await Draft(_instructor, Input("Thiếu góc kéo", stage));
        var ex = await Fails(() => _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null)));
        Assert.Equal(ErrorCodes.ExerciseIncomplete, ex.Code);
        Assert.Contains(ex.Details, x => x.Message.Contains("TOW_ANGLE"));
    }

    [Fact]
    public async Task QA_M1_Gioi_han_toc_do_khong_vuot_muc_tieu_kich_ban()
    {
        // mục tiêu đẩy lùi của kịch bản 3 km/h (vùng của xe cho tới 25): bài 5 km/h phải bị chặn
        _pushback.Objectives.First().Parameters = """{"maxSpeedKmh":3}""";

        var ex = await Fails(() => Draft(_instructor, Input("Nhanh hơn mục tiêu", Stage(_pushback))));

        Assert.Equal("OUT_OF_RANGE", ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "speedLimitKmh" && d.Message.Contains("3 km/h"));
    }

    [Fact]
    public async Task Thoi_gian_ca_bai_khong_nho_hon_tong_thoi_gian_uoc_tinh_cac_giai_doan()
    {
        // Duy 07/12: mỗi giai đoạn = thời gian ước tính của kịch bản; 2 giai đoạn × 9 phút = 18 > 15
        _pushback.EstimatedMinutes = 9;
        var stages = new[] { Stage(_pushback), Stage(_pushback, 2) };

        var ex = await Fails(() => Draft(_instructor, Input("Hai giai đoạn", stages)));

        Assert.Equal("OUT_OF_RANGE", ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "timeLimitMin" && d.Message.Contains("18 phút"));
        var ok = await Draft(_instructor, Input("Hai giai đoạn đủ giờ", stages) with { TimeLimitMin = 18 });
        Assert.Equal(18, ok.LatestVersion.TimeLimitMin);
    }

    [Fact]
    public async Task QA_M2_Tuyen_va_diem_xuat_phat_phai_cua_kich_ban()
    {
        _pushback.Objectives.First().Parameters = """{"routeCode":"PB-02","startPointCode":"STAND-21-NOSE"}""";

        var ex = await Fails(() => Draft(_instructor, Input("Tuyến lạ", Stage(_pushback))));

        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "stages[0].routeCode" && d.Message.Contains("PB-02"));
        Assert.Contains(ex.Details, d => d.Field == "stages[0].startPointCode");
    }

    [Fact]
    public async Task QA_M2_Tuyen_dung_cua_kich_ban_thi_luu_duoc()
    {
        _pushback.Objectives.First().Parameters = """{"routeCode":"PB-01","startPointCode":"STAND-20-NOSE","maxSpeedKmh":5}""";

        var d = await Draft(_instructor, Input("Tuyến đúng", Stage(_pushback)));

        Assert.Equal("PB-01", d.LatestVersion.Stages[0].RouteCode);
    }

    [Fact]
    public async Task EM04_Diem_tru_ngoai_khoang_score_rules_MSG64()
    {
        // OVERSPEED: 5 – 30
        var stage = Stage(_pushback) with { Rules = [Rule(penalty: 40), CriticalCollision()] };
        var ex = await Fails(() => Draft(_instructor, Input("Phạt quá tay", stage)));
        Assert.Equal("OUT_OF_RANGE", ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "stages[0].rules[0].penalty");
    }

    [Fact]
    public async Task EM05_Va_cham_tau_bay_khong_ha_muc_duoc_BR16()
    {
        // client gửi Nặng cho va chạm tàu bay: máy chủ bỏ qua, lưu Nguy hiểm (mức độ suy từ điểm trừ + cờ critical, Duy 25/11)
        var stage = Stage(_pushback) with
        {
            Rules = [Rule(), CriticalCollision() with { Severity = Severity.Major }],
        };
        var saved = await Draft(_instructor, Input("Hạ mức va chạm", stage));
        Assert.Equal(Severity.Critical, saved.LatestVersion.Stages[0].Rules[1].Severity);
    }

    [Theory]
    [InlineData(5, Severity.Minor)]
    [InlineData(6, Severity.Major)]
    [InlineData(10, Severity.Major)]
    [InlineData(11, Severity.Severe)]
    [InlineData(30, Severity.Severe)]
    public async Task Muc_do_suy_tu_diem_tru_khong_theo_client_BE_SEVERITY(int penalty, Severity expected)
    {
        var stage = Stage(_pushback) with { Rules = [Rule(penalty: penalty, severity: Severity.Critical), CriticalCollision()] };
        var saved = await Draft(_instructor, Input($"Thang mức độ {penalty}", stage));
        Assert.Equal(expected, saved.LatestVersion.Stages[0].Rules[0].Severity);
    }

    [Fact]
    public void Thang_muc_do_nghiem_trong_tu_31_nguy_hiem_theo_co_critical()
    {
        Assert.Equal(Severity.Minor, SeverityScale.Of(0, false));
        Assert.Equal(Severity.Serious, SeverityScale.Of(31, false));
        Assert.Equal(Severity.Serious, SeverityScale.Of(100, false)); // Nghiêm trọng 100 điểm vẫn không đánh rớt
        Assert.Equal(Severity.Critical, SeverityScale.Of(100, true));
    }

    [Fact]
    public async Task Thoi_gian_nguong_dat_ngoai_khoang_va_ten_trung()
    {
        var outOfRange = await Fails(() => Draft(_instructor, Input() with { PassThreshold = 40, TimeLimitMin = 121 }));
        Assert.Contains(outOfRange.Details, d => d.Field == "passThreshold");

        await Draft(_instructor);
        var duplicate = await Fails(() => Draft(_other, Input("ĐẨY LÙI A320 BAN ĐÊM")));
        Assert.Equal(ErrorCodes.Duplicate, duplicate.Code);
    }

    // ───────────────────────────── nộp (3.6.3) — EXV-01, TC-ST-01, BR-23

    [Fact]
    public async Task EXV01_Instructor_nop_bai_du_thanh_PENDING_TC_ST_01()
    {
        var d = await Draft(_instructor);
        var s = await _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest("Nhờ duyệt"));

        Assert.Equal(VersionStatus.Pending, s.Status);
        Assert.NotNull(s.SubmittedAt);
        Assert.Contains(_store.Audit, a => a.Action == "EXERCISE_SUBMITTED");
    }

    [Fact]
    public async Task EXV01_Training_Manager_nop_cung_cho_Training_Manager_khac_duyet()
    {
        var d = await Draft(_manager);
        var s = await _sut.SubmitAsync(_manager.Id, d.LatestVersion.Id, new SubmitRequest(null));
        Assert.Equal(VersionStatus.Pending, s.Status);

        // Duy 06/12: không tự duyệt bài của mình; Training Manager khác duyệt mới READY
        var self = await Fails(() => _sut.ReviewAsync(_manager.Id, d.LatestVersion.Id, new ReviewDecisionRequest(ReviewDecision.Approve, null)));
        Assert.Equal(ErrorCodes.Forbidden, self.Code);
        Assert.Empty((await _sut.ListPendingAsync(_manager.Id, 1, 20)).Items);
        Assert.Single((await _sut.ListPendingAsync(_manager2.Id, 1, 20)).Items);

        var ok = await _sut.ReviewAsync(_manager2.Id, d.LatestVersion.Id, new ReviewDecisionRequest(ReviewDecision.Approve, null));
        Assert.Equal(VersionStatus.Ready, ok.Status);
        Assert.Equal(d.LatestVersion.Id, _store.Exercises.Single().CurrentVersionId);
    }

    [Fact]
    public async Task Chi_tac_gia_nop_bai()
    {
        var d = await Draft(_instructor);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.SubmitAsync(_manager.Id, d.LatestVersion.Id, new SubmitRequest(null)))).Code);
    }

    [Fact]
    public async Task EXV01_Nop_bai_thieu_bi_tu_choi_MSG49_va_van_DRAFT_TC_F08_01()
    {
        var stage = Stage(_pushback) with { CompletionConditions = [], RequiredStepOrders = [], StartPointCode = null };
        var d = await Draft(_instructor, Input("Bài thiếu", stage) with { LearningObjective = " " });

        var ex = await Fails(() => _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null)));
        Assert.Equal("EXERCISE_INCOMPLETE", ex.Code);
        Assert.Contains(ex.Details, x => x.Field == "learningObjective");
        Assert.Contains(ex.Details, x => x.Field == "stages[0].completionConditions");
        Assert.Contains(ex.Details, x => x.Field == "stages[0].requiredStepOrders");
        Assert.Contains(ex.Details, x => x.Field == "stages[0].startPointCode");
        Assert.Equal(VersionStatus.Draft, Version(d.LatestVersion.Id).Status);

        // validate trả cùng danh sách mà không đổi trạng thái
        var check = await _sut.ValidateAsync(_instructor.Id, d.LatestVersion.Id);
        Assert.False(check.Valid);
        Assert.Equal(ex.Details.Count, check.Problems.Count);
    }

    [Fact]
    public async Task EXV01_Thieu_quy_tac_va_cham_tau_bay_la_thieu_noi_dung_BR16()
    {
        var d = await Draft(_instructor, Input("Không có va chạm", Stage(_pushback) with { Rules = [Rule()] }));
        var ex = await Fails(() => _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null)));
        Assert.Contains(ex.Details, x => x.Field == "stages[0].rules");
    }

    [Fact]
    public async Task EXV01_Nop_lai_ban_PENDING_va_nguoi_khac_nop_bi_tu_choi()
    {
        var d = await Draft(_instructor);
        var other = await Fails(() => _sut.SubmitAsync(_other.Id, d.LatestVersion.Id, new SubmitRequest(null)));
        Assert.Equal(ErrorCodes.Forbidden, other.Code);

        await _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null));
        var again = await Fails(() => _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null)));
        Assert.Equal(ErrorCodes.InvalidState, again.Code);
    }

    // ───────────────────────────── duyệt (3.6.4) — EXV-02, TC-ST-02, TC-ST-03, BR-34

    [Fact]
    public async Task EXV02_Duyet_PENDING_thanh_READY_ghi_nguoi_duyet_TC_ST_02()
    {
        var d = await Draft(_instructor);
        await _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null));
        var s = await _sut.ReviewAsync(_manager.Id, d.LatestVersion.Id, new ReviewDecisionRequest(ReviewDecision.Approve, null));

        Assert.Equal(VersionStatus.Ready, s.Status);
        Assert.Equal("manager", s.ReviewedBy);
        Assert.NotNull(s.ReviewedAt);
        Assert.Equal(d.LatestVersion.Id, _store.Exercises.Single().CurrentVersionId); // BR-20: bản hiện hành cho giao bài mới
        Assert.Contains(_store.Audit, a => a.Action == "EXERCISE_REVIEWED");
    }

    [Fact]
    public async Task EXV02_Tra_lai_co_ly_do_thanh_RETURNED_TC_ST_03()
    {
        var d = await Draft(_instructor);
        await _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null));
        var s = await _sut.ReviewAsync(_manager.Id, d.LatestVersion.Id, new ReviewDecisionRequest(ReviewDecision.Return, "Thiếu bước kiểm tra chốt an toàn"));

        Assert.Equal(VersionStatus.Returned, s.Status);
        Assert.Equal("Thiếu bước kiểm tra chốt an toàn", s.ReturnReason);

        // Sửa bản RETURNED → phiên bản DRAFT kế tiếp
        var next = await _sut.SaveDraftAsync(_instructor.Id, d.Id, Input());
        Assert.Equal(2, next.VersionNumber);
        Assert.Equal(VersionStatus.Draft, next.Status);
        Assert.Equal(VersionStatus.Returned, Version(d.LatestVersion.Id).Status);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Sai bước")]      // 8 ký tự
    [InlineData("123456789")]     // 9 ký tự
    public async Task EXV02_Tra_lai_thieu_ly_do_hoac_duoi_10_ky_tu_MSG51(string? reason)
    {
        var d = await Draft(_instructor);
        await _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null));

        var ex = await Fails(() => _sut.ReviewAsync(_manager.Id, d.LatestVersion.Id, new ReviewDecisionRequest(ReviewDecision.Return, reason)));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, x => x.Field == "reason");
        Assert.Equal(VersionStatus.Pending, Version(d.LatestVersion.Id).Status);
    }

    [Fact]
    public async Task EXV02_Duyet_ban_DRAFT_va_quyet_dinh_lan_hai_bi_tu_choi_TC_F08_02()
    {
        var d = await Draft(_instructor);
        var draft = await Fails(() => _sut.ReviewAsync(_manager.Id, d.LatestVersion.Id, new ReviewDecisionRequest(ReviewDecision.Approve, null)));
        Assert.Equal(ErrorCodes.InvalidState, draft.Code);

        await _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null));
        await _sut.ReviewAsync(_manager.Id, d.LatestVersion.Id, new ReviewDecisionRequest(ReviewDecision.Approve, null));
        var twice = await Fails(() => _sut.ReviewAsync(_manager.Id, d.LatestVersion.Id, new ReviewDecisionRequest(ReviewDecision.Return, "Đổi ý sau khi duyệt")));
        Assert.Equal(ErrorCodes.InvalidState, twice.Code); // mỗi phiên bản chỉ quyết định một lần
    }

    [Fact]
    public async Task EXV02_Instructor_khong_duyet_duoc_TC_F08_03()
    {
        var d = await Draft(_other);
        await _sut.SubmitAsync(_other.Id, d.LatestVersion.Id, new SubmitRequest(null));
        var ex = await Fails(() => _sut.ReviewAsync(_instructor.Id, d.LatestVersion.Id, new ReviewDecisionRequest(ReviewDecision.Approve, null)));
        Assert.Equal(ErrorCodes.Forbidden, ex.Code);
    }

    [Fact]
    public async Task Hang_cho_duyet_chi_PENDING_cu_nhat_truoc()
    {
        var a = await Draft(_instructor, Input("Bài A"));
        var b = await Draft(_other, Input("Bài B"));
        await Draft(_instructor, Input("Bài C"));
        await _sut.SubmitAsync(_instructor.Id, a.LatestVersion.Id, new SubmitRequest(null));
        await _sut.SubmitAsync(_other.Id, b.LatestVersion.Id, new SubmitRequest(null));

        var queue = await _sut.ListPendingAsync(_manager.Id, 1, 20);
        Assert.Equal(2, queue.Total);
        Assert.Equal(["Bài A", "Bài B"], queue.Items.Select(i => i.ExerciseName));
    }

    [Fact]
    public async Task Hang_cho_duyet_tim_theo_ten_va_loc_theo_xe()
    {
        var a = await Draft(_instructor, Input("Đẩy lùi đêm"));
        var b = await Draft(_other, Input("Kéo dolly", Stage(_f4d)));
        await _sut.SubmitAsync(_instructor.Id, a.LatestVersion.Id, new SubmitRequest(null));
        await _sut.SubmitAsync(_other.Id, b.LatestVersion.Id, new SubmitRequest(null));

        Assert.Equal(["Kéo dolly"], (await _sut.ListPendingAsync(_manager.Id, 1, 20, search: "dolly")).Items.Select(i => i.ExerciseName));
        Assert.Equal(["Đẩy lùi đêm"], (await _sut.ListPendingAsync(_manager.Id, 1, 20, vehicleId: ReferenceData.F16dId)).Items.Select(i => i.ExerciseName));
        Assert.Empty((await _sut.ListPendingAsync(_manager.Id, 1, 20, search: "dolly", vehicleId: ReferenceData.F16dId)).Items);
    }

    [Fact]
    public async Task Hang_cho_duyet_xep_moi_nhat_truoc_khi_yeu_cau()
    {
        var a = await Draft(_instructor, Input("Bài A"));
        var b = await Draft(_other, Input("Bài B"));
        await _sut.SubmitAsync(_instructor.Id, a.LatestVersion.Id, new SubmitRequest(null));
        await _sut.SubmitAsync(_other.Id, b.LatestVersion.Id, new SubmitRequest(null));

        var queue = await _sut.ListPendingAsync(_manager.Id, 1, 20, newestFirst: true);
        Assert.Equal(["Bài B", "Bài A"], queue.Items.Select(i => i.ExerciseName));
    }

    // ───────────────────────────── publish, withdraw, retire — EXV-03, TC-ST-04 … 06, UC-49

    [Fact]
    public async Task EXV03_Publish_READY_thanh_PUBLISHED_withdraw_ve_READY_TC_ST_04_05()
    {
        var id = await Ready(_manager);
        Assert.Equal(VersionStatus.Published, (await _sut.PublishAsync(_manager.Id, id)).Status);
        Assert.Equal(VersionStatus.Ready, (await _sut.WithdrawAsync(_manager.Id, id)).Status);
        Assert.Contains(_store.Audit, a => a.Action == "EXERCISE_PUBLISHED");
        Assert.Contains(_store.Audit, a => a.Action == "EXERCISE_WITHDRAWN");
    }

    [Fact]
    public async Task Chi_tac_gia_dang_rut_ngung_dung_bai()
    {
        var id = await Ready(_manager);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.PublishAsync(_manager2.Id, id))).Code);
        await _sut.PublishAsync(_manager.Id, id);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.WithdrawAsync(_manager2.Id, id))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.RetireAsync(_manager2.Id, id, new RetireRequest(null)))).Code);

        var ofInstructor = await Ready(_instructor, "Bài giảng viên");   // bài của giảng viên: chỉ giao lớp, không đăng thư viện
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.PublishAsync(_manager.Id, ofInstructor))).Code);
    }

    [Fact]
    public async Task EXV03_Publish_ban_PENDING_withdraw_ban_READY_Instructor_publish_bi_tu_choi()
    {
        var d = await Draft(_manager);
        await _sut.SubmitAsync(_manager.Id, d.LatestVersion.Id, new SubmitRequest(null));
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _sut.PublishAsync(_manager.Id, d.LatestVersion.Id))).Code);

        var id = await Ready(_manager, "Bài READY khác");
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _sut.WithdrawAsync(_manager.Id, id))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.PublishAsync(_instructor.Id, id))).Code);
    }

    [Fact]
    public async Task EXV03_Retire_dong_bai_giao_dang_mo_TC_ST_06()
    {
        var id = await Ready(_manager);
        await _sut.PublishAsync(_manager.Id, id);
        var open = new ClassExercise { ClassId = Guid.CreateVersion7(), VersionId = id, AssignedById = _instructor.Id };
        var cancelled = new ClassExercise { ClassId = Guid.CreateVersion7(), VersionId = id, AssignedById = _instructor.Id, Status = ClassExerciseStatus.Cancelled };
        _store.ClassExercises.AddRange([open, cancelled]);

        var s = await _sut.RetireAsync(_manager.Id, id, new RetireRequest("Thay bằng bài mới"));

        Assert.Equal(VersionStatus.Retired, s.Status);
        Assert.NotNull(s.RetiredAt);
        Assert.Equal(ClassExerciseStatus.Closed, open.Status);
        Assert.Equal(ClassExerciseStatus.Cancelled, cancelled.Status);
        Assert.Contains(_store.Audit, a => a.Action == "EXERCISE_RETIRED");
    }

    [Fact]
    public async Task Retire_ban_DRAFT_bi_tu_choi()
    {
        var d = await Draft(_manager);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _sut.RetireAsync(_manager.Id, d.LatestVersion.Id, new RetireRequest(null)))).Code);
    }

    [Fact]
    public async Task QA_M3_Publish_ban_moi_rut_ban_cu_chi_publish_ban_hien_hanh_khong_lui_ve_ban_cu()
    {
        var v1 = await Ready(_manager);
        await _sut.PublishAsync(_manager.Id, v1);
        var exerciseId = Version(v1).ExerciseId;
        var v2 = (await _sut.SaveDraftAsync(_manager.Id, exerciseId, Input() with { TimeLimitMin = 20 })).Id;
        await _sut.SubmitAsync(_manager.Id, v2, new SubmitRequest(null));
        await _sut.ReviewAsync(_manager2.Id, v2, new ReviewDecisionRequest(ReviewDecision.Approve, null)); // READY, thành bản hiện hành

        await _sut.PublishAsync(_manager.Id, v2);

        Assert.Equal(VersionStatus.Published, Version(v2).Status);
        Assert.Equal(VersionStatus.Ready, Version(v1).Status);              // chỉ một bản cho luyện tập
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _sut.PublishAsync(_manager.Id, v1))).Code);

        await _sut.RetireAsync(_manager.Id, v2, new RetireRequest(null));

        Assert.Null(ExerciseService.CurrentApproved(_store.Exercises.Single(e => e.Id == exerciseId))); // không sống lại v1
    }

    [Fact]
    public async Task EXV03_Sua_bai_READY_tao_DRAFT_moi_ban_cu_giu_nguyen_BR20()
    {
        var id = await Ready(_instructor);
        var exerciseId = Version(id).ExerciseId;

        var next = await _sut.SaveDraftAsync(_instructor.Id, exerciseId, Input() with { TimeLimitMin = 20 });

        Assert.Equal(2, next.VersionNumber);
        Assert.Equal(VersionStatus.Draft, next.Status);
        Assert.Equal(VersionStatus.Ready, Version(id).Status);
        Assert.Equal(15, Version(id).TimeLimitMin);                         // bản đã duyệt không đổi
        Assert.Equal(id, _store.Exercises.Single().CurrentVersionId);       // vẫn giao được tới khi bản mới duyệt
    }

    [Fact]
    public async Task Luu_de_ban_DRAFT_can_rowVersion_dung_va_ban_PENDING_khong_sua_duoc()
    {
        var d = await Draft(_instructor);
        var saved = await _sut.SaveDraftAsync(_instructor.Id, d.Id, Input() with { TimeLimitMin = 25, RowVersion = d.LatestVersion.RowVersion });
        Assert.Equal(1, saved.VersionNumber);
        Assert.Equal(25, saved.TimeLimitMin);

        var stale = await Fails(() => _sut.SaveDraftAsync(_instructor.Id, d.Id, Input() with { RowVersion = "999" }));
        Assert.Equal(ErrorCodes.ConcurrentEdit, stale.Code);

        await _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null));
        var pending = await Fails(() => _sut.SaveDraftAsync(_instructor.Id, d.Id, Input()));
        Assert.Equal(ErrorCodes.InvalidState, pending.Code);
    }

    // ───────────────────────────── quyền (BR-12, BR-39)

    [Fact]
    public async Task Chi_tac_gia_sua_bai_Training_Manager_khong_thay_ban_nhap_nguoi_khac_BR12()
    {
        var d = await Draft(_other);

        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.SaveDraftAsync(_instructor.Id, d.Id, Input()))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.GetAsync(_instructor.Id, d.Id))).Code);
        // Duy 06/12: Training Manager không sửa và không thấy bản nháp của người khác
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.SaveDraftAsync(_manager.Id, d.Id, Input() with { RowVersion = d.LatestVersion.RowVersion }))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.GetAsync(_manager.Id, d.Id))).Code);

        var readyId = await Ready(_other, "Bài đã duyệt");
        var exerciseId = Version(readyId).ExerciseId;
        var seen = await _sut.GetAsync(_manager.Id, exerciseId);   // READY của người khác: xem được, kèm tên tác giả
        Assert.Equal(_other.FullName, seen.LatestVersion.AuthorName);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.SaveDraftAsync(_manager.Id, exerciseId, Input()))).Code);
    }

    [Fact]
    public async Task Duy_1012_Danh_sach_ghi_so_phien_ban_dang_hien_va_ban_da_duyet_hien_hanh()
    {
        var nhap = await Draft(_instructor, Input("Bài chưa duyệt"));
        var v1 = Version(await Ready(_instructor, "Bài có bản mới"));
        await _sut.SaveDraftAsync(_instructor.Id, v1.ExerciseId, Input("Bài có bản mới"));   // v2 DRAFT, v1 vẫn READY

        var items = (await _sut.ListAsync(_instructor.Id, new ListExercisesRequest())).Items;

        var moi = items.Single(x => x.Id == v1.ExerciseId);
        Assert.Equal((VersionStatus.Draft, 2, 1), (moi.Status, moi.VersionNumber, moi.CurrentApprovedVersionNumber));
        var chua = items.Single(x => x.Id == nhap.Id);
        Assert.Equal((1, (int?)null), (chua.VersionNumber, chua.CurrentApprovedVersionNumber));
    }

    [Fact]
    public async Task Danh_sach_Instructor_thay_bai_cua_minh_va_bai_da_dang_cua_nguoi_khac()
    {
        await Draft(_instructor, Input("Bài nháp của tôi"));
        await Draft(_other, Input("Bài nháp người khác"));
        await Ready(_other, "Bài READY giảng viên khác");
        var readyId = await Ready(_manager);   // "Đẩy lùi A320 ban đêm" READY của Training Manager

        // Duy 06/12: giảng viên chỉ thấy bài của mình và bài đã đăng (kèm tên người đăng)
        var mine = await _sut.ListAsync(_instructor.Id, new ListExercisesRequest());
        Assert.Equal(["Bài nháp của tôi"], mine.Items.Select(i => i.Name));
        Assert.Equal(_instructor.FullName, Assert.Single(mine.Items).OwnerName);
        await _sut.PublishAsync(_manager.Id, readyId);
        mine = await _sut.ListAsync(_instructor.Id, new ListExercisesRequest());
        Assert.Equal(["Bài nháp của tôi", "Đẩy lùi A320 ban đêm"], mine.Items.Select(i => i.Name).Order());
        Assert.Equal(_manager.FullName, mine.Items.Single(i => i.Name == "Đẩy lùi A320 ban đêm").OwnerName);
        await _sut.WithdrawAsync(_manager.Id, readyId);

        // Training Manager khác thấy mọi bài trừ bản nháp của người khác
        var all = await _sut.ListAsync(_manager2.Id, new ListExercisesRequest());
        Assert.Equal(["Bài READY giảng viên khác", "Đẩy lùi A320 ban đêm"], all.Items.Select(i => i.Name).Order());
        var ready = await _sut.ListAsync(_manager2.Id, new ListExercisesRequest(Status: VersionStatus.Ready));
        Assert.Equal(2, ready.Total);

        _store.Exercises.Single(e => e.Name == "Đẩy lùi A320 ban đêm").Purpose = ExercisePurpose.Learn;
        var learn = await _sut.ListAsync(_manager2.Id, new ListExercisesRequest(Purpose: ExercisePurpose.Learn));
        Assert.Equal("Đẩy lùi A320 ban đêm", Assert.Single(learn.Items).Name);
        Assert.Equal(1, (await _sut.ListAsync(_manager2.Id, new ListExercisesRequest(Purpose: ExercisePurpose.Custom))).Total);
    }

    [Fact]
    public async Task Bai_dinh_san_chi_doc_nhung_nhan_ban_duoc_BR39()
    {
        var id = await Ready(_manager);
        await _sut.PublishAsync(_manager.Id, id);
        var predefined = _store.Exercises.Single();
        predefined.IsPredefined = true;
        predefined.Purpose = ExercisePurpose.Practice;

        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.SaveDraftAsync(_manager.Id, predefined.Id, Input()))).Code);

        var copy = await _sut.DuplicateAsync(_instructor.Id, predefined.Id, new DuplicateExerciseRequest("Bản sao đẩy lùi của tôi"));
        Assert.Equal(VersionStatus.Draft, copy.LatestVersion.Status);
        Assert.Equal("instructor", copy.OwnerUsername);
        Assert.False(copy.IsPredefined);
        Assert.Equal(ExercisePurpose.Custom, copy.Purpose);
        Assert.Equal(predefined.Versions.Single().Stages.Count, copy.LatestVersion.Stages.Count);
    }

    [Fact]
    public async Task Nhan_ban_bai_chua_duyet_bi_tu_choi()
    {
        var d = await Draft(_instructor);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _sut.DuplicateAsync(_instructor.Id, d.Id, new DuplicateExerciseRequest("Bản sao")))).Code);
    }

    // ───────────────────────────── GĐ2: nhánh + liền mạch giữa các giai đoạn (Duy 28/11)

    [Fact]
    public async Task Nhanh_khong_thuoc_kich_ban_thi_400()
    {
        var couple = WithSteps("S06-F16D-TiepCanNoiCan");
        var ex = await Fails(() => Draft(_instructor, Input("Nhánh sai", Stage(couple) with { Branch = "XOAY" })));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "stages[0].branch" && d.Message.Contains("TIẾN vào (để đẩy lùi)"));

        // kịch bản một cách làm thì không chọn nhánh
        ex = await Fails(() => Draft(_instructor, Input("Nhánh thừa", Stage(_pushback) with { Branch = "TIẾN" })));
        Assert.Contains(ex.Details, d => d.Field == "stages[0].branch" && d.Message.Contains("một cách làm"));
    }

    [Fact]
    public async Task Luu_nhanh_va_tra_canh_bao_lien_mach_khong_chan_nop()
    {
        var couple = WithSteps("S06-F16D-TiepCanNoiCan");
        var d = await Draft(_instructor, Input("Nối lùi rồi đẩy",
            Stage(couple, 1) with { Branch = "LÙI vào (để kéo tiến)" }, Stage(_pushback, 2)));

        Assert.Equal("LÙI vào (để kéo tiến)", d.LatestVersion.Stages[0].Branch);
        Assert.Null(d.LatestVersion.Stages[1].Branch);
        var warn = Assert.Single(d.LatestVersion.Continuity!);
        Assert.False(warn.Matches);
        Assert.Contains(warn.Differences, x => x.StartsWith("Móc kéo", StringComparison.Ordinal));

        var check = await _sut.ValidateAsync(_instructor.Id, d.LatestVersion.Id);
        Assert.True(check.Valid);
        Assert.False(Assert.Single(check.Continuity!).Matches);
        // chỉ cảnh báo: vẫn nộp được
        await _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null));

        var ok = await Draft(_instructor, Input("Nối tiến rồi đẩy", Stage(couple, 1), Stage(_pushback, 2)));
        var match = Assert.Single(ok.LatestVersion.Continuity!);
        Assert.True(match.Matches);
        Assert.Equal("TIẾN vào (để đẩy lùi)", match.FromBranch);
    }

    [Fact]
    public async Task Nhan_ban_giu_nhanh_cua_giai_doan()
    {
        var couple = WithSteps("S06-F16D-TiepCanNoiCan");
        var d = await Draft(_instructor, Input("Nối lùi", Stage(couple) with { Branch = "LÙI vào (để kéo tiến)" }));
        await _sut.SubmitAsync(_instructor.Id, d.LatestVersion.Id, new SubmitRequest(null));
        await _sut.ReviewAsync(_manager.Id, d.LatestVersion.Id, new ReviewDecisionRequest(ReviewDecision.Approve, null));

        var copy = await _sut.DuplicateAsync(_instructor.Id, d.Id, new DuplicateExerciseRequest("Nối lùi — bản sao"));
        Assert.Equal("LÙI vào (để kéo tiến)", copy.LatestVersion.Stages[0].Branch);
    }
}
