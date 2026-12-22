using System.Text;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog;
using AGVS.BLL.Modules.Catalog.Validators;
using AGVS.BLL.Modules.Classes;
using AGVS.BLL.Modules.Client;
using AGVS.BLL.Modules.Courses;
using AGVS.BLL.Modules.Results;
using AGVS.BLL.Modules.Results.Dtos;
using AGVS.BLL.Modules.Results.Validators;
using AGVS.BLL.Modules.Sessions.Dtos;
using AGVS.BLL.Modules.Settings;
using AGVS.BLL.Modules.Settings.Validators;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests.Results;

// Viết trước, cài đặt ở BE-10 (#95). Test case Report 5: RE-01, RE-03 … RE-08 (SRS 3.13.1 – 3.13.3); luật BR-11, BR-18, BR-30, BR-39,
// MSG-07, MSG-30, MSG-31, MSG-48. RE-02 (bản ghi chưa tải lên) là việc của Simulation Client, không có ở Backend.
public class ResultServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 17, 8, 0, 0, TimeSpan.Zero);

    private readonly InMemoryStore _store = new InMemoryStore().WithReferenceData();
    private readonly ResultService _sut;
    private readonly User _t1 = Trainee("trainee01", "Nguyễn Văn An");
    private readonly User _t2 = Trainee("trainee02", "Lê Thị Bảo");
    private readonly User _t3 = Trainee("trainee03", "Phạm Thu Cúc");
    private readonly User _ins = new() { Username = "instructor", FullName = "Trần Thị Bình", Role = UserRole.Instructor, PasswordHash = "x" };
    private readonly User _ins2 = new() { Username = "instructor2", FullName = "Phạm Văn Cường", Role = UserRole.Instructor, PasswordHash = "x" };
    private readonly User _mgr = new() { Username = "manager", FullName = "Lê Văn Quản", Role = UserRole.TrainingManager, PasswordHash = "x" };
    private readonly Scenario _pushback;
    private readonly ScenarioStep _step1;
    private readonly ScenarioStep _step2;
    private readonly TrainingClass _classA;
    private readonly TrainingClass _classB;
    private readonly ExerciseVersion _pushVersion;
    private readonly ExerciseVersion _otherVersion;

    public ResultServiceTests()
    {
        _store.Users.AddRange([_t1, _t2, _t3, _ins, _ins2, _mgr]);
        _pushback = _store.Scenarios.Single(s => s.Code == "S07-F16D-PushbackA320");
        var objective = new ScenarioObjective { ScenarioId = _pushback.Id, ObjectiveOrder = 1, ObjectiveType = "COMPLETE_STEPS" };
        _step1 = new ScenarioStep { StepOrder = 1, Instruction = "Bật đèn xoay", CheckKey = "BEACON_ON" };
        _step2 = new ScenarioStep { StepOrder = 2, Instruction = "Đẩy lùi", CheckKey = "PUSH" };
        objective.Steps.Add(_step1);
        objective.Steps.Add(_step2);
        _pushback.Objectives.Add(objective);

        var audit = new AuditTrail(_store, new FixedClock(Now));
        var catalog = new CatalogService(_store, _store, _store, _store, _store, audit, new UpdateVehicleRequestValidator(), new VehicleComponentInputValidator(),
            new UpdateScenarioRequestValidator(), new FixedClock(Now));
        var settings = new SettingsService(_store, _store, _store, _store, audit, new WeatherPresetInputValidator(), new ScoringSettingsValidator(),
            new SpeedLimitSettingsValidator(), new FixedClock(Now));
        var assignments = new AssignmentService(_store, _store, _store, _store, audit, new FixedClock(Now));
        var client = new ClientContentService(catalog, VehicleAuthoringSut.Create(_store), settings, _store, _store, assignments, _store, new FixedClock(Now));
        _sut = new ResultService(_store, _store, client, _store, audit, _store, new CommentSessionRequestValidator(), new FixedClock(Now));

        // Lớp A của _ins: t1, t2. Lớp B của _ins2: t3. Hai bài giao cho lớp A, một bài cho lớp B.
        _classA = Class("K18A01", "Lớp A", _ins, _t1, _t2);
        _classB = Class("K18B01", "Lớp B", _ins2, _t3);
        _pushVersion = Version("Đẩy lùi A320");
        _otherVersion = Version("Kéo tiến A320");
        Assign(_classA, _pushVersion);
        Assign(_classA, _otherVersion);
        Assign(_classB, _pushVersion);
    }

    private static User Trainee(string username, string name) =>
        new() { Username = username, FullName = name, Role = UserRole.Trainee, PasswordHash = "x" };

    private static async Task<AppException> Fails(Func<Task> act) => await Assert.ThrowsAsync<AppException>(act);

    // ───────────────────────────── dữ liệu mẫu

    private TrainingClass Class(string code, string name, User instructor, params User[] members)
    {
        var c = new TrainingClass { Code = code, Name = name, InstructorId = instructor.Id, Instructor = instructor };
        _store.Classes.Add(c);
        foreach (var m in members) _store.Members.Add(new ClassMember { ClassId = c.Id, UserId = m.Id, AddedById = instructor.Id, JoinedAt = Now.AddDays(-20) });
        return c;
    }

    private ExerciseVersion Version(string name, ExercisePurpose purpose = ExercisePurpose.Custom)
    {
        var ex = new Exercise { OwnerId = _mgr.Id, Owner = _mgr, Code = $"EX-{_store.Exercises.Count + 1:D4}", Name = name, Purpose = purpose };
        var v = new ExerciseVersion
        {
            ExerciseId = ex.Id,
            Exercise = ex,
            VersionNumber = 1,
            LearningObjective = "x",
            ReferenceProcedure = "x",
            Status = VersionStatus.Published,
            TimeLimitMin = 15,
            SpeedLimitKmh = 5,
        };
        var stage = new ExerciseStage
        {
            VersionId = v.Id,
            Version = v,
            StageNumber = 1,
            ScenarioId = _pushback.Id,
            RouteCode = "PB-01",
            StartWeatherPresetId = ReferenceData.ClearPresetId,
        };
        stage.Rules.Add(new EvaluationRule
        {
            RuleOrder = 1,
            TriggerEvent = "OVERSPEED",
            DetectionMethod = "THRESHOLD",
            Severity = Severity.Major,
            Penalty = 10,
            FeedbackMessage = "Quá 5 km/h khi đẩy",
            Source = "SRS BR-14",
        });
        v.Stages.Add(stage);
        ex.Versions.Add(v);
        ex.CurrentVersionId = v.Id;
        _store.Exercises.Add(ex);
        _store.Versions.Add(v);
        return v;
    }

    private void Assign(TrainingClass c, ExerciseVersion v) =>
        _store.ClassExercises.Add(new ClassExercise { ClassId = c.Id, VersionId = v.Id, AssignedById = c.InstructorId, DueAt = Now.AddDays(7), CreatedAt = Now.AddDays(-10) });

    private ExerciseEnrollment Enrollment(User u, ExerciseVersion v, EnrollmentType type, EnrollmentStatus status = EnrollmentStatus.NotStarted,
        int attempts = 0, short? best = null, DateTimeOffset? last = null)
    {
        var e = new ExerciseEnrollment
        {
            UserId = u.Id,
            VersionId = v.Id,
            EnrollmentType = type,
            Status = status,
            AttemptCount = attempts,
            BestScore = best,
            LastAttemptAt = last,
        };
        _store.Enrollments.Add(e);
        return e;
    }

    /// <summary>Phiên đã chấm một stage, kèm các lỗi (mistakeType) đã ghi.</summary>
    private TrainingSession Session(ExerciseEnrollment e, DateTimeOffset startedAt, short score, SessionOutcome outcome, params string[] mistakes)
    {
        var s = new TrainingSession
        {
            Id = Guid.CreateVersion7(),
            EnrollmentId = e.Id,
            Mode = e.EnrollmentType,
            StartedAt = startedAt,
            EndedAt = outcome == SessionOutcome.InProgress ? null : startedAt.AddMinutes(10),
            LastHeartbeatAt = startedAt.AddMinutes(1),
            Outcome = outcome,
            Score = outcome == SessionOutcome.InProgress ? null : score,
            ClientVersion = "1.0.0",
            WeatherPresetId = ReferenceData.ClearPresetId,
        };
        var stage = new SessionStage
        {
            SessionId = s.Id,
            StageNumber = 1,
            ScenarioId = _pushback.Id,
            Score = outcome == SessionOutcome.InProgress ? null : score,
            Outcome = outcome == SessionOutcome.InProgress ? null : outcome == SessionOutcome.Passed ? StageOutcome.Passed : StageOutcome.Failed,
        };
        var rule = _store.Versions.Single(v => v.Id == e.VersionId).Stages.Single().Rules.Single();
        foreach (var m in mistakes)
            stage.Violations.Add(new ViolationEvent
            {
                SessionStageId = stage.Id,
                RuleId = m == "OVERSPEED" ? rule.Id : null,
                AtSec = 30m,
                X = 1.5m,
                Z = -2m,
                MistakeType = m,
                Severity = m == "OVERSPEED" ? Severity.Major : Severity.Minor,
                Penalty = m == "OVERSPEED" ? (short)10 : (short)5,
                Detail = """{"SpeedKmh":7.2,"CollisionObject":null}""",
            });
        stage.Steps.Add(new SessionStepProgress { SessionStageId = stage.Id, StepId = _step1.Id, State = StepState.Completed, PerformedAtSec = 4m });
        stage.Steps.Add(new SessionStepProgress { SessionStageId = stage.Id, StepId = _step2.Id, State = StepState.Missing });
        s.Stages.Add(stage);
        _store.Sessions.Add(s);
        return s;
    }

    /// <summary>Bộ dữ liệu chung: t1 đạt bài đẩy lùi (lớp A), t2 chưa đạt, t3 (lớp B) đạt; t1 có thêm lượt luyện tập và lượt học.</summary>
    private (TrainingSession T1Assigned, TrainingSession T3Assigned) Seed()
    {
        var e1 = Enrollment(_t1, _pushVersion, EnrollmentType.Assigned, EnrollmentStatus.Passed, 2, 90, Now.AddDays(-2));
        var s1 = Session(e1, Now.AddDays(-3), 70, SessionOutcome.Failed, "OVERSPEED", "OVERSPEED", "STOP_POSITION");
        Session(e1, Now.AddDays(-2), 90, SessionOutcome.Passed, "OVERSPEED");
        var e2 = Enrollment(_t2, _pushVersion, EnrollmentType.Assigned, EnrollmentStatus.NotPassed, 1, 60, Now.AddDays(-1));
        Session(e2, Now.AddDays(-1), 60, SessionOutcome.Failed, "STOP_POSITION", "TOW_ANGLE");
        var e3 = Enrollment(_t3, _pushVersion, EnrollmentType.Assigned, EnrollmentStatus.Passed, 1, 100, Now.AddDays(-5));
        var s3 = Session(e3, Now.AddDays(-5), 100, SessionOutcome.Passed);
        // Luyện tập và học của t1 cùng phiên bản: không được tính vào kết quả bài giao (BR-30, BR-39)
        var practice = Enrollment(_t1, _pushVersion, EnrollmentType.Practice, EnrollmentStatus.Passed, 3, 100, Now.AddDays(-1));
        Session(practice, Now.AddDays(-1), 100, SessionOutcome.Passed, "COLLISION");
        return (s1, s3);
    }

    // ───────────────────────────── báo cáo khoá học (contract.53, hội đồng 12/12: báo cáo tổng kết cấp khoá học, lớp học)

    private CourseService Courses() =>
        new(_store, _store, _sut, _store, new AuditTrail(_store, new FixedClock(Now)), new CourseInputValidator(), new FixedClock(Now));

    [Fact]
    public async Task Bao_cao_khoa_hoc_tong_hop_tung_lop_va_ca_khoa_giang_vien_chi_thay_lop_minh()
    {
        Seed();
        var course = await Courses().CreateAsync(_mgr.Id, new CourseInput("k18", "Khoá K18", null, null, null, null));
        Assert.Equal("K18", course.Code);
        _classA.CourseId = course.Id;
        _classB.CourseId = course.Id;

        var all = await Courses().ReportAsync(_mgr.Id, course.Id);
        Assert.Equal(2, all.ClassCount);
        Assert.Equal(3, all.TraineeCount);
        Assert.Equal(3, all.AssignmentCount);
        // lớp A: 2 học viên × 2 bài = 4 ô, làm 2 (t1, t2 bài đẩy lùi), đạt 1; lớp B: t3 × 1 bài đạt 100
        var a = all.Classes.Single(c => c.ClassId == _classA.Id);
        Assert.Equal((4, 2, 1, 75m, 0), (a.CellCount, a.AttemptedCount, a.PassedCount, a.AverageScore!.Value, a.TraineesAllPassed));
        var b = all.Classes.Single(c => c.ClassId == _classB.Id);
        Assert.Equal((1, 1, 1, 100m, 1), (b.CellCount, b.AttemptedCount, b.PassedCount, b.AverageScore!.Value, b.TraineesAllPassed));
        Assert.Equal((5, 3, 2), (all.CellCount, all.AttemptedCount, all.PassedCount));
        Assert.Equal(83.3m, all.AverageScore);
        Assert.Equal(1, all.TraineesAllPassed);

        var mine = await Courses().ReportAsync(_ins.Id, course.Id);
        Assert.Equal([_classA.Id], mine.Classes.Select(c => c.ClassId));
        Assert.Equal(2, mine.TraineeCount);

        Assert.Equal(AppErrorKind.Forbidden, (await Fails(() => Courses().ReportAsync(_t1.Id, course.Id))).Kind);
        Assert.Equal(AppErrorKind.NotFound, (await Fails(() => Courses().ReportAsync(_mgr.Id, Guid.NewGuid()))).Kind);
    }

    [Fact]
    public async Task Xuat_bao_cao_khoa_hoc_pdf_csv_giang_vien_chi_lop_minh()
    {
        Seed();
        var course = await Courses().CreateAsync(_mgr.Id, new CourseInput("K18", "Khoá K18", null, new DateOnly(2026, 9, 1), null, null));
        _classA.CourseId = course.Id;
        _classB.CourseId = course.Id;

        var pdf = await Courses().ExportReportAsync(_mgr.Id, course.Id, ResultExportFormat.Pdf);
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(pdf.Content, 0, 4));
        Assert.StartsWith("tong-ket-khoa-k18-", pdf.FileName);

        // CSV: mỗi dòng một học viên × một lớp — lớp A 2 học viên, lớp B 1
        var all = System.Text.Encoding.UTF8.GetString((await Courses().ExportReportAsync(_mgr.Id, course.Id, ResultExportFormat.Csv)).Content)
            .Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(1 + 3, all.Length);
        Assert.Contains(all, l => l.Contains(_classB.Name, StringComparison.Ordinal));

        var mine = System.Text.Encoding.UTF8.GetString((await Courses().ExportReportAsync(_ins.Id, course.Id, ResultExportFormat.Csv)).Content)
            .Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(1 + 2, mine.Length);
        Assert.DoesNotContain(mine, l => l.Contains(_classB.Name, StringComparison.Ordinal));

        Assert.Equal(AppErrorKind.Forbidden, (await Fails(() => Courses().ExportReportAsync(_t1.Id, course.Id, ResultExportFormat.Pdf))).Kind);
    }

    [Fact]
    public async Task Chi_Training_Manager_quan_ly_khoa_hoc_trung_ma_ket_thuc_mo_lai()
    {
        var svc = Courses();
        Assert.Equal(AppErrorKind.Forbidden, (await Fails(() => svc.CreateAsync(_ins.Id, new CourseInput("K19", "Khoá K19", null, null, null, null)))).Kind);
        var k19 = await svc.CreateAsync(_mgr.Id, new CourseInput("K19", "Khoá K19", "Mô tả", new DateOnly(2027, 1, 4), new DateOnly(2027, 3, 26), null));
        Assert.Equal(AppErrorKind.Conflict, (await Fails(() => svc.CreateAsync(_mgr.Id, new CourseInput("k19", "Khác", null, null, null, null)))).Kind);
        Assert.Equal(AppErrorKind.Conflict, (await Fails(() => svc.CreateAsync(_mgr.Id, new CourseInput("K20", "khoá k19", null, null, null, null)))).Kind);
        // ngày kết thúc trước ngày bắt đầu
        Assert.Equal(ErrorCodes.ValidationFailed, (await Fails(() => svc.CreateAsync(_mgr.Id,
            new CourseInput("K20", "Khoá K20", null, new DateOnly(2027, 3, 1), new DateOnly(2027, 2, 1), null)))).Code);

        var ended = await svc.EndAsync(_mgr.Id, k19.Id);
        Assert.Equal(CourseStatus.Ended, ended.Status);
        Assert.Equal(AppErrorKind.BusinessRule, (await Fails(() => svc.EndAsync(_mgr.Id, k19.Id))).Kind);
        Assert.Equal(AppErrorKind.Forbidden, (await Fails(() => svc.ReopenAsync(_ins.Id, k19.Id))).Kind);
        Assert.Equal(CourseStatus.Active, (await svc.ReopenAsync(_mgr.Id, k19.Id)).Status);

        // Khoá chung không đổi mã được (lớp cũ gom vào theo mã này)
        Assert.Equal(AppErrorKind.BusinessRule, (await Fails(() => svc.UpdateAsync(_mgr.Id, ReferenceData.DefaultCourseId,
            new CourseInput("KHAC", "Khoá chung", null, null, null, null)))).Kind);
        var list = await svc.ListAsync(new ListCoursesRequest());
        var chung = list.Single(c => c.Id == ReferenceData.DefaultCourseId);
        Assert.Equal(2, chung.ClassCount); // lớp A, B tạo trong test chưa gán khoá → Khoá chung
        Assert.Equal(3, chung.TraineeCount);
    }

    // ───────────────────────────── tiến độ lớp (contract.51, hội đồng 12/12: giảng viên thấy học viên làm bài nào, tổng bao nhiêu)

    [Fact]
    public async Task Tien_do_lop_hoc_vien_nhan_bai_giao_kem_tong_da_lam_dat_va_tu_luyen()
    {
        Seed();

        var p = await _sut.GetClassProgressAsync(_ins.Id, _classA.Id);

        Assert.Equal("Lớp A", p.ClassName);
        // cột: hai bài giao của lớp A (giao cùng lúc nên tìm theo tên); hàng theo họ tên: Lê Thị Bảo (t2), Nguyễn Văn An (t1)
        Assert.Equal(["Kéo tiến A320", "Đẩy lùi A320"], p.Exercises.Select(e => e.ExerciseName).Order(StringComparer.Ordinal));
        var pushAt = p.Exercises.ToList().FindIndex(e => e.ExerciseName == "Đẩy lùi A320");
        var otherAt = 1 - pushAt;
        Assert.Equal([_t2.Id, _t1.Id], p.Trainees.Select(t => t.TraineeId));
        var t1 = p.Trainees.Single(t => t.TraineeId == _t1.Id);
        Assert.Equal(2, t1.AssignedCount);
        Assert.Equal(1, t1.AttemptedCount);
        Assert.Equal(1, t1.PassedCount);
        Assert.Equal(90m, t1.AverageScore);
        var push = t1.Cells[pushAt];
        Assert.Equal(EnrollmentStatus.Passed, push.Status);
        Assert.Equal(2, push.AttemptCount);
        Assert.Equal(90, push.Score);
        Assert.NotNull(push.BestSessionId);
        Assert.Equal(EnrollmentStatus.NotStarted, t1.Cells[otherAt].Status);
        Assert.Null(t1.Cells[otherAt].Score);
        // lượt luyện tập ngoài lớp chỉ đếm số bài, không vào ô bài giao
        Assert.Equal(1, t1.SelfPracticeCount);
        Assert.Equal(0, t1.SelfLearnCount);
        var t2 = p.Trainees.Single(t => t.TraineeId == _t2.Id);
        Assert.Equal(EnrollmentStatus.NotPassed, t2.Cells[pushAt].Status);
        Assert.Equal(0, t2.PassedCount);
        // tổng theo cột: bài đẩy lùi có 2 học viên làm, 1 đạt, điểm trung bình (90 + 60) / 2
        var col = p.Exercises[pushAt];
        Assert.Equal(2, col.AttemptedCount);
        Assert.Equal(1, col.PassedCount);
        Assert.Equal(75m, col.AverageScore);
        Assert.Equal(0, p.Exercises[otherAt].AttemptedCount);
        Assert.Null(p.Exercises[otherAt].AverageScore);
    }

    // Hội đồng 12/12 (contract.56) + Hoàng 19/12 (contract.66): tổng kết xếp loại theo điểm TB, thời gian xếp riêng, bản tổng kết lớp
    [Fact]
    public async Task Tong_ket_lop_xep_loai_theo_diem_tb_thoi_gian_rieng_va_xuat_file()
    {
        Seed();
        _pushback.EstimatedMinutes = 10; // phiên mẫu làm 10 phút → 100 % thời gian ước tính
        _store.ClassExercises.Single(a => a.ClassId == _classB.Id).Weight = 3;

        var b = await _sut.GetClassProgressAsync(_mgr.Id, _classB.Id);
        var t3 = Assert.Single(b.Trainees);
        Assert.Equal(100m, t3.TimePct);
        // 100 điểm: Giỏi dù làm hết 100 % thời gian — thời gian chỉ ra mức Đúng giờ, không kéo xếp loại xuống
        Assert.Equal(ProficiencyLevel.Excellent, t3.Level);
        Assert.Equal(TimeRating.OnTime, t3.TimeRating);
        Assert.Equal(3, Assert.Single(b.Exercises).Weight);
        Assert.Equal((1, 1, 1, 1), (b.Summary.TraineeCount, b.Summary.FinishedTrainees, b.Summary.PassedTrainees, b.Summary.Levels.Excellent));

        // lớp A: bài chưa tới hạn không tính 0; xếp loại học viên = mốc tổng kết của điểm TB
        var a = await _sut.GetClassProgressAsync(_ins.Id, _classA.Id);
        Assert.All(a.Trainees, t => Assert.Equal(ProficiencyRules.Default.Summary(t.AverageScore), t.Level));
        Assert.Equal(90m, a.Trainees.Single(t => t.TraineeId == _t1.Id).AverageScore);

        var pdf = await _sut.ExportClassReportAsync(_mgr.Id, _classB.Id, ResultExportFormat.Pdf);
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(pdf.Content, 0, 4));
        var csv = System.Text.Encoding.UTF8.GetString((await _sut.ExportClassReportAsync(_mgr.Id, _classB.Id, ResultExportFormat.Csv)).Content);
        Assert.DoesNotContain("Giỏi", csv); // báo cáo không còn xếp loại (Duy 20/12)
        Assert.Contains("Đúng giờ", csv);
        Assert.Equal(AppErrorKind.Forbidden, (await Fails(() => _sut.ExportClassReportAsync(_ins.Id, _classB.Id, ResultExportFormat.Pdf))).Kind);
    }

    [Fact]
    public async Task Bai_qua_han_chua_lam_tinh_0_vao_diem_tb_tong_ket()
    {
        Seed();
        // bài giao còn lại của lớp A quá hạn, không cho làm trễ: t1 có 90 + 0 → 45, Cần luyện thêm
        foreach (var x in _store.ClassExercises.Where(x => x.ClassId == _classA.Id)) (x.DueAt, x.AllowLate) = (Now.AddDays(-1), false);
        var t1 = (await _sut.GetClassProgressAsync(_ins.Id, _classA.Id)).Trainees.Single(t => t.TraineeId == _t1.Id);
        Assert.Equal(45m, t1.AverageScore);
        Assert.Equal(ProficiencyLevel.NeedsPractice, t1.Level);
    }

    [Theory]
    [InlineData(true, 95, ProficiencyLevel.Excellent)]
    [InlineData(true, 85, ProficiencyLevel.Good)]
    [InlineData(true, 75, ProficiencyLevel.Average)]
    [InlineData(false, 95, ProficiencyLevel.NeedsPractice)]
    public void Xep_loai_tung_bai_theo_diem(bool passed, int score, ProficiencyLevel expected) =>
        Assert.Equal(expected, ProficiencyRules.Default.Of(passed, score));

    [Theory]
    [InlineData(80, ProficiencyLevel.Excellent)]
    [InlineData(79.9, ProficiencyLevel.Good)]
    [InlineData(65, ProficiencyLevel.Good)]
    [InlineData(50, ProficiencyLevel.Average)]
    [InlineData(49.9, ProficiencyLevel.NeedsPractice)]
    public void Xep_loai_tong_ket_theo_diem_tb_80_65_50(double average, ProficiencyLevel expected) =>
        Assert.Equal(expected, ProficiencyRules.Default.Summary((decimal)average));

    [Theory]
    [InlineData(80, TimeRating.Fast)]
    [InlineData(80.1, TimeRating.OnTime)]
    [InlineData(100, TimeRating.OnTime)]
    [InlineData(100.1, TimeRating.Slow)]
    public void Xep_loai_thoi_gian_rieng(double pct, TimeRating expected) =>
        Assert.Equal(expected, ProficiencyRules.Default.Time((decimal)pct));

    [Fact]
    public void Chua_co_diem_hoac_thoi_gian_thi_chua_xep_loai()
    {
        Assert.Null(ProficiencyRules.Default.Of(true, null));
        Assert.Null(ProficiencyRules.Default.Summary(null));
        Assert.Null(ProficiencyRules.Default.Time(null));
    }

    [Fact]
    public async Task Tien_do_lop_giang_vien_chi_xem_lop_minh_Training_Manager_xem_moi_lop()
    {
        Seed();

        Assert.Equal(AppErrorKind.Forbidden, (await Fails(() => _sut.GetClassProgressAsync(_ins.Id, _classB.Id))).Kind);
        Assert.Equal(AppErrorKind.NotFound, (await Fails(() => _sut.GetClassProgressAsync(_mgr.Id, Guid.NewGuid()))).Kind);
        var b = await _sut.GetClassProgressAsync(_mgr.Id, _classB.Id);
        var t3 = Assert.Single(b.Trainees);
        Assert.Equal(_t3.Id, t3.TraineeId);
        Assert.Equal(100, Assert.Single(t3.Cells).Score);
    }

    [Fact]
    public async Task Tien_do_lop_chua_giao_bai_van_liet_ke_hoc_vien()
    {
        var empty = Class("K18C01", "Lớp C", _ins, _t1);

        var p = await _sut.GetClassProgressAsync(_ins.Id, empty.Id);

        Assert.Empty(p.Exercises);
        var t = Assert.Single(p.Trainees);
        Assert.Equal(0, t.AssignedCount);
        Assert.Empty(t.Cells);
        Assert.Null(t.AverageScore);
    }

    // ───────────────────────────── tự luyện ngoài lớp (Duy 26/11: W-12 hiện mọi kết quả, lọc lớp mới thu hẹp)

    [Fact]
    public async Task Mac_dinh_hien_ca_bai_giao_va_tu_luyen_ngoai_lop()
    {
        Seed();

        var page = await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter()));

        Assert.Equal(6, page.Total); // 5 dòng bài giao + lượt luyện tập của t1
        var self = Assert.Single(page.Items, r => r.Kind == EnrollmentType.Practice);
        Assert.Null(self.ClassName);
        Assert.Null(self.AssignmentId);
        Assert.Equal(_t1.Id, self.TraineeId);
        Assert.Equal(3, self.AttemptCount);
        Assert.Equal(100, self.BestScore);
        Assert.Equal(["COLLISION"], self.FrequentMistakes);
    }

    [Fact]
    public async Task Loc_tu_luyen_chi_con_dong_ngoai_lop_loc_lop_thi_khong_co_tu_luyen()
    {
        Seed();

        var self = await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(Source: ResultSource.Self)));
        var byClass = await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(ClassId: _classA.Id)));

        Assert.All(self.Items, r => Assert.Null(r.ClassName));
        Assert.Equal(1, self.Total);
        Assert.All(byClass.Items, r => Assert.Equal("Lớp A", r.ClassName));
    }

    [Fact]
    public async Task Giang_vien_khong_thay_tu_luyen_chi_Training_Manager_thay()
    {
        Seed();
        var e = Enrollment(_t3, _otherVersion, EnrollmentType.Learn, EnrollmentStatus.Passed, 1, 80, Now.AddDays(-1));
        Session(e, Now.AddDays(-1), 80, SessionOutcome.Passed);

        var ins = await _sut.ListResultsAsync(_ins.Id, new ListResultsRequest(new ResultFilter(Source: ResultSource.Self)));
        var mgr = await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(Source: ResultSource.Self)));

        // Duy 27/11: giảng viên chỉ thấy kết quả bài mình giao, kể cả học viên lớp mình tự luyện ngoài lớp cũng không thấy
        Assert.Empty(ins.Items);
        var all = await _sut.ListResultsAsync(_ins.Id, new ListResultsRequest(new ResultFilter()));
        Assert.All(all.Items, r => Assert.Equal(EnrollmentType.Assigned, r.Kind));
        Assert.Equal(2, mgr.Total);
        Assert.Contains(mgr.Items, r => r.TraineeId == _t3.Id && r.Kind == EnrollmentType.Learn);
    }

    [Fact]
    public async Task Bai_hoc_da_hoan_thanh_tinh_la_dat_trong_ti_le_dat()
    {
        Seed();
        var e = Enrollment(_t3, _otherVersion, EnrollmentType.Learn, EnrollmentStatus.Completed, 1, 75, Now.AddDays(-1));
        Session(e, Now.AddDays(-1), 75, SessionOutcome.Completed);

        var summary = await _sut.GetSummaryAsync(_mgr.Id, new ResultFilter(Source: ResultSource.Self));

        // bài học không có đạt / chưa đạt: hoàn thành = đạt, trước đây luôn 0 %
        Assert.Equal(1m, summary.PassRateByExercise.Single(p => p.ExerciseId == _otherVersion.ExerciseId).PassRate);
    }

    [Fact]
    public async Task Moi_dong_kem_phien_gan_nhat_de_mo_chi_tiet()
    {
        var (s1, _) = Seed();

        var page = await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(TraineeId: _t1.Id)));

        var assigned = page.Items.Single(r => r.Kind == EnrollmentType.Assigned && r.ExerciseName == "Đẩy lùi A320");
        var latest = _store.Sessions.Where(s => s.EnrollmentId == s1.EnrollmentId).MaxBy(s => s.StartedAt)!;
        Assert.Equal(latest.Id, assigned.LastSessionId);
        Assert.NotNull(page.Items.Single(r => r.Kind == EnrollmentType.Practice).LastSessionId);
        Assert.Null(page.Items.Single(r => r.ExerciseName == "Kéo tiến A320").LastSessionId); // chưa làm
    }

    [Fact]
    public async Task Dong_mo_luot_diem_cao_nhat_chi_tiet_co_cac_luot_lam()
    {
        var (s1, _) = Seed();
        var enrollment = _store.Enrollments.Single(e => e.Id == s1.EnrollmentId);
        var all = _store.Sessions.Where(s => s.EnrollmentId == enrollment.Id).OrderBy(s => s.StartedAt).ToList();
        // thêm một lượt mới hơn nhưng điểm thấp, có nhận xét ở lượt cũ
        var low = Session(enrollment, Now.AddMinutes(-5), 10, SessionOutcome.Failed);
        all[0].InstructorComment = "Chưa chờ tín hiệu";
        var best = _store.Sessions.Where(s => s.EnrollmentId == enrollment.Id && s.Score != null)
            .OrderByDescending(s => s.Score).ThenByDescending(s => s.StartedAt).First();

        var row = (await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(TraineeId: _t1.Id))))
            .Items.Single(r => r.Kind == EnrollmentType.Assigned && r.ExerciseName == "Đẩy lùi A320");
        Assert.Equal(low.Id, row.LastSessionId);
        Assert.Equal(best.Id, row.BestSessionId); // W-12 mở lượt tính điểm, không phải lượt mới nhất

        var detail = await _sut.GetSessionAsync(_mgr.Id, low.Id);
        Assert.NotNull(detail.Attempts);
        Assert.Equal(all.Count + 1, detail.Attempts!.Count);
        Assert.Equal(Enumerable.Range(1, all.Count + 1), detail.Attempts.Select(a => a.Number));
        Assert.Equal(best.Id, detail.Attempts.Single(a => a.IsBest).SessionId);
        Assert.Equal(low.Id, detail.Attempts.Single(a => a.IsLatest).SessionId);
        Assert.True(detail.Attempts[0].HasComment);
        // contract.44: mọi giai đoạn của phiên bản (W-13 hiện giai đoạn chưa làm)
        var planned = Assert.Single(detail.PlannedStages!);
        Assert.Equal((1, _pushback.Code), (planned.StageNumber, planned.ScenarioCode));
    }

    [Fact]
    public async Task Lop_moi_giao_lai_bai_da_lam_chi_tinh_luot_tu_luc_giao()
    {
        // Duy 27/11: t1 đã làm bài đẩy lùi ở lớp A; lớp C mới giao lại cùng bài → dòng lớp C chưa có lượt nào
        Seed();
        var classC = Class("K19C01", "K19-C01", _ins, _t1);
        _store.ClassExercises.Add(new ClassExercise { ClassId = classC.Id, VersionId = _pushVersion.Id, AssignedById = _ins.Id, CreatedAt = Now.AddHours(-1) });

        var rows = (await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(TraineeId: _t1.Id, Source: ResultSource.Class))))
            .Items.Where(r => r.ExerciseName == "Đẩy lùi A320").ToList();

        var c = Assert.Single(rows, r => r.ClassName == "K19-C01");
        Assert.Equal(EnrollmentStatus.NotStarted, c.Status);
        Assert.Equal(0, c.AttemptCount);
        Assert.Null(c.BestScore);
        Assert.Null(c.LastSessionId);
        Assert.Empty(c.FrequentMistakes);
        var a = Assert.Single(rows, r => r.ClassName == _classA.Name);
        Assert.Equal((EnrollmentStatus.Passed, 2, (int?)90), (a.Status, a.AttemptCount, a.BestScore)); // lớp A giữ lượt cũ

        // làm một lượt sau khi lớp C giao → lớp C chỉ thấy lượt đó
        var e1 = _store.Enrollments.Single(e => e.UserId == _t1.Id && e.VersionId == _pushVersion.Id && e.EnrollmentType == EnrollmentType.Assigned);
        var fresh = Session(e1, Now.AddMinutes(-30), 75, SessionOutcome.Failed, "STOP_POSITION");
        c = (await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(ClassId: classC.Id)))).Items.Single();
        Assert.Equal((EnrollmentStatus.NotPassed, 1, (int?)75, fresh.Id), (c.Status, c.AttemptCount, c.BestScore, c.BestSessionId));
        Assert.Equal(["STOP_POSITION"], c.FrequentMistakes);
    }

    [Fact]
    public async Task Nhan_xet_luu_nguoi_viet_chi_tiet_co_lop_va_nguoi_giao()
    {
        // Duy 28/11: W-11 bài đã giao xem được người giao, nhận xét, người nhận xét; W-13 biết bài làm của lớp nào
        var (s1, _) = Seed();

        await _sut.CommentAsync(_ins.Id, s1.Id, new CommentSessionRequest("Chưa chờ tín hiệu"));
        var detail = await _sut.GetSessionAsync(_mgr.Id, s1.Id);

        Assert.Equal(_classA.Name, detail.ClassName);
        Assert.Equal(_ins.FullName, detail.AssignedBy);
        Assert.Equal(_ins.FullName, detail.CommentedBy);
        Assert.Equal(Now, detail.CommentedAt);

        var row = (await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(ClassId: _classA.Id, TraineeId: _t1.Id))))
            .Items.Single(r => r.ExerciseName == "Đẩy lùi A320");
        Assert.Equal(("Chưa chờ tín hiệu", _ins.FullName, (Guid?)s1.Id), (row.LatestComment, row.CommentedBy, row.CommentedSessionId));

        // xoá nhận xét thì xoá luôn người viết
        await _sut.CommentAsync(_ins.Id, s1.Id, new CommentSessionRequest(""));
        Assert.Null((await _sut.GetSessionAsync(_mgr.Id, s1.Id)).CommentedBy);
    }

    [Fact]
    public async Task Xuat_CSV_ghi_Tu_luyen_o_cot_lop()
    {
        Seed();

        var file = await _sut.ExportAsync(_mgr.Id, ResultExportFormat.Csv, new ResultFilter(Source: ResultSource.Self));

        var text = System.Text.Encoding.UTF8.GetString(file.Content);
        Assert.Contains("Tự luyện,trainee01", text);
    }

    // ───────────────────────────── RE-03, RE-04: phạm vi kết quả (BR-11, BR-30, BR-39)

    [Fact]
    public async Task RE03_Giang_vien_chi_thay_hoc_vien_lop_minh_va_chi_tinh_bai_giao()
    {
        Seed();

        var page = await _sut.ListResultsAsync(_ins.Id, new ListResultsRequest(new ResultFilter(Source: ResultSource.Class)));

        // Lớp A: 2 học viên × 2 bài giao; không có t3 của lớp B
        Assert.Equal(4, page.Total);
        Assert.All(page.Items, r => Assert.Equal("Lớp A", r.ClassName));
        var t1Push = page.Items.Single(r => r.TraineeId == _t1.Id && r.ExerciseName == "Đẩy lùi A320");
        // Lấy đúng enrollment ASSIGNED (2 lượt, 90 điểm), không lấy enrollment luyện tập (3 lượt, 100 điểm)
        Assert.Equal(EnrollmentStatus.Passed, t1Push.Status);
        Assert.Equal(2, t1Push.AttemptCount);
        Assert.Equal(90, t1Push.BestScore);
        // Lỗi hay gặp chỉ đếm trong phiên của bài giao: OVERSPEED 3 lần đứng đầu, COLLISION của buổi luyện tập không có
        Assert.Equal(["OVERSPEED", "STOP_POSITION"], t1Push.FrequentMistakes);
        var t2Other = page.Items.Single(r => r.TraineeId == _t2.Id && r.ExerciseName == "Kéo tiến A320");
        Assert.Equal(EnrollmentStatus.NotStarted, t2Other.Status);
        Assert.Equal(0, t2Other.AttemptCount);
        Assert.Null(t2Other.BestScore);
    }

    [Fact]
    public async Task RE04_Training_Manager_thay_moi_lop()
    {
        Seed();

        var page = await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(Source: ResultSource.Class)));

        Assert.Equal(5, page.Total);
        Assert.Equal(["Lớp A", "Lớp B"], page.Items.Select(r => r.ClassName ?? "").Distinct().Order().ToArray());
    }

    [Fact]
    public async Task Giang_vien_loc_lop_cua_giang_vien_khac_tra_403()
    {
        Seed();

        var ex = await Fails(() => _sut.ListResultsAsync(_ins.Id, new ListResultsRequest(new ResultFilter(ClassId: _classB.Id, Source: ResultSource.Class))));

        Assert.Equal(ErrorCodes.Forbidden, ex.Code);
        Assert.Equal(AppErrorKind.Forbidden, ex.Kind);
    }

    [Fact]
    public async Task Bai_giao_da_huy_khong_con_trong_ket_qua()
    {
        Seed();
        _store.ClassExercises.Single(a => a.ClassId == _classA.Id && a.VersionId == _otherVersion.Id).Status = ClassExerciseStatus.Cancelled;

        var page = await _sut.ListResultsAsync(_ins.Id, new ListResultsRequest(new ResultFilter(Source: ResultSource.Class)));

        Assert.Equal(2, page.Total);
        Assert.All(page.Items, r => Assert.Equal("Đẩy lùi A320", r.ExerciseName));
    }

    [Fact]
    public async Task Loc_theo_trang_thai_hoc_vien_bai_va_khoang_thoi_gian()
    {
        Seed();

        var notPassed = await _sut.ListResultsAsync(_ins.Id, new ListResultsRequest(new ResultFilter(Outcome: EnrollmentStatus.NotPassed, Source: ResultSource.Class)));
        var byTrainee = await _sut.ListResultsAsync(_ins.Id, new ListResultsRequest(new ResultFilter(TraineeId: _t1.Id, Source: ResultSource.Class)));
        var byExercise = await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(ExerciseId: _pushVersion.ExerciseId, Source: ResultSource.Class)));
        // Khoảng thời gian lọc theo lần làm gần nhất: chỉ t1 (2 ngày trước) và t2 (1 ngày trước), học viên chưa làm bị bỏ
        var recent = await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(From: Now.AddDays(-3), To: Now, Source: ResultSource.Class)));

        Assert.Equal([_t2.Id], notPassed.Items.Select(r => r.TraineeId));
        Assert.Equal(2, byTrainee.Total);
        Assert.Equal(3, byExercise.Total);
        Assert.Equal(new[] { _t1.Id, _t2.Id }.Order(), recent.Items.Select(r => r.TraineeId).Order());
    }

    [Fact]
    public async Task Sap_xep_va_phan_trang()
    {
        Seed();

        var page = await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(Source: ResultSource.Class), Page: 1, PageSize: 2, Sort: "-bestScore,traineeName"));
        var second = await _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(Source: ResultSource.Class), Page: 2, PageSize: 2, Sort: "-bestScore,traineeName"));

        Assert.Equal(5, page.Total);
        Assert.Equal(2, page.PageSize);
        Assert.Equal([100, 90], page.Items.Select(r => r.BestScore));
        Assert.Equal(60, second.Items[0].BestScore);
    }

    [Fact]
    public async Task Truong_sap_xep_la_tra_400()
    {
        var ex = await Fails(() => _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(Source: ResultSource.Class), Sort: "password")));

        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "sort");
    }

    [Fact]
    public async Task Ket_thuc_truoc_bat_dau_tra_400_MSG31()
    {
        var ex = await Fails(() => _sut.ListResultsAsync(_mgr.Id, new ListResultsRequest(new ResultFilter(From: Now, To: Now.AddDays(-1), Source: ResultSource.Class))));

        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "to");
    }

    // ───────────────────────────── ô tóm tắt W-12

    [Fact]
    public async Task Tom_tat_dem_hoc_vien_ti_le_dat_diem_trung_binh_va_loi_hay_gap()
    {
        Seed();

        var summary = await _sut.GetSummaryAsync(_ins.Id, new ResultFilter(Source: ResultSource.Class));

        Assert.Equal(2, summary.TraineeCount);
        // Điểm cao nhất của các dòng đã làm: 90 và 60
        Assert.Equal(75m, summary.AverageScore);
        var push = summary.PassRateByExercise.Single(p => p.ExerciseName == "Đẩy lùi A320");
        Assert.Equal(0.5m, push.PassRate);
        Assert.Equal(0m, summary.PassRateByExercise.Single(p => p.ExerciseName == "Kéo tiến A320").PassRate);
        // t1: OVERSPEED ×3, STOP_POSITION ×1; t2: STOP_POSITION ×1, TOW_ANGLE ×1; không có COLLISION của buổi luyện tập
        Assert.Equal(new MistakeFrequencyDto("OVERSPEED", 3), summary.FrequentMistakes[0]);
        Assert.Equal(new MistakeFrequencyDto("STOP_POSITION", 2), summary.FrequentMistakes[1]);
        Assert.DoesNotContain(summary.FrequentMistakes, m => m.MistakeType == "COLLISION");
    }

    [Fact]
    public async Task Tom_tat_khong_co_ket_qua_tra_so_0_va_diem_null()
    {
        var summary = await _sut.GetSummaryAsync(_ins.Id, new ResultFilter(ExerciseId: Guid.NewGuid(), Source: ResultSource.Class));

        Assert.Equal(0, summary.TraineeCount);
        Assert.Null(summary.AverageScore);
        Assert.Empty(summary.PassRateByExercise);
        Assert.Empty(summary.FrequentMistakes);
    }

    // ───────────────────────────── RE-05, RE-06: xuất file

    [Fact]
    public async Task RE05_Xuat_CSV_dung_cac_dong_da_loc_va_ghi_audit()
    {
        Seed();

        var file = await _sut.ExportAsync(_ins.Id, ResultExportFormat.Csv, new ResultFilter(ExerciseId: _pushVersion.ExerciseId, Source: ResultSource.Class));

        Assert.Equal("text/csv", file.ContentType);
        Assert.EndsWith(".csv", file.FileName);
        var text = Encoding.UTF8.GetString(file.Content);
        Assert.StartsWith("﻿", text);
        var lines = text.TrimStart('﻿').TrimEnd('\r', '\n').Split("\r\n");
        // Dòng tiêu đề + 2 học viên của lớp A với bài đẩy lùi
        Assert.Equal(3, lines.Length);
        Assert.Contains("trainee01", lines[1] + lines[2]);
        Assert.DoesNotContain("trainee03", text);
        var log = Assert.Single(_store.Audit);
        Assert.Equal(AuditActions.ResultsExported, log.Action);
        Assert.Equal(_ins.Id, log.UserId);
        Assert.Contains("\"rowCount\":2", log.Detail);
        Assert.Equal(1, _store.SaveCount);
    }

    [Fact]
    public async Task RE05_Xuat_PDF_tra_file_PDF()
    {
        Seed();

        var file = await _sut.ExportAsync(_mgr.Id, ResultExportFormat.Pdf, new ResultFilter(Source: ResultSource.Class));

        Assert.Equal("application/pdf", file.ContentType);
        Assert.EndsWith(".pdf", file.FileName);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(file.Content, 0, 4));
        Assert.Equal(AuditActions.ResultsExported, Assert.Single(_store.Audit).Action);
    }

    [Fact]
    public async Task RE06_Xuat_qua_10000_dong_tra_EXPORT_TOO_LARGE()
    {
        // Lớp C có 10.001 học viên với một bài giao → 10.001 dòng
        var many = Enumerable.Range(0, ResultService.MaxExportRows + 1).Select(i => Trainee($"bulk{i:D5}", $"Học viên {i}")).ToArray();
        _store.Users.AddRange(many);
        var classC = Class("K18C01", "Lớp C", _mgr, many);
        Assign(classC, _pushVersion);

        var ex = await Fails(() => _sut.ExportAsync(_mgr.Id, ResultExportFormat.Csv, new ResultFilter(ClassId: classC.Id, Source: ResultSource.Class)));

        Assert.Equal(ErrorCodes.ExportTooLarge, ex.Code);
        Assert.Equal(AppErrorKind.BusinessRule, ex.Kind);
        Assert.Empty(_store.Audit);
    }

    // ───────────────────────────── RE-07, RE-08: chi tiết và nhận xét (W-13)

    [Fact]
    public async Task RE07_Chi_tiet_phien_co_buoc_vi_pham_diem_tru_va_quy_tac()
    {
        var (s1, _) = Seed();

        var detail = await _sut.GetSessionAsync(_ins.Id, s1.Id);

        Assert.Equal(s1.Id, detail.SessionId);
        Assert.Equal(EnrollmentType.Assigned, detail.Mode);
        Assert.Equal("trainee01", detail.TraineeUsername);
        Assert.Equal("Đẩy lùi A320", detail.ExerciseName);
        Assert.Equal("S07-F16D-PushbackA320", detail.ScenarioCode);
        Assert.Equal(_pushVersion.Id, detail.ExerciseVersionId);
        Assert.Equal("Trời quang", detail.WeatherPresetName);
        var stage = Assert.Single(detail.Stages);
        Assert.Equal(70, stage.Score);
        Assert.Equal(StageOutcome.Failed, stage.Outcome);
        Assert.Equal([new StepProgressRecord(1, StepProgressState.DoneInOrder, 4m), new StepProgressRecord(2, StepProgressState.Skipped, null)], stage.Steps);
        Assert.Equal(3, stage.Violations.Count);
        var overspeed = stage.Violations.First(v => v.MistakeType == "OVERSPEED");
        Assert.Equal(10, overspeed.Penalty);
        Assert.Equal(0, overspeed.RuleIndex);
        Assert.Equal("Quá 5 km/h khi đẩy", overspeed.FeedbackMessage);
        Assert.Equal(7.2m, overspeed.SpeedKmh);
        Assert.Equal(-1, stage.Violations.Single(v => v.MistakeType == "STOP_POSITION").RuleIndex);
    }

    [Fact]
    public async Task RE07_Nhan_xet_luu_va_hoc_vien_thay_trong_lich_su()
    {
        var (s1, _) = Seed();

        var summary = await _sut.CommentAsync(_ins.Id, s1.Id, new CommentSessionRequest("  Giảm tốc trước khi vào cua.  "));
        var history = await _sut.GetHistoryAsync(_t1.Id);

        Assert.Equal("Giảm tốc trước khi vào cua.", summary.InstructorComment);
        Assert.Equal("Giảm tốc trước khi vào cua.", _store.Sessions.Single(s => s.Id == s1.Id).InstructorComment);
        Assert.Equal("Giảm tốc trước khi vào cua.", history.Sessions.Single(s => s.SessionId == s1.Id).InstructorComment);
        Assert.Equal(1, _store.SaveCount);
    }

    [Fact]
    public async Task Nhan_xet_rong_la_xoa_nhan_xet()
    {
        var (s1, _) = Seed();
        _store.Sessions.Single(s => s.Id == s1.Id).InstructorComment = "cũ";

        var summary = await _sut.CommentAsync(_ins.Id, s1.Id, new CommentSessionRequest("   "));

        Assert.Null(summary.InstructorComment);
    }

    [Fact]
    public async Task Nhan_xet_qua_1000_ky_tu_tra_400_MSG07()
    {
        var (s1, _) = Seed();

        var ex = await Fails(() => _sut.CommentAsync(_ins.Id, s1.Id, new CommentSessionRequest(new string('a', 1001))));

        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "comment");
    }

    [Fact]
    public async Task RE08_Phien_cua_lop_giang_vien_khac_tra_403_MSG30()
    {
        var (_, s3) = Seed();

        var view = await Fails(() => _sut.GetSessionAsync(_ins.Id, s3.Id));
        var comment = await Fails(() => _sut.CommentAsync(_ins.Id, s3.Id, new CommentSessionRequest("x")));
        var track = await Fails(() => _sut.GetTrackAsync(_ins.Id, s3.Id, 1));

        Assert.All([view, comment, track], ex => Assert.Equal(ErrorCodes.Forbidden, ex.Code));
        Assert.Null(_store.Sessions.Single(s => s.Id == s3.Id).InstructorComment);
    }

    // Duy 22/12: làm xong bài giao rồi bị xoá khỏi lớp thì học viên vẫn xem được lượt làm, điểm, lỗi, nhận xét của mình
    [Fact]
    public async Task Bi_xoa_khoi_lop_van_xem_duoc_lich_su_va_chi_tiet_bai_giao_da_lam()
    {
        var (s1, _) = Seed();
        _store.Courses.Add(new Course { Code = "K17", Name = "Khoá K17" });
        _classA.CourseId = _store.Courses[^1].Id;
        s1.ClassExerciseId = _store.ClassExercises.First(a => a.ClassId == _classA.Id && a.VersionId == _pushVersion.Id).Id;
        await _sut.CommentAsync(_ins.Id, s1.Id, new CommentSessionRequest("Giảm tốc trước khi vào cua."));
        var before = (await _sut.GetHistoryAsync(_t1.Id)).Sessions;
        Assert.NotEmpty((await _sut.GetHistoryAsync(_t1.Id)).Assigned);

        _store.Members.RemoveAll(m => m.UserId == _t1.Id);

        var after = await _sut.GetHistoryAsync(_t1.Id);
        Assert.Equal(before.Select(s => s.SessionId), after.Sessions.Select(s => s.SessionId));
        // lượt gắn bài giao: vẫn ghi lớp, khoá đã giao (contract.70)
        var row = after.Sessions.Single(s => s.SessionId == s1.Id);
        Assert.Equal(("Lớp A", "Khoá K17"), (row.ClassName, row.CourseName));
        Assert.Contains(after.Sessions, s => s.Mode == EnrollmentType.Assigned && s.Score == 90);
        Assert.Empty(after.Assigned); // bài giao của lớp thì không còn
        var detail = await _sut.GetSessionAsync(_t1.Id, s1.Id);
        Assert.Equal((70, "Giảm tốc trước khi vào cua."), (detail.Score!.Value, detail.InstructorComment));
        Assert.Equal(3, detail.Stages.Single().Violations.Count);
        Assert.Equal(("Lớp A", "Khoá K17", _ins.FullName), (detail.ClassName, detail.CourseName, detail.AssignedBy));
    }

    // Duy 22/12: bị xoá khỏi lớp rồi vào lại thì bài giao tính lại từ đầu; lượt cũ chỉ còn trong lịch sử
    [Fact]
    public async Task Vao_lai_lop_thi_ket_qua_bai_giao_tinh_lai_tu_dau_lich_su_van_con()
    {
        var (s1, _) = Seed();
        var assignment = _store.ClassExercises.First(a => a.ClassId == _classA.Id && a.VersionId == _pushVersion.Id);
        s1.ClassExerciseId = assignment.Id;
        var before = (await _sut.GetHistoryAsync(_t1.Id)).Sessions.Select(s => s.SessionId).ToList();
        var old = _store.Sessions.Where(s => s.EnrollmentId == s1.EnrollmentId).ToList();
        Assert.Contains((await _sut.GetHistoryAsync(_t1.Id)).Assigned, a => a.Enrollment.AttemptCount > 0);

        _store.Members.Single(m => m.ClassId == _classA.Id && m.UserId == _t1.Id).JoinedAt = old.Max(s => s.EndedAt ?? s.StartedAt).AddMinutes(1);

        var history = await _sut.GetHistoryAsync(_t1.Id);
        Assert.Equal(before, history.Sessions.Select(s => s.SessionId));
        Assert.NotEmpty(history.Assigned);
        Assert.All(history.Assigned, a => Assert.Equal((0, EnrollmentStatus.NotStarted, (int?)null), (a.Enrollment.AttemptCount, a.Enrollment.Status, (int?)a.Enrollment.BestScore)));
        Assert.Contains((await _sut.GetSessionAsync(_t1.Id, s1.Id)).Attempts!, a => a.SessionId == s1.Id); // xem lại lượt cũ vẫn đủ
        Assert.Equal(0, await ((AGVS.DAL.Repositories.IClassRepository)_store).CountPassedAsync(assignment, [_t1.Id]));
    }

    // Duy 22/12: lịch sử phải biết lượt đó làm ở lớp nào, khoá nào; phiên cũ chưa gắn bài giao thì theo bài giao của lớp đang học
    [Fact]
    public async Task Lich_su_ghi_lop_va_khoa_cua_bai_giao_luot_luyen_tap_thi_khong()
    {
        Seed();
        _store.Courses.Add(new Course { Code = "K17", Name = "Khoá K17" });
        _classA.CourseId = _store.Courses[^1].Id;

        var sessions = (await _sut.GetHistoryAsync(_t1.Id)).Sessions;

        Assert.All(sessions.Where(s => s.Mode == EnrollmentType.Assigned), s => Assert.Equal(("Lớp A", "Khoá K17"), (s.ClassName, s.CourseName)));
        Assert.Contains(sessions, s => s.Mode != EnrollmentType.Assigned);
        Assert.All(sessions.Where(s => s.Mode != EnrollmentType.Assigned), s => Assert.Equal((null, null), (s.ClassName, s.CourseName)));
    }

    [Fact]
    public async Task Hoc_vien_chi_xem_phien_cua_minh()
    {
        var (s1, s3) = Seed();

        var own = await _sut.GetSessionAsync(_t1.Id, s1.Id);
        var other = await Fails(() => _sut.GetSessionAsync(_t1.Id, s3.Id));

        Assert.Equal(s1.Id, own.SessionId);
        Assert.Equal(ErrorCodes.Forbidden, other.Code);
    }

    [Fact]
    public async Task Training_Manager_xem_moi_phien_nhung_chi_nguoi_giao_bai_moi_nhan_xet()
    {
        var (s1, s3) = Seed();

        var detail = await _sut.GetSessionAsync(_mgr.Id, s3.Id);
        var mgr = await Fails(() => _sut.CommentAsync(_mgr.Id, s3.Id, new CommentSessionRequest("Tốt")));
        var own = await _sut.GetSessionAsync(_ins.Id, s1.Id);

        Assert.Equal(s3.Id, detail.SessionId);
        // Duy 27/11: nhận xét là của người giao bài — Training Manager không giao bài này thì chỉ xem
        Assert.False(detail.CanComment);
        Assert.Equal(ErrorCodes.Forbidden, mgr.Code);
        Assert.True(own.CanComment);
    }

    [Fact]
    public async Task Phien_tu_luyen_khong_co_nhan_xet()
    {
        Seed();
        var practice = _store.Sessions.First(x => x.Mode == EnrollmentType.Practice); // lượt luyện tập của t1 (lớp A của giảng viên)

        // Giảng viên không xem được lượt tự luyện (Duy 27/11); Training Manager xem được nhưng không nhận xét
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _sut.GetSessionAsync(_ins.Id, practice.Id))).Code);
        var detail = await _sut.GetSessionAsync(_mgr.Id, practice.Id);
        var ex = await Fails(() => _sut.CommentAsync(_ins.Id, practice.Id, new CommentSessionRequest("x")));

        Assert.False(detail.CanComment);
        Assert.Equal(ErrorCodes.Forbidden, ex.Code);
        Assert.Null(practice.InstructorComment);
    }

    [Fact]
    public async Task Hoc_vien_khong_nhan_xet_duoc()
    {
        var (s1, _) = Seed();

        var ex = await Fails(() => _sut.CommentAsync(_t1.Id, s1.Id, new CommentSessionRequest("tự khen")));

        Assert.Equal(ErrorCodes.Forbidden, ex.Code);
    }

    [Fact]
    public async Task Phien_khong_ton_tai_tra_404()
    {
        var ex = await Fails(() => _sut.GetSessionAsync(_mgr.Id, Guid.NewGuid()));

        Assert.Equal(ErrorCodes.NotFound, ex.Code);
    }

    [Fact]
    public async Task Duong_di_ghep_cac_lo_theo_thu_tu_va_lay_moi_N_mau()
    {
        var (s1, _) = Seed();
        _store.Telemetry.Add(new SessionTelemetry { SessionId = s1.Id, Sequence = 2, Samples = """[{"t":3,"x":3,"z":0,"heading":90,"speedKmh":3},{"t":4,"x":4,"z":0,"heading":90,"speedKmh":4}]""" });
        _store.Telemetry.Add(new SessionTelemetry { SessionId = s1.Id, Sequence = 1, Samples = """[{"t":1,"x":1,"z":0,"heading":90,"speedKmh":1},{"t":2,"x":2,"z":0,"heading":90,"speedKmh":2}]""" });

        var all = await _sut.GetTrackAsync(_ins.Id, s1.Id, 1);
        var half = await _sut.GetTrackAsync(_ins.Id, s1.Id, 2);

        Assert.Equal([1m, 2m, 3m, 4m], all.Samples.Select(p => p.T));
        Assert.Equal([1m, 3m], half.Samples.Select(p => p.T));
        Assert.Equal(90m, half.Samples[0].Heading);
    }

    [Fact]
    public async Task Duong_di_buoc_lay_mau_nho_hon_1_tra_400()
    {
        var (s1, _) = Seed();

        var ex = await Fails(() => _sut.GetTrackAsync(_ins.Id, s1.Id, 0));

        Assert.Contains(ex.Details, d => d.Field == "everyNth");
    }

    // ───────────────────────────── RE-01: lịch sử của học viên (S-07)

    [Fact]
    public async Task RE01_Lich_su_chi_co_ban_ghi_cua_minh()
    {
        Seed();
        var learnVersion = Version("Học S07-F16D", ExercisePurpose.Learn);
        var learn = Enrollment(_t1, learnVersion, EnrollmentType.Learn, EnrollmentStatus.Completed, 2, 95, Now.AddDays(-4));
        Session(learn, Now.AddDays(-4), 95, SessionOutcome.Completed);

        var history = await _sut.GetHistoryAsync(_t1.Id);

        var learned = Assert.Single(history.LearnedScenarios);
        Assert.Equal("S07-F16D-PushbackA320", learned.ScenarioCode);
        Assert.Equal(2, learned.RunCount);
        Assert.Equal(95, learned.BestScore);
        // 2 phiên bài giao + 1 phiên luyện tập + 1 phiên học, mới nhất trước; không có phiên của t2, t3
        Assert.Equal(4, history.Sessions.Count);
        Assert.All(history.Sessions, s => Assert.Equal("trainee01", s.TraineeUsername));
        Assert.True(history.Sessions.Zip(history.Sessions.Skip(1)).All(p => p.First.StartedAt >= p.Second.StartedAt));
        // Bài giao của lớp A (2 bài), kèm kết quả tốt nhất của enrollment ASSIGNED
        Assert.Equal(2, history.Assigned.Count);
        Assert.Equal(90, history.Assigned.Single(a => a.ExerciseName == "Đẩy lùi A320").Enrollment.BestScore);
        // Tab luyện tập chỉ có bài đã luyện
        var practice = Assert.Single(history.Practice);
        Assert.Equal(3, practice.Enrollment.AttemptCount);
    }

    // ───────────────────────────── W-12: học viên đang tập

    [Fact]
    public async Task Dang_tap_chi_hoc_vien_lop_minh_kem_giai_doan_hien_tai()
    {
        var e1 = Enrollment(_t1, _pushVersion, EnrollmentType.Assigned);
        var running = Session(e1, Now.AddMinutes(-5), 0, SessionOutcome.InProgress);
        running.CurrentStage = 1;
        running.LastHeartbeatAt = Now.AddSeconds(-20);
        var e3 = Enrollment(_t3, _pushVersion, EnrollmentType.Assigned);
        Session(e3, Now.AddMinutes(-3), 0, SessionOutcome.InProgress);
        var done = Enrollment(_t2, _pushVersion, EnrollmentType.Assigned);
        Session(done, Now.AddMinutes(-30), 80, SessionOutcome.Passed);

        var mine = await _sut.ListInProgressAsync(_ins.Id, null);
        var all = await _sut.ListInProgressAsync(_mgr.Id, null);

        var row = Assert.Single(mine);
        Assert.Equal(running.Id, row.SessionId);
        Assert.Equal("trainee01", row.TraineeUsername);
        Assert.Equal("Nguyễn Văn An", row.TraineeName);
        Assert.Equal(1, row.CurrentStage);
        Assert.Equal("S07-F16D-PushbackA320", row.ScenarioCode);
        Assert.Equal(Now.AddSeconds(-20), row.LastHeartbeatAt);
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public async Task Dang_tap_loc_lop_cua_giang_vien_khac_tra_403()
    {
        var ex = await Fails(() => _sut.ListInProgressAsync(_ins.Id, _classB.Id));

        Assert.Equal(ErrorCodes.Forbidden, ex.Code);
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
