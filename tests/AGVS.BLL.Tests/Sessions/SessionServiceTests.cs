using AGVS.BLL.Common;
using AGVS.BLL.Modules.Sessions;
using AGVS.BLL.Modules.Sessions.Dtos;
using AGVS.BLL.Modules.Sessions.Validators;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests.Sessions;

// Viết trước (#82), cài đặt ở #41. Test case Report 5: SES-01 … SES-03 (Unit Test), TC-ST-09 … TC-ST-15 (SDD Table 21),
// TC-F06-01 … 03, TC-NFR-11, TC-NFR-26. Luật: BR-17, BR-18, BR-18a, BR-27, BR-29, BR-30, BR-32, BR-39, BR-41; MSG-47.
public class SessionServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 10, 8, 0, 0, TimeSpan.Zero);

    private readonly InMemoryStore _store = new InMemoryStore().WithReferenceData();
    private readonly ManualClock _clock = new(Now);
    private readonly SessionService _sut;
    private readonly User _t1 = new() { Username = "trainee01", FullName = "Nguyễn Văn An", Role = UserRole.Trainee, PasswordHash = "x" };
    private readonly User _t2 = new() { Username = "trainee02", FullName = "Lê Thị Bảo", Role = UserRole.Trainee, PasswordHash = "x" };
    private readonly User _ins = new() { Username = "instructor", FullName = "Trần Thị Bình", Role = UserRole.Instructor, PasswordHash = "x" };
    private readonly User _ins2 = new() { Username = "instructor2", FullName = "Phạm Văn Cường", Role = UserRole.Instructor, PasswordHash = "x" };
    private readonly User _mgr = new() { Username = "manager", FullName = "Lê Văn Quản", Role = UserRole.TrainingManager, PasswordHash = "x" };
    private readonly Scenario _scenario;

    public SessionServiceTests()
    {
        _store.Users.AddRange([_t1, _t2, _ins, _ins2, _mgr]);
        _scenario = _store.Scenarios.Single(s => s.Code == "S07-F16D-PushbackA320");
        var objective = new ScenarioObjective { ScenarioId = _scenario.Id, ObjectiveOrder = 1, ObjectiveType = "COMPLETE_STEPS" };
        objective.Steps.Add(new ScenarioStep { StepOrder = 1, Instruction = "Bật đèn xoay", CheckKey = "BEACON_ON" });
        objective.Steps.Add(new ScenarioStep { StepOrder = 2, Instruction = "Đẩy lùi", CheckKey = "PUSH" });
        _scenario.Objectives.Add(objective);
        _sut = new SessionService(_store, _store, _store, _store, _store, _store,
            new StartSessionRequestValidator(), new SessionRecordValidator(), _clock);
    }

    private static async Task<AppException> Fails(Func<Task> act) => await Assert.ThrowsAsync<AppException>(act);

    // ───────────────────────────── dữ liệu mẫu

    private ScoreRule Key(string key) => _store.ScoreRules.Single(r => r.RuleKey == key);

    private EvaluationRule Rule(short order, string key, short penalty, Severity severity) => new()
    {
        Id = Guid.CreateVersion7(),
        RuleOrder = order,
        Kind = RuleKind.Mistake,
        ScoreRuleId = Key(key).Id,
        TriggerEvent = key,
        DetectionMethod = "THRESHOLD",
        Severity = severity,
        Penalty = penalty,
        FeedbackMessage = key,
        Source = "prototype value",
    };

    /// <summary>Quy tắc mỗi stage (chỉ số ruleIndex): 0 OVERSPEED 10 · 1 STOP_POSITION 20 · 2 COLLISION_CRITICAL 100 · 3 COLLISION 5 CRITICAL.</summary>
    private ExerciseVersion Version(
        string name = "Đẩy lùi A320", VersionStatus status = VersionStatus.Published, ExercisePurpose purpose = ExercisePurpose.Practice,
        int stages = 1, short passThreshold = 80, User? owner = null)
    {
        var ex = new Exercise
        {
            OwnerId = (owner ?? _mgr).Id,
            Owner = owner ?? _mgr,
            Code = $"EX-{_store.Exercises.Count + 1:D4}",
            Name = name,
            Purpose = purpose,
            IsPredefined = false,
        };
        var v = new ExerciseVersion
        {
            ExerciseId = ex.Id,
            Exercise = ex,
            VersionNumber = 1,
            LearningObjective = "x",
            ReferenceProcedure = "x",
            Status = status,
            PassThreshold = passThreshold,
            TimeLimitMin = 15,
            SpeedLimitKmh = 5,
        };
        for (short n = 1; n <= stages; n++)
        {
            var stage = new ExerciseStage
            {
                VersionId = v.Id,
                Version = v,
                StageNumber = n,
                ScenarioId = _scenario.Id,
                RouteCode = "PB-01",
                StartWeatherPresetId = ReferenceData.ClearPresetId,
                CompletionConditions = """[{"type":"FINAL_POSITION","feedbackWhenMissed":"a"},{"type":"SAFETY_CONDITION","feedbackWhenMissed":"b"}]""",
            };
            stage.Rules.Add(Rule(1, "OVERSPEED", 10, Severity.Major));
            stage.Rules.Add(Rule(2, "STOP_POSITION", 20, Severity.Major));
            stage.Rules.Add(Rule(3, "COLLISION_CRITICAL", 100, Severity.Critical));
            stage.Rules.Add(Rule(4, "COLLISION", 5, Severity.Critical));
            v.Stages.Add(stage);
        }
        ex.Versions.Add(v);
        if (status is VersionStatus.Ready or VersionStatus.Published) ex.CurrentVersionId = v.Id;
        _store.Exercises.Add(ex);
        _store.Versions.Add(v);
        return v;
    }

    private static ViolationRecord V(string mistake, int ruleIndex, Severity clientSeverity = Severity.Minor, int? clientPenalty = 0) =>
        new(10m, null, null, mistake, clientSeverity, ruleIndex, clientPenalty, null, null, null, null, null);

    private static StepProgressRecord Step(int order, StepProgressState state = StepProgressState.DoneInOrder) => new(order, state, 5m);

    private static SessionStageRecord Stage(
        int number, int[]? met = null, ViolationRecord[]? violations = null, StepProgressRecord[]? steps = null, int? provisional = 100) =>
        new(number, null, null, null, null, null, met ?? [0, 1], provisional, steps ?? [], violations ?? []);

    private static SessionRecord Rec(
        Guid sessionId, EnrollmentType mode, ExerciseVersion v, SessionStageRecord[] stages, EndReason end = EndReason.Completed,
        bool offline = false, Guid? assignmentId = null, int? provisional = 100, int telemetryBatches = 0) =>
        new(sessionId, mode, v.Id, assignmentId, Now.AddMinutes(-10), Now.AddMinutes(-2), end, offline, TimeOfDay.Day, ReferenceData.ClearPresetId, null,
            provisional, "1.0.0", telemetryBatches, stages);

    private static StartSessionRequest Start(Guid sessionId, EnrollmentType mode, ExerciseVersion v, Guid? assignmentId = null) =>
        new(sessionId, mode, v.Id, assignmentId, Now.AddMinutes(-1), TimeOfDay.Day, ReferenceData.ClearPresetId, "1.0.0");

    private async Task<SessionResultDto> Submit(User user, ExerciseVersion v, SessionStageRecord[] stages, EndReason end = EndReason.Completed,
        EnrollmentType mode = EnrollmentType.Practice, Guid? assignmentId = null)
    {
        var (result, _) = await _sut.SubmitAsync(user.Id, Rec(Guid.NewGuid(), mode, v, stages, end, assignmentId: assignmentId));
        return result;
    }

    private (TrainingClass Class, ClassExercise Assignment) Assign(ExerciseVersion v, params User[] members)
    {
        var cls = new TrainingClass { Code = "K7Q2M9", Name = "K18", InstructorId = _ins.Id, Instructor = _ins };
        var assignment = new ClassExercise { ClassId = cls.Id, VersionId = v.Id, AssignedById = _ins.Id };
        _store.Classes.Add(cls);
        _store.ClassExercises.Add(assignment);
        foreach (var m in members) _store.Members.Add(new ClassMember { ClassId = cls.Id, UserId = m.Id, AddedById = _ins.Id, JoinedAt = Now.AddDays(-30) });
        return (cls, assignment);
    }

    private ExerciseEnrollment EnrollmentOf(User user, ExerciseVersion v, EnrollmentType type) =>
        _store.Enrollments.Single(e => e.UserId == user.Id && e.VersionId == v.Id && e.EnrollmentType == type);

    // ───────────────────────────── GĐ4: cách vào giai đoạn

    [Fact]
    public async Task Luu_cach_vao_tung_giai_doan_Unity_gui()
    {
        var v = Version(stages: 3);
        var id = Guid.NewGuid();
        await _sut.SubmitAsync(_t1.Id, Rec(id, EnrollmentType.Practice, v,
            [Stage(1), Stage(2) with { Entry = StageEntry.Continued }, Stage(3) with { Entry = StageEntry.AutoTransition }]));

        var stored = _store.Sessions.Single(s => s.Id == id).Stages.OrderBy(s => s.StageNumber).Select(s => s.Entry).ToList();
        Assert.Equal([null, StageEntry.Continued, StageEntry.AutoTransition], stored);
    }

    [Fact]
    public async Task Luu_thoi_gian_bat_dau_va_thoi_luong_tung_giai_doan()
    {
        // Duy 07/12: thời gian từng giai đoạn Unity gửi để Web so với thời gian ước tính
        var v = Version(stages: 2);
        var id = Guid.NewGuid();
        await _sut.SubmitAsync(_t1.Id, Rec(id, EnrollmentType.Practice, v,
            [Stage(1) with { StartedAtSec = 0m, DurationSec = 312.5m }, Stage(2) with { StartedAtSec = 320m, DurationSec = 95m }]));

        var stored = _store.Sessions.Single(s => s.Id == id).Stages.OrderBy(s => s.StageNumber).Select(s => (s.StartedAtSec, s.DurationSec)).ToList();
        Assert.Equal([(0m, 312.5m), (320m, 95m)], stored);
    }

    // ───────────────────────────── chấm điểm (SES-01, BR-17, TC-F06-01, TC-F06-02)

    [Fact]
    public async Task SES01_Diem_stage_la_100_tru_diem_tru_cua_quy_tac_stage_dat_khi_du_dieu_kien_va_khong_loi_nghiem_trong_TC_F06_01()
    {
        var v = Version();

        var passed = await Submit(_t1, v, [Stage(1, violations: [V("OVERSPEED", 0)])]);

        Assert.Equal(90, passed.Score);
        Assert.Equal(SessionOutcome.Passed, passed.Outcome);
        var stage = Assert.Single(passed.Stages);
        Assert.Equal((1, 90, StageOutcome.Passed), (stage.StageNumber, stage.Score, stage.Outcome));
    }

    [Fact]
    public async Task SES01_Diem_duoi_nguong_la_FAILED_diem_bang_nguong_van_dat_TC_F06_02()
    {
        var v = Version();

        var below = await Submit(_t1, v, [Stage(1, violations: [V("OVERSPEED", 0), V("STOP_POSITION", 1)])]); // 100 − 30 = 70
        var equal = await Submit(_t1, v, [Stage(1, violations: [V("STOP_POSITION", 1)])]);                      // 100 − 20 = 80

        Assert.Equal((70, SessionOutcome.Failed), (below.Score, below.Outcome));
        Assert.Equal((80, SessionOutcome.Passed), (equal.Score, equal.Outcome));
        Assert.Equal(StageOutcome.Failed, below.Stages[0].Outcome);
    }

    [Theory]
    [InlineData(90, "OVERSPEED", 0, SessionOutcome.Passed)]        // điểm 90 ≥ ngưỡng 90
    [InlineData(91, "OVERSPEED", 0, SessionOutcome.Failed)]        // 90 < 91
    [InlineData(80, "STOP_POSITION", 1, SessionOutcome.Passed)]    // điểm 80 ≥ ngưỡng 80
    [InlineData(81, "STOP_POSITION", 1, SessionOutcome.Failed)]    // 80 < 81
    public async Task SES01_Nguong_dat_lay_tu_phien_ban_bai(short threshold, string mistake, int ruleIndex, SessionOutcome expected)
    {
        var v = Version(passThreshold: threshold);

        var result = await Submit(_t1, v, [Stage(1, violations: [V(mistake, ruleIndex)])]);

        Assert.Equal(expected, result.Outcome);
    }

    [Fact]
    public async Task SES01_Diem_khong_am_va_diem_bai_la_trung_binh_cac_stage_lam_tron_BR17()
    {
        var floored = await Submit(_t1, Version(), [Stage(1, violations: [.. Enumerable.Repeat(V("STOP_POSITION", 1), 10)])]); // 100 − 200
        Assert.Equal(0, floored.Score);

        var v = Version("Ba stage", stages: 3);
        var avg = await Submit(_t1, v, [
            Stage(1, violations: [V("OVERSPEED", 0)]),       // 90
            Stage(2, violations: [V("OVERSPEED", 0)]),       // 90
            Stage(3, violations: [V("STOP_POSITION", 1)])]); // 80 → trung bình 86,67 → 87

        Assert.Equal([90, 90, 80], avg.Stages.Select(s => s.Score));
        Assert.Equal(87, avg.Score);
        Assert.Equal(SessionOutcome.Passed, avg.Outcome);
    }

    [Fact]
    public async Task Trong_so_giai_doan_diem_bai_la_trung_binh_co_trong_so_hoi_dong_1212()
    {
        // 90 · 70 · 80, trọng số 1 : 2 : 3 → (90 + 140 + 240) / 6 = 78,3 → 78, dưới ngưỡng 80 dù trung bình cộng là 80
        var v = Version("Ba giai đoạn có trọng số", stages: 3);
        foreach (var (stage, w) in v.Stages.OrderBy(st => st.StageNumber).Zip(new short[] { 1, 2, 3 })) stage.Weight = w;

        var result = await Submit(_t1, v, [
            Stage(1, violations: [V("OVERSPEED", 0)]),                         // 90
            Stage(2, violations: [V("STOP_POSITION", 1), V("OVERSPEED", 0)]),  // 70
            Stage(3, violations: [V("STOP_POSITION", 1)])]);                   // 80

        Assert.Equal([90, 70, 80], result.Stages.Select(st => st.Score));
        Assert.Equal((78, SessionOutcome.Failed), (result.Score, result.Outcome));
    }

    [Fact]
    public async Task He_so_nhom_loi_cua_phien_ban_nhan_vao_diem_tru_hoi_dong_1212()
    {
        // An toàn × 1,5: quá tốc độ 10 → 15; đỗ sai (Kỹ năng lái, hệ số 1) giữ 20
        var v = Version();
        v.GroupWeights = """{"SAFETY":1.5}""";

        var result = await Submit(_t1, v, [Stage(1, violations: [V("OVERSPEED", 0), V("STOP_POSITION", 1)])]);

        Assert.Equal(65, result.Stages[0].Score);
        Assert.Equal(65, result.Score);
    }

    [Fact]
    public async Task SES01_Loi_CRITICAL_o_bat_ky_stage_thi_ca_bai_0_diem_FAILED_BR17()
    {
        var v = Version();

        var result = await Submit(_t1, v, [Stage(1, violations: [V("COLLISION", 3)])]); // trừ 5 → stage 95 nhưng quy tắc là CRITICAL

        Assert.Equal(95, result.Stages[0].Score); // điểm giai đoạn vẫn giữ để xem lại
        Assert.Equal((0, SessionOutcome.Failed), (result.Score, result.Outcome));
    }

    [Fact]
    public async Task Diem_bai_Lanh_0812_loi_Nguy_hiem_0_ca_bai_giai_doan_chua_lam_tinh_0_giu_diem_cao_nhat_theo_phien()
    {
        // Lanh 08/12: lần 1 (80, 90, 80) = 83 · lần 2 (80, Nguy hiểm, chưa làm) = 0 · lần 3 (80, 90, 0 do sai nhiều) = 57 ·
        // lần 4 (100, 70, 90) = 87 → điểm cao nhất 87 (của một phiên, không ghép giai đoạn tốt nhất của nhiều phiên)
        var v = Version("Ba giai đoạn", stages: 3);
        var minus20 = V("STOP_POSITION", 1);
        var minus10 = V("OVERSPEED", 0);

        var first = await Submit(_t1, v, [Stage(1, violations: [minus20]), Stage(2, violations: [minus10]), Stage(3, violations: [minus20])]);
        var second = await Submit(_t1, v, [Stage(1, violations: [minus20]), Stage(2, violations: [V("COLLISION_CRITICAL", 2)])],
            EndReason.CriticalMistake);
        var third = await Submit(_t1, v, [
            Stage(1, violations: [minus20]), Stage(2, violations: [minus10]),
            Stage(3, violations: [.. Enumerable.Repeat(minus20, 6)])]);           // 100 − 120 → 0, không phải lỗi Nguy hiểm
        var fourth = await Submit(_t1, v, [Stage(1), Stage(2, violations: [minus10, minus10, minus10]), Stage(3, violations: [minus10])]);

        Assert.Equal((83, SessionOutcome.Passed), (first.Score, first.Outcome));
        Assert.Equal((0, SessionOutcome.Failed), (second.Score, second.Outcome));
        Assert.Equal((57, SessionOutcome.Failed), (third.Score, third.Outcome));
        Assert.Equal((87, SessionOutcome.Passed), (fourth.Score, fourth.Outcome));
        Assert.Equal((short?)87, EnrollmentOf(_t1, v, EnrollmentType.Practice).BestScore);
    }

    [Fact]
    public async Task Giai_doan_chua_lam_tinh_0_diem_vao_trung_binh()
    {
        var v = Version("Hai giai đoạn", stages: 2);

        var result = await Submit(_t1, v, [Stage(1)], EndReason.TimeLimit); // 100 ở giai đoạn 1, hết giờ trước giai đoạn 2

        Assert.Equal((50, SessionOutcome.Failed), (result.Score, result.Outcome));
    }

    [Fact]
    public async Task Luot_hoc_khong_doi_loi_chi_mang_van_tru_theo_diem()
    {
        var v = Version("Bài học", purpose: ExercisePurpose.Learn);

        var result = await Submit(_t1, v, [Stage(1, violations: [V("OVERSPEED", 0, Severity.Critical)])], mode: EnrollmentType.Learn);

        Assert.Equal(SessionOutcome.Completed, result.Outcome);
        Assert.True(result.Score > 0);
    }

    [Fact]
    public async Task SES01_Thieu_dieu_kien_hoan_thanh_hoac_thieu_stage_thi_FAILED()
    {
        var one = await Submit(_t1, Version(), [Stage(1, met: [0])]); // mới đạt 1 / 2 điều kiện
        Assert.Equal((100, SessionOutcome.Failed), (one.Score, one.Outcome));

        var none = await Submit(_t1, Version("Hai stage", stages: 2), [Stage(1)]); // dừng ở stage 1 (hết giờ)
        Assert.Equal(SessionOutcome.Failed, none.Outcome);

        var timeUp = await Submit(_t1, Version("Hết giờ"), [Stage(1, met: [0])], EndReason.TimeLimit);
        Assert.Equal(SessionOutcome.Failed, timeUp.Outcome);
        var crit = await Submit(_t1, Version("Va chạm"), [Stage(1, violations: [V("COLLISION_CRITICAL", 2)])], EndReason.CriticalMistake);
        Assert.Equal((0, SessionOutcome.Failed), (crit.Score, crit.Outcome));
    }

    [Theory]
    [InlineData(EndReason.Left)]
    [InlineData(EndReason.LoggedOut)]
    public async Task ST12_Roi_phien_thanh_ABORTED_0_diem_BR17(EndReason end)
    {
        var v = Version();

        var result = await Submit(_t1, v, [Stage(1, violations: [V("OVERSPEED", 0)])], end);

        Assert.Equal((0, SessionOutcome.Aborted), (result.Score, result.Outcome));
        Assert.Equal(0, result.Enrollment!.BestScore);
        Assert.Equal(1, result.Enrollment.AttemptCount);
    }

    [Fact]
    public async Task NFR26_Diem_client_gui_len_bi_bo_qua_luu_diem_server_tinh_va_muc_do_theo_quy_tac()
    {
        var v = Version();
        var id = Guid.NewGuid();
        // Client khai điểm tạm 100, điểm trừ 0 và mức MINOR cho va chạm tàu bay
        var (result, _) = await _sut.SubmitAsync(_t1.Id, Rec(id, EnrollmentType.Practice, v,
            [Stage(1, violations: [V("COLLISION_CRITICAL", 2, Severity.Minor, 0), V("OVERSPEED", 0, Severity.Minor, 0)], provisional: 100)], provisional: 100));

        Assert.Equal(0, result.Score); // 100 − 100 − 10, sàn 0
        Assert.Equal(SessionOutcome.Failed, result.Outcome);
        var session = _store.Sessions.Single(s => s.Id == id);
        Assert.Equal((short?)0, session.Score);
        var stored = session.Stages.Single().Violations.OrderBy(x => x.MistakeType).ToList();
        Assert.Equal(["COLLISION_CRITICAL", "OVERSPEED"], stored.Select(x => x.MistakeType));
        Assert.Equal([(short)100, (short)10], stored.Select(x => x.Penalty));
        Assert.Equal([Severity.Critical, Severity.Major], stored.Select(x => x.Severity));
    }

    [Fact]
    public async Task Client_bao_loi_nghiem_trong_cho_quy_tac_muc_nang_thi_phien_khong_dat_BE_RULES()
    {
        var v = Version();
        // Unity: đỗ sai vị trí không chỉnh = lỗi chí mạng của bài học, quy tắc STOP_POSITION của stage chỉ mức Nặng
        var (result, _) = await _sut.SubmitAsync(_t1.Id, Rec(Guid.NewGuid(), EnrollmentType.Practice, v,
            [Stage(1, violations: [V("STOP_POSITION", 1, Severity.Critical, 20)], provisional: 80)], provisional: 80));

        Assert.Equal(80, result.Stages[0].Score); // điểm trừ vẫn theo quy tắc
        Assert.Equal((0, SessionOutcome.Failed), (result.Score, result.Outcome)); // mức Nguy hiểm → cả bài 0 điểm (Lanh 08/12)
    }

    [Fact]
    public async Task Ra_ngoai_khu_vuc_hoat_dong_khong_gan_vao_giai_doan_van_tru_het_diem_va_khong_dat()
    {
        var v = Version();
        var id = Guid.NewGuid();
        // Unity ghi OUT_OF_BOUNDS ở mọi bài lái, giai đoạn không có quy tắc này: dùng mặc định score_rules (100, chí mạng)
        var (result, _) = await _sut.SubmitAsync(_t1.Id, Rec(id, EnrollmentType.Practice, v,
            [Stage(1, violations: [V("OUT_OF_BOUNDS", -1, Severity.Critical, 100)], provisional: 0)], provisional: 0));

        Assert.Equal((0, SessionOutcome.Failed), (result.Score, result.Outcome));
        var stored = _store.Sessions.Single(s => s.Id == id).Stages.Single().Violations.Single();
        Assert.Equal(("OUT_OF_BOUNDS", (short)100, Severity.Critical), (stored.MistakeType, stored.Penalty, stored.Severity));
    }

    [Fact]
    public async Task NFR26_Chi_so_quy_tac_sai_thi_dung_quy_tac_theo_loai_loi_loai_loi_la_bi_tu_choi_MSG47()
    {
        var v = Version();

        // ruleIndex = -1 hoặc lệch: dùng quy tắc cùng loại lỗi trong stage
        var result = await Submit(_t1, v, [Stage(1, violations: [V("STOP_POSITION", -1), V("OVERSPEED", 99)])]);
        Assert.Equal(70, result.Score);

        var bad = await Fails(() => _sut.SubmitAsync(_t1.Id, Rec(Guid.NewGuid(), EnrollmentType.Practice, v, [Stage(1, violations: [V("LOI_LA", 0)])])));
        Assert.Equal("SESSION_REJECTED", bad.Code);
        Assert.Equal(AppErrorKind.BusinessRule, bad.Kind);
        Assert.Single(_store.Sessions); // chỉ phiên của lần nộp hợp lệ ở trên, bản ghi bị từ chối không lưu gì
    }

    // ───────────────────────────── lượt học (BR-29, TC-ST-09)

    [Fact]
    public async Task ST09_Luot_hoc_diem_100_tru_diem_tru_mac_dinh_COMPLETED_enrollment_LEARN_hoan_thanh()
    {
        var learn = Version("Học đẩy lùi", purpose: ExercisePurpose.Learn);

        // Điểm trừ mặc định của score_rules: OVERSPEED 10, STOP_POSITION 10 (không dùng điểm của quy tắc bài)
        var result = await Submit(_t1, learn, [Stage(1, met: [], violations: [V("OVERSPEED", -1), V("STOP_POSITION", -1)], steps: [Step(1), Step(2)])],
            mode: EnrollmentType.Learn);

        Assert.Equal((80, SessionOutcome.Completed), (result.Score, result.Outcome));
        Assert.Equal(EnrollmentStatus.Completed, result.Enrollment!.Status);
        Assert.Equal(EnrollmentType.Learn, result.Enrollment.Type);
    }

    [Fact]
    public async Task ST09_Luot_hoc_bo_giua_chung_ABORTED_0_diem_enrollment_chua_hoan_thanh()
    {
        var learn = Version("Học đẩy lùi", purpose: ExercisePurpose.Learn);

        var result = await Submit(_t1, learn, [Stage(1, met: [], steps: [Step(1)])], EndReason.Left, EnrollmentType.Learn);

        Assert.Equal((0, SessionOutcome.Aborted), (result.Score, result.Outcome));
        Assert.Equal(EnrollmentStatus.NotStarted, result.Enrollment!.Status);
        Assert.Equal(1, result.Enrollment.AttemptCount);
    }

    // ───────────────────────────── nộp một transaction, gửi lại không nhân đôi (SES-02, NFR-11, BR-18a)

    [Fact]
    public async Task SES02_Nop_luu_phien_giai_doan_buoc_vi_pham_va_enrollment_cung_luc_BR18a()
    {
        var v = Version();
        var id = Guid.NewGuid();
        var steps = new[] { Step(1), Step(2, StepProgressState.DoneOutOfOrder), Step(9) }; // bước 9 không có trong kịch bản → bỏ qua

        var (result, created) = await _sut.SubmitAsync(_t1.Id, Rec(id, EnrollmentType.Practice, v,
            [Stage(1, violations: [V("OVERSPEED", 0)], steps: steps) with { FaultInjected = "OBSTACLE", FaultTriggeredAtSec = 42.5m }], offline: true));

        Assert.True(created);
        Assert.Equal(1, _store.SaveCount);
        var s = Assert.Single(_store.Sessions);
        Assert.Equal((id, EnrollmentType.Practice, SessionOutcome.Passed, (short)90), (s.Id, s.Mode, s.Outcome, s.Score!.Value));
        Assert.True(s.StartedOffline);
        Assert.Equal("COMPLETED", s.EndReason);
        Assert.Equal(Now.AddMinutes(-2), s.EndedAt);
        var stage = Assert.Single(s.Stages);
        Assert.Equal(("OBSTACLE", (short)90, StageOutcome.Passed), (stage.FaultInjected, stage.Score!.Value, stage.Outcome!.Value));
        var orderOf = _scenario.Objectives.SelectMany(o => o.Steps).ToDictionary(x => x.Id, x => x.StepOrder);
        Assert.Equal([StepState.Completed, StepState.OutOfOrder], stage.Steps.OrderBy(p => orderOf[p.StepId]).Select(p => p.State));
        Assert.Equal(_scenario.Id, stage.ScenarioId);
        Assert.Single(stage.Violations);
        Assert.Equal(result.Enrollment!.EnrollmentId, s.EnrollmentId);
    }

    [Fact]
    public async Task SES02_NFR11_Gui_lai_cung_sessionId_tra_ket_qua_cu_khong_nhan_doi_phien_giai_doan_vi_pham()
    {
        var v = Version();
        var id = Guid.NewGuid();
        var record = Rec(id, EnrollmentType.Practice, v, [Stage(1, violations: [V("OVERSPEED", 0)], steps: [Step(1)])]);

        var (first, created1) = await _sut.SubmitAsync(_t1.Id, record);
        var (second, created2) = await _sut.SubmitAsync(_t1.Id, record with { ProvisionalScore = 12 });

        Assert.True(created1);
        Assert.False(created2);
        Assert.Equal(first.Score, second.Score);
        Assert.Equal(first.Outcome, second.Outcome);
        var stored = Assert.Single(_store.Sessions);
        Assert.Single(stored.Stages);
        Assert.Single(stored.Stages.Single().Violations);
        Assert.Equal(1, EnrollmentOf(_t1, v, EnrollmentType.Practice).AttemptCount); // lượt chỉ tính một lần
    }

    [Fact]
    public async Task SES02_Bat_dau_roi_nop_hoan_tat_dung_dong_phien_dang_chay()
    {
        var v = Version();
        var id = Guid.NewGuid();
        var (started, created) = await _sut.StartAsync(_t1.Id, Start(id, EnrollmentType.Practice, v));
        Assert.True(created);
        Assert.Equal((SessionOutcome.InProgress, EnrollmentType.Practice), (started.Outcome, started.Mode));
        Assert.NotNull(started.EnrollmentId);

        var (result, createdOnSubmit) = await _sut.SubmitAsync(_t1.Id, Rec(id, EnrollmentType.Practice, v, [Stage(1, violations: [V("OVERSPEED", 0)])]));

        Assert.False(createdOnSubmit); // hoàn tất phiên đã đăng ký, không tạo mới
        Assert.Equal(SessionOutcome.Passed, result.Outcome);
        var s = Assert.Single(_store.Sessions);
        Assert.False(s.StartedOffline);
        Assert.Equal(SessionOutcome.Passed, s.Outcome);
        Assert.Equal(started.EnrollmentId, s.EnrollmentId);
    }

    [Fact]
    public async Task Bat_dau_hai_lan_cung_sessionId_khong_tao_trung_phien_nguoi_khac_khong_dung_chung_id()
    {
        var v = Version();
        var id = Guid.NewGuid();
        await _sut.StartAsync(_t1.Id, Start(id, EnrollmentType.Practice, v));

        var (_, again) = await _sut.StartAsync(_t1.Id, Start(id, EnrollmentType.Practice, v));
        Assert.False(again);
        Assert.Single(_store.Sessions);
        Assert.Single(_store.Enrollments);

        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.StartAsync(_t2.Id, Start(id, EnrollmentType.Practice, v)))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.SubmitAsync(_t2.Id, Rec(id, EnrollmentType.Practice, v, [Stage(1)])))).Code);
    }

    [Fact]
    public async Task Ban_ghi_sai_phien_ban_hoac_thoi_gian_nguoc_bi_tu_choi_MSG47()
    {
        var v = Version();
        var other = Version("Bài khác");
        var id = Guid.NewGuid();
        await _sut.StartAsync(_t1.Id, Start(id, EnrollmentType.Practice, v));

        var wrongVersion = await Fails(() => _sut.SubmitAsync(_t1.Id, Rec(id, EnrollmentType.Practice, other, [Stage(1)])));
        Assert.Equal("SESSION_REJECTED", wrongVersion.Code);

        var reversed = Rec(Guid.NewGuid(), EnrollmentType.Practice, v, [Stage(1)]) with { EndedAt = Now.AddMinutes(-30) };
        Assert.Equal("SESSION_REJECTED", (await Fails(() => _sut.SubmitAsync(_t1.Id, reversed))).Code);

        var unknownStage = Rec(Guid.NewGuid(), EnrollmentType.Practice, v, [Stage(1), Stage(7)]);
        Assert.Equal("SESSION_REJECTED", (await Fails(() => _sut.SubmitAsync(_t1.Id, unknownStage))).Code);
        var duplicateStage = Rec(Guid.NewGuid(), EnrollmentType.Practice, Version("Hai stage", stages: 2), [Stage(1), Stage(1)]);
        Assert.Equal("SESSION_REJECTED", (await Fails(() => _sut.SubmitAsync(_t1.Id, duplicateStage))).Code);
        Assert.Equal(ErrorCodes.ValidationFailed, (await Fails(() => _sut.SubmitAsync(_t1.Id, Rec(Guid.NewGuid(), EnrollmentType.Practice, v, [])))).Code);
        Assert.Single(_store.Sessions); // chỉ phiên IN_PROGRESS đã bắt đầu
    }

    // ───────────────────────────── enrollment (TC-ST-13 … 15, BR-27, TC-F06-03)

    [Fact]
    public async Task ST13_ST15_Enrollment_NOT_STARTED_sang_PASSED_NOT_PASSED_roi_NOT_PASSED_sang_PASSED_giu_diem_cao_nhat_TC_F06_03()
    {
        var failing = Version("Bài A");
        var failed = await Submit(_t1, failing, [Stage(1, violations: [V("OVERSPEED", 0), V("STOP_POSITION", 1)])]); // 70
        Assert.Equal((EnrollmentStatus.NotPassed, 1, (int?)70, (DateTimeOffset?)null), (failed.Enrollment!.Status, failed.Enrollment.AttemptCount, failed.Enrollment.BestScore, failed.Enrollment.PassedAt));

        var better = await Submit(_t1, failing, [Stage(1, violations: [V("OVERSPEED", 0)])]); // 90 → đạt
        Assert.Equal((EnrollmentStatus.Passed, 2, (int?)90), (better.Enrollment!.Status, better.Enrollment.AttemptCount, better.Enrollment.BestScore));
        Assert.NotNull(better.Enrollment.PassedAt);

        var worse = await Submit(_t1, failing, [Stage(1, violations: [V("OVERSPEED", 0), V("STOP_POSITION", 1)])]); // 70, không hạ cấp
        Assert.Equal((EnrollmentStatus.Passed, 3, (int?)90), (worse.Enrollment!.Status, worse.Enrollment.AttemptCount, worse.Enrollment.BestScore));
        Assert.Equal(better.Enrollment.PassedAt, worse.Enrollment.PassedAt);
        Assert.Equal(EnrollmentStatus.Passed, EnrollmentOf(_t1, failing, EnrollmentType.Practice).Status);
    }

    [Fact]
    public async Task BR27_Lam_khong_gioi_han_so_lan_moi_lan_la_mot_phien_moi_phien_bi_huy_van_tinh_lan()
    {
        var v = Version();
        for (var i = 0; i < 6; i++) await Submit(_t1, v, [Stage(1, violations: [V("OVERSPEED", 0)])]);
        await Submit(_t1, v, [Stage(1)], EndReason.Left);

        Assert.Equal(7, _store.Sessions.Count);
        var enrollment = EnrollmentOf(_t1, v, EnrollmentType.Practice);
        Assert.Equal(7, enrollment.AttemptCount);
        Assert.Equal((short?)90, enrollment.BestScore);
        Assert.Equal(Now.AddMinutes(-2), enrollment.LastAttemptAt);
    }

    [Fact]
    public async Task Bai_giao_gioi_han_so_luot_lam_du_thi_khong_bat_dau_duoc_nua()
    {
        var v = Version();
        var (_, assignment) = Assign(v, _t1);
        assignment.MaxAttempts = 2;
        await Submit(_t1, v, [Stage(1)], mode: EnrollmentType.Assigned, assignmentId: assignment.Id);
        // còn 1 lượt: bắt đầu được
        var (_, created) = await _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Assigned, v, assignment.Id));
        Assert.True(created);
        await Submit(_t1, v, [Stage(1)], mode: EnrollmentType.Assigned, assignmentId: assignment.Id);

        var ex = await Fails(() => _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Assigned, v, assignment.Id)));
        Assert.Equal(ErrorCodes.AttemptsExhausted, ex.Code);
        Assert.Equal(AppErrorKind.BusinessRule, ex.Kind);
    }

    [Fact]
    public async Task Bai_giao_khong_cho_lam_tre_qua_han_thi_khong_bat_dau_duoc()
    {
        var v = Version();
        var (_, assignment) = Assign(v, _t1);
        assignment.DueAt = Now.AddDays(-1);
        assignment.AllowLate = false;

        var ex = await Fails(() => _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Assigned, v, assignment.Id)));
        Assert.Equal(ErrorCodes.AssignmentOverdue, ex.Code);
    }

    [Fact]
    public async Task BR27_Bai_giao_qua_han_van_nhan_va_danh_dau_tre_TC_F06_03()
    {
        var v = Version();
        var (_, assignment) = Assign(v, _t1);
        assignment.DueAt = Now.AddDays(-1);
        var id = Guid.NewGuid();

        var (started, _) = await _sut.StartAsync(_t1.Id, Start(id, EnrollmentType.Assigned, v, assignment.Id));
        var (result, _) = await _sut.SubmitAsync(_t1.Id, Rec(id, EnrollmentType.Assigned, v, [Stage(1)], assignmentId: assignment.Id));

        Assert.True(started.Late);
        Assert.True(result.Late);
        Assert.Equal(SessionOutcome.Passed, result.Outcome); // quá hạn vẫn nhận và chấm
        Assert.True(result.Enrollment!.Late);
        Assert.True(_store.Sessions.Single().Late);
    }

    [Fact]
    public async Task Bai_giao_dung_han_khong_bi_danh_dau_tre_va_dung_lai_enrollment_cua_bai_giao()
    {
        var v = Version();
        var (_, assignment) = Assign(v, _t1);
        assignment.DueAt = Now.AddDays(3);
        var existing = new ExerciseEnrollment { UserId = _t1.Id, VersionId = v.Id, EnrollmentType = EnrollmentType.Assigned };
        _store.Enrollments.Add(existing);

        var result = await Submit(_t1, v, [Stage(1)], mode: EnrollmentType.Assigned, assignmentId: assignment.Id);

        Assert.False(result.Late);
        Assert.Equal(existing.Id, result.Enrollment!.EnrollmentId); // enrollment tạo lúc giao bài (BR-25) được dùng lại
        Assert.Single(_store.Enrollments);
        Assert.Equal(1, existing.AttemptCount);
        Assert.Equal(assignment.Id, _store.Sessions.Single().ClassExerciseId); // phiên gắn đúng bài giao của lớp (Duy 28/11)
    }

    // ───────────────────────────── quyền theo loại phiên (BR-30, BR-39)

    [Fact]
    public async Task Luyen_tap_chi_voi_bai_PUBLISHED_va_chi_hoc_vien_tao_enrollment_PRACTICE_dung_lai()
    {
        var ready = Version("Chưa publish", VersionStatus.Ready);
        var published = Version("Đã publish");

        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Practice, ready)))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.StartAsync(_ins.Id, Start(Guid.NewGuid(), EnrollmentType.Practice, published)))).Code);

        await _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Practice, published));
        await _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Practice, published));
        Assert.Single(_store.Enrollments);
        Assert.Equal(2, _store.Sessions.Count);
    }

    [Fact]
    public async Task Demo_va_test_run_chi_cho_giang_vien_va_Training_Manager_staff_run_tao_enrollment_rieng_BR30()
    {
        var ready = Version("Bài READY", VersionStatus.Ready, owner: _ins);
        var draft = Version("Bài nháp", VersionStatus.Draft, owner: _ins);

        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Demo, ready)))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.TestRun, draft)))).Code);

        await _sut.StartAsync(_ins2.Id, Start(Guid.NewGuid(), EnrollmentType.Demo, ready)); // bất kỳ bài READY/PUBLISHED
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.StartAsync(_ins2.Id, Start(Guid.NewGuid(), EnrollmentType.Demo, draft)))).Code);
        await _sut.StartAsync(_ins.Id, Start(Guid.NewGuid(), EnrollmentType.TestRun, draft)); // bài nháp của chính mình
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.StartAsync(_ins2.Id, Start(Guid.NewGuid(), EnrollmentType.TestRun, draft)))).Code);
        await _sut.StartAsync(_mgr.Id, Start(Guid.NewGuid(), EnrollmentType.TestRun, draft)); // Training Manager thử mọi bài

        Assert.Equal(["Demo", "TestRun", "TestRun"], _store.Enrollments.Select(e => e.EnrollmentType.ToString()).Order());
    }

    [Fact]
    public async Task Training_Manager_chay_thu_bai_cho_duyet_cua_giang_vien_giang_vien_khac_khong_duoc()
    {
        var pending = Version("Bài chờ duyệt", VersionStatus.Pending, owner: _ins);

        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.StartAsync(_ins2.Id, Start(Guid.NewGuid(), EnrollmentType.TestRun, pending)))).Code);
        await _sut.StartAsync(_mgr.Id, Start(Guid.NewGuid(), EnrollmentType.TestRun, pending));

        var e = Assert.Single(_store.Enrollments);
        Assert.Equal((_mgr.Id, EnrollmentType.TestRun), (e.UserId, e.EnrollmentType));
    }

    [Fact]
    public async Task Bai_giao_can_assignmentId_dung_lop_dung_phien_ban_va_con_mo()
    {
        var v = Version();
        var (_, assignment) = Assign(v, _t1);

        var missing = await Fails(() => _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Assigned, v)));
        Assert.Equal(ErrorCodes.ValidationFailed, missing.Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.StartAsync(_t2.Id, Start(Guid.NewGuid(), EnrollmentType.Assigned, v, assignment.Id)))).Code); // không thuộc lớp
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Assigned, Version("Bài khác"), assignment.Id)))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Assigned, v, Guid.NewGuid())))).Code);

        assignment.Status = ClassExerciseStatus.Cancelled;
        var cancelled = await Fails(() => _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Assigned, v, assignment.Id)));
        Assert.Equal("SESSION_REJECTED", cancelled.Code);
        Assert.Empty(_store.Sessions);
    }

    [Fact]
    public async Task Che_do_hoc_chi_voi_bai_hoc_va_che_do_khac_khong_dung_bai_hoc_MSG47()
    {
        var learn = Version("Học", purpose: ExercisePurpose.Learn);
        var practice = Version("Luyện");

        Assert.Equal("SESSION_REJECTED", (await Fails(() => _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Learn, practice)))).Code);
        Assert.Equal("SESSION_REJECTED", (await Fails(() => _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Practice, learn)))).Code);
        var unknownVersion = new StartSessionRequest(Guid.NewGuid(), EnrollmentType.Practice, Guid.NewGuid(), null, Now, TimeOfDay.Day, null, "1.0.0");
        Assert.Equal("SESSION_REJECTED", (await Fails(() => _sut.StartAsync(_t1.Id, unknownVersion))).Code);
        await _sut.StartAsync(_t1.Id, Start(Guid.NewGuid(), EnrollmentType.Learn, learn));
        Assert.Single(_store.Sessions);
    }

    // ───────────────────────────── heartbeat, quá 10 phút thành ABORTED (SES-03, BR-41, TC-ST-12)

    [Fact]
    public async Task SES03_Heartbeat_cap_nhat_thoi_diem_phien_cua_nguoi_khac_404_phien_da_dong_409()
    {
        var v = Version();
        var id = Guid.NewGuid();
        await _sut.StartAsync(_t1.Id, Start(id, EnrollmentType.Practice, v));
        _clock.Advance(TimeSpan.FromSeconds(30));

        await _sut.HeartbeatAsync(_t1.Id, id, new SessionHeartbeat(Now, 1, 30));

        Assert.Equal(Now.AddSeconds(30), _store.Sessions.Single().LastHeartbeatAt);
        Assert.Equal(30m, _store.Sessions.Single().ElapsedSec); // Duy 07/12: W-12 đang tập hiện "đã làm"
        Assert.Equal(ErrorCodes.NotFound, (await Fails(() => _sut.HeartbeatAsync(_t2.Id, id, new SessionHeartbeat(Now, 1, 30)))).Code);
        Assert.Equal(ErrorCodes.NotFound, (await Fails(() => _sut.HeartbeatAsync(_t1.Id, Guid.NewGuid(), new SessionHeartbeat(Now, 1, 30)))).Code);
        Assert.Equal(ErrorCodes.ValidationFailed, (await Fails(() => _sut.HeartbeatAsync(_t1.Id, id, new SessionHeartbeat(Now, 0, 30)))).Code);

        await _sut.SubmitAsync(_t1.Id, Rec(id, EnrollmentType.Practice, v, [Stage(1)]));
        var closed = await Fails(() => _sut.HeartbeatAsync(_t1.Id, id, new SessionHeartbeat(Now, 1, 30)));
        Assert.Equal(AppErrorKind.Conflict, closed.Kind);
    }

    [Fact]
    public async Task Heartbeat_luu_giai_doan_hien_tai_cho_W12()
    {
        var v = Version(stages: 2);
        var id = Guid.NewGuid();
        await _sut.StartAsync(_t1.Id, Start(id, EnrollmentType.Practice, v));

        await _sut.HeartbeatAsync(_t1.Id, id, new SessionHeartbeat(Now, 2, 300));

        Assert.Equal((short)2, _store.Sessions.Single().CurrentStage);
    }

    [Fact]
    public async Task ST12_Phien_IN_PROGRESS_qua_10_phut_khong_heartbeat_thanh_ABORTED_0_diem_BR41()
    {
        var v = Version();
        var stale = Guid.NewGuid();
        var fresh = Guid.NewGuid();
        var edge = Guid.NewGuid();
        await _sut.StartAsync(_t1.Id, Start(stale, EnrollmentType.Practice, v));
        _clock.Advance(TimeSpan.FromMinutes(1));
        await _sut.StartAsync(_t2.Id, Start(fresh, EnrollmentType.Practice, v));
        await _sut.StartAsync(_ins.Id, Start(edge, EnrollmentType.Demo, Version("Demo", VersionStatus.Ready)));
        _clock.Advance(TimeSpan.FromMinutes(9.5)); // stale: 10,5 phút · fresh và edge: 9,5 phút

        var aborted = await _sut.AbortStaleSessionsAsync();

        Assert.Equal(1, aborted);
        var s = _store.Sessions.Single(x => x.Id == stale);
        Assert.Equal((SessionOutcome.Aborted, (short?)0, "HEARTBEAT_LOST"), (s.Outcome, s.Score, s.EndReason));
        Assert.NotNull(s.EndedAt);
        Assert.Equal(SessionOutcome.InProgress, _store.Sessions.Single(x => x.Id == fresh).Outcome);
        Assert.Equal(SessionOutcome.InProgress, _store.Sessions.Single(x => x.Id == edge).Outcome);
        var enrollment = EnrollmentOf(_t1, v, EnrollmentType.Practice);
        Assert.Equal((1, (short?)0, EnrollmentStatus.NotPassed), (enrollment.AttemptCount, enrollment.BestScore, enrollment.Status));
        Assert.Equal(0, await _sut.AbortStaleSessionsAsync()); // chạy lại không đóng thêm
    }

    [Fact]
    public async Task BR41_Heartbeat_giu_phien_song_va_ban_ghi_nop_sau_thay_ket_qua_ABORTED_BR32()
    {
        var v = Version();
        var id = Guid.NewGuid();
        await _sut.StartAsync(_t1.Id, Start(id, EnrollmentType.Practice, v));
        _clock.Advance(TimeSpan.FromMinutes(9));
        await _sut.HeartbeatAsync(_t1.Id, id, new SessionHeartbeat(_clock.GetUtcNow(), 1, 540));
        _clock.Advance(TimeSpan.FromMinutes(9));
        Assert.Equal(0, await _sut.AbortStaleSessionsAsync()); // 9 phút kể từ heartbeat cuối

        _clock.Advance(TimeSpan.FromMinutes(5));
        Assert.Equal(1, await _sut.AbortStaleSessionsAsync());
        Assert.Equal(SessionOutcome.Aborted, _store.Sessions.Single().Outcome);

        // Bản ghi tải lên sau (mất mạng) thay kết quả ABORTED; lượt không bị tính hai lần
        var (result, created) = await _sut.SubmitAsync(_t1.Id, Rec(id, EnrollmentType.Practice, v, [Stage(1, violations: [V("OVERSPEED", 0)])]));

        Assert.False(created);
        Assert.Equal((SessionOutcome.Passed, 90), (result.Outcome, result.Score));
        var s = Assert.Single(_store.Sessions);
        Assert.Equal((SessionOutcome.Passed, (short?)90, "COMPLETED"), (s.Outcome, s.Score, s.EndReason));
        Assert.Single(s.Stages);
        var enrollment = EnrollmentOf(_t1, v, EnrollmentType.Practice);
        Assert.Equal((1, (short?)90, EnrollmentStatus.Passed), (enrollment.AttemptCount, enrollment.BestScore, enrollment.Status));
    }

    // ───────────────────────────── telemetry (NFR-11, BR-18a)

    private static TelemetryBatch Batch(Guid id, int sequence, int samples = 5) =>
        new(id, sequence, [.. Enumerable.Range(0, samples).Select(i => new TelemetrySampleDto(i * 0.2m, 24.29m, 15.52m, 182.5m, 4.8m))]);

    [Fact]
    public async Task NFR11_Luu_lo_telemetry_gui_lai_cung_sequence_khong_nhan_doi_lo_khac_sequence_duoc_luu()
    {
        var v = Version();
        var id = Guid.NewGuid();
        await _sut.StartAsync(_t1.Id, Start(id, EnrollmentType.Practice, v));

        await _sut.UploadTelemetryAsync(_t1.Id, id, Batch(id, 0));
        await _sut.UploadTelemetryAsync(_t1.Id, id, Batch(id, 0, samples: 3)); // gửi lại: bỏ qua
        await _sut.UploadTelemetryAsync(_t1.Id, id, Batch(id, 1));

        Assert.Equal([0, 1], _store.Telemetry.OrderBy(t => t.Sequence).Select(t => t.Sequence));
        Assert.Equal((short)5, _store.Telemetry.Single(t => t.Sequence == 0).SampleCount);
        Assert.Contains("\"speedKmh\":4.8", _store.Telemetry.First().Samples);
    }

    [Fact]
    public async Task NFR11_Telemetry_den_truoc_hoac_sau_khi_nop_ban_ghi_deu_luu_duoc()
    {
        var v = Version();
        var id = Guid.NewGuid();
        await _sut.StartAsync(_t1.Id, Start(id, EnrollmentType.Practice, v));
        await _sut.UploadTelemetryAsync(_t1.Id, id, Batch(id, 0));
        await _sut.SubmitAsync(_t1.Id, Rec(id, EnrollmentType.Practice, v, [Stage(1)], telemetryBatches: 2));

        await _sut.UploadTelemetryAsync(_t1.Id, id, Batch(id, 1)); // dồn lại sau khi kết thúc

        Assert.Equal(2, _store.Telemetry.Count);
    }

    [Fact]
    public async Task Telemetry_phien_khong_ton_tai_hoac_cua_nguoi_khac_404_qua_1500_mau_hoac_id_lech_400()
    {
        var v = Version();
        var id = Guid.NewGuid();
        await _sut.StartAsync(_t1.Id, Start(id, EnrollmentType.Practice, v));

        Assert.Equal(ErrorCodes.NotFound, (await Fails(() => _sut.UploadTelemetryAsync(_t1.Id, Guid.NewGuid(), Batch(Guid.NewGuid(), 0)))).Code);
        Assert.Equal(ErrorCodes.NotFound, (await Fails(() => _sut.UploadTelemetryAsync(_t2.Id, id, Batch(id, 0)))).Code);
        Assert.Equal(ErrorCodes.ValidationFailed, (await Fails(() => _sut.UploadTelemetryAsync(_t1.Id, id, Batch(id, 0, samples: 1501)))).Code);
        Assert.Equal(ErrorCodes.ValidationFailed, (await Fails(() => _sut.UploadTelemetryAsync(_t1.Id, id, Batch(Guid.NewGuid(), 0)))).Code);
        Assert.Equal(ErrorCodes.ValidationFailed, (await Fails(() => _sut.UploadTelemetryAsync(_t1.Id, id, Batch(id, -1)))).Code);
        Assert.Empty(_store.Telemetry);
    }

    private sealed class ManualClock(DateTimeOffset start) : TimeProvider
    {
        private DateTimeOffset _now = start;
        public override DateTimeOffset GetUtcNow() => _now;
        public void Advance(TimeSpan by) => _now += by;
    }
}
