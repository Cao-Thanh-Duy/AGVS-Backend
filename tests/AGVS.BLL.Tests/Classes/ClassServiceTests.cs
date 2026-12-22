using System.Text.RegularExpressions;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Classes;
using AGVS.BLL.Modules.Classes.Dtos;
using AGVS.BLL.Modules.Classes.Validators;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests.Classes;

// Viết trước (#81), cài đặt ở #40. Test case Report 5: CLS-01 … CLS-03 (Unit Test), TC-ST-07, TC-ST-08 (SDD Table 21),
// TC-F09-01 … 03. Luật: BR-12, BR-20, BR-25, BR-26, BR-40; MSG-08, MSG-18, MSG-31, MSG-32, MSG-55, MSG-77, MSG-78.
public class ClassServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 10, 8, 0, 0, TimeSpan.Zero);

    private readonly InMemoryStore _store = new();
    private readonly SequenceCodes _codes = new();
    private readonly ClassService _classes;
    private readonly AssignmentService _assign;
    private readonly User _instructor = new() { Username = "instructor", FullName = "Trần Thị Bình", Role = UserRole.Instructor, PasswordHash = "x" };
    private readonly User _other = new() { Username = "instructor2", FullName = "Phạm Văn Cường", Role = UserRole.Instructor, PasswordHash = "x" };
    private readonly User _manager = new() { Username = "manager", FullName = "Lê Văn Quản", Role = UserRole.TrainingManager, PasswordHash = "x" };
    private readonly User _t1 = new() { Username = "trainee01", FullName = "Nguyễn Văn An", Role = UserRole.Trainee, PasswordHash = "x" };
    private readonly User _t2 = new() { Username = "trainee02", FullName = "Lê Thị Bảo", Role = UserRole.Trainee, PasswordHash = "x" };
    private readonly User _t3 = new() { Username = "trainee03", FullName = "Võ Minh Cường", Role = UserRole.Trainee, PasswordHash = "x" };
    private readonly User _off = new() { Username = "trainee_off", FullName = "Đã nghỉ", Role = UserRole.Trainee, PasswordHash = "x", IsActive = false };

    public ClassServiceTests()
    {
        _store.Users.AddRange([_instructor, _other, _manager, _t1, _t2, _t3, _off]);
        var audit = new AuditTrail(_store, new FixedClock(Now));
        _classes = new ClassService(_store, _store, _store, audit, _codes, new ClassInputValidator(), new FixedClock(Now));
        _assign = new AssignmentService(_store, _store, _store, _store, audit, new FixedClock(Now));
    }

    private static async Task<AppException> Fails(Func<Task> act) => await Assert.ThrowsAsync<AppException>(act);

    private static ClassInput Input(string name = "K18 - F16D - Ca sáng", bool joiningOpen = true, string? rowVersion = null) =>
        new(name, "Lớp học viên K18", joiningOpen, rowVersion, AGVS.DAL.Postgres.ReferenceData.DefaultCourseId);

    private async Task<TrainingClassDto> NewClass(User owner, string name = "K18 - F16D - Ca sáng") =>
        await _classes.CreateAsync(owner.Id, Input(name));

    private async Task<TrainingClassDto> ClassWith(User owner, params User[] members)
    {
        var cls = await NewClass(owner);
        if (members.Length > 0)
            await _classes.AddMembersAsync(owner.Id, cls.Id, new AddMembersRequest([.. members.Select(m => m.Username)]));
        return cls;
    }

    private (Exercise Exercise, ExerciseVersion Version) Exercise(string name, VersionStatus status = VersionStatus.Ready, short number = 1, User? owner = null)
    {
        var ex = new Exercise { OwnerId = (owner ?? _instructor).Id, Owner = owner ?? _instructor, Code = $"EX-{_store.Exercises.Count + 1:D4}", Name = name };
        var v = new ExerciseVersion
        {
            ExerciseId = ex.Id,
            Exercise = ex,
            VersionNumber = number,
            LearningObjective = "x",
            ReferenceProcedure = "x",
            Status = status,
        };
        ex.Versions.Add(v);
        if (status is VersionStatus.Ready or VersionStatus.Published) ex.CurrentVersionId = v.Id;
        _store.Exercises.Add(ex);
        _store.Versions.Add(v);
        return (ex, v);
    }

    private ClassExercise Row(Guid assignmentId) => _store.ClassExercises.Single(c => c.Id == assignmentId);

    // ───────────────────────────── tạo lớp, mã lớp (CLS-01, BR-40)

    [Fact]
    public async Task CLS01_Tao_lop_sinh_ma_6_ky_tu_chu_va_so_ghi_audit()
    {
        var cls = await NewClass(_instructor);

        Assert.Matches(new Regex("^[A-Z0-9]{6}$"), cls.ClassCode);
        Assert.Equal(ClassStatus.Active, cls.Status);
        Assert.True(cls.JoiningOpen);
        Assert.Equal("instructor", cls.InstructorUsername);
        Assert.Equal(0, cls.MemberCount);
        Assert.Equal(0, cls.OpenAssignmentCount);
        Assert.Contains(_store.Audit, a => a.Action == "CLASS_SAVED" && a.TargetId == cls.Id.ToString());
    }

    // Hội đồng 12/12: lớp bắt buộc thuộc một khoá học; khoá đã kết thúc không nhận lớp mới
    [Fact]
    public async Task Lop_bat_buoc_thuoc_khoa_hoc_dang_mo_doi_khoa_khi_sua()
    {
        var missing = await Fails(() => _classes.CreateAsync(_instructor.Id, new ClassInput("Không khoá", null, true, null)));
        Assert.Equal(ErrorCodes.ValidationFailed, missing.Code);
        Assert.Contains(missing.Details, d => d.Field == "courseId");
        Assert.Equal(ErrorCodes.ValidationFailed,
            (await Fails(() => _classes.CreateAsync(_instructor.Id, new ClassInput("Khoá lạ", null, true, null, Guid.NewGuid())))).Code);

        var k18 = new Course { Code = "K18", Name = "Khoá K18" };
        var k17 = new Course { Code = "K17", Name = "Khoá K17", Status = CourseStatus.Ended };
        _store.Courses.AddRange([k18, k17]);
        Assert.Equal(AppErrorKind.BusinessRule,
            (await Fails(() => _classes.CreateAsync(_instructor.Id, new ClassInput("Lớp K17", null, true, null, k17.Id)))).Kind);

        var cls = await _classes.CreateAsync(_instructor.Id, new ClassInput("Lớp K18", null, true, null, k18.Id));
        Assert.Equal((k18.Id, "K18", "Khoá K18"), (cls.CourseId, cls.CourseCode, cls.CourseName));
        // sửa không gửi khoá → giữ khoá cũ; gửi khoá khác → chuyển khoá
        var kept = await _classes.UpdateAsync(_instructor.Id, cls.Id, new ClassInput("Lớp K18 đổi tên", null, true, null));
        Assert.Equal(k18.Id, kept.CourseId);
        var moved = await _classes.UpdateAsync(_instructor.Id, cls.Id, new ClassInput("Lớp K18 đổi tên", null, true, null, ReferenceData.DefaultCourseId));
        Assert.Equal("Khoá chung", moved.CourseName);
        var page = await _classes.ListAsync(_instructor.Id, new ListClassesRequest(CourseId: ReferenceData.DefaultCourseId));
        Assert.Equal([cls.Id], page.Items.Select(c => c.Id));
    }

    [Fact]
    public async Task CLS01_Ma_trung_khong_phan_biet_hoa_thuong_thi_sinh_lai_BR40()
    {
        _codes.Enqueue("K7Q2M9", "k7q2m9", "B2C3D4");

        var first = await NewClass(_instructor, "Lớp A");
        var second = await NewClass(_instructor, "Lớp B");

        Assert.Equal("K7Q2M9", first.ClassCode);
        Assert.Equal("B2C3D4", second.ClassCode);
    }

    [Fact]
    public async Task CLS01_Trung_ten_lop_cua_cung_giang_vien_409_MSG08_khac_giang_vien_thi_duoc()
    {
        await NewClass(_instructor, "K18 - F16D");

        var ex = await Fails(() => NewClass(_instructor, "k18 - f16d"));
        Assert.Equal(ErrorCodes.Duplicate, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "name");

        await NewClass(_other, "K18 - F16D");
        Assert.Equal(2, _store.Classes.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Tao_lop_thieu_ten_400(string name)
    {
        var ex = await Fails(() => _classes.CreateAsync(_instructor.Id, Input(name)));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "name");

        var tooLong = await Fails(() => _classes.CreateAsync(_instructor.Id, Input(new string('a', 101))));
        Assert.Contains(tooLong.Details, d => d.Field == "name");
    }

    [Fact]
    public async Task CLS01_Sinh_lai_ma_thi_ma_cu_het_hieu_luc_BR40()
    {
        _codes.Enqueue("OLD111", "NEW222");
        var cls = await ClassWith(_instructor);
        var oldCode = cls.ClassCode;

        var renewed = await _classes.RegenerateCodeAsync(_instructor.Id, cls.Id);

        Assert.Equal("NEW222", renewed.ClassCode);
        var ex = await Fails(() => _classes.JoinAsync(_t1.Id, new ClassCodeRequest(oldCode)));
        Assert.Equal("CLASS_CODE_INVALID", ex.Code);
        Assert.Empty(_store.Members);
        var joined = await _classes.JoinAsync(_t1.Id, new ClassCodeRequest("NEW222"));
        Assert.Equal(cls.Id, joined.Id);
        Assert.Single(_store.Members);
    }

    [Fact]
    public async Task Sua_lop_doi_ten_mo_dong_tham_gia_rowVersion_cu_409_lop_da_archive_khong_sua()
    {
        var cls = await NewClass(_instructor);

        var saved = await _classes.UpdateAsync(_instructor.Id, cls.Id, Input("Tên mới", joiningOpen: false, rowVersion: cls.RowVersion));
        Assert.Equal("Tên mới", saved.Name);
        Assert.False(saved.JoiningOpen);

        var stale = await Fails(() => _classes.UpdateAsync(_instructor.Id, cls.Id, Input("X", rowVersion: "999")));
        Assert.Equal(ErrorCodes.ConcurrentEdit, stale.Code);

        await _classes.ArchiveAsync(_instructor.Id, cls.Id);
        var archived = await Fails(() => _classes.UpdateAsync(_instructor.Id, cls.Id, Input("Y", rowVersion: saved.RowVersion)));
        Assert.Equal(ErrorCodes.InvalidState, archived.Code);
    }

    // ───────────────────────────── quyền (BR-12)

    [Fact]
    public async Task BR12_Instructor_chi_thay_lop_cua_minh_Training_Manager_thay_moi_lop()
    {
        var mine = await NewClass(_instructor, "Lớp của tôi");
        var theirs = await NewClass(_other, "Lớp người khác");

        var asInstructor = await _classes.ListAsync(_instructor.Id, new ListClassesRequest());
        Assert.Equal(["Lớp của tôi"], asInstructor.Items.Select(i => i.Name));

        var asManager = await _classes.ListAsync(_manager.Id, new ListClassesRequest());
        Assert.Equal(2, asManager.Total);

        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _classes.GetAsync(_instructor.Id, theirs.Id))).Code);
        Assert.Equal(theirs.Id, (await _classes.GetAsync(_manager.Id, theirs.Id)).Id);
        Assert.Equal(mine.Id, (await _classes.GetAsync(_instructor.Id, mine.Id)).Id);
    }

    [Fact]
    public async Task BR12_Instructor_va_Manager_khong_sua_lop_nguoi_khac_Manager_van_xem_duoc()
    {
        var theirs = await ClassWith(_other, _t1);

        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _classes.AddMembersAsync(_instructor.Id, theirs.Id, new AddMembersRequest([_t2.Username])))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _classes.RemoveMemberAsync(_instructor.Id, theirs.Id, _t1.Id))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _classes.RegenerateCodeAsync(_instructor.Id, theirs.Id))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _classes.ArchiveAsync(_instructor.Id, theirs.Id))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _classes.ListMembersAsync(_instructor.Id, theirs.Id))).Code);
        // Duy 06/12: Training Manager xem được lớp người khác (thông tin, học viên) nhưng không sửa
        Assert.Single(await _classes.ListMembersAsync(_manager.Id, theirs.Id));
        Assert.Equal(_other.FullName, (await _classes.GetAsync(_manager.Id, theirs.Id)).InstructorName);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _classes.AddMembersAsync(_manager.Id, theirs.Id, new AddMembersRequest([_t2.Username])))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _classes.RemoveMemberAsync(_manager.Id, theirs.Id, _t1.Id))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _classes.RegenerateCodeAsync(_manager.Id, theirs.Id))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _classes.ArchiveAsync(_manager.Id, theirs.Id))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _classes.UpdateAsync(_manager.Id, theirs.Id, Input("Đổi tên")))).Code);
        // lớp do chính Training Manager tạo thì sửa được
        var own = await ClassWith(_manager, _t1);
        await _classes.AddMembersAsync(_manager.Id, own.Id, new AddMembersRequest([_t2.Username]));
        Assert.Equal(2, (await _classes.ListMembersAsync(_manager.Id, own.Id)).Count);
    }

    [Fact]
    public async Task Danh_sach_lop_loc_theo_trang_thai_va_tim_ten()
    {
        var a = await NewClass(_instructor, "K18 - F16D");
        await NewClass(_instructor, "K19 - F4D");
        await _classes.ArchiveAsync(_instructor.Id, a.Id);

        Assert.Equal(["K19 - F4D"], (await _classes.ListAsync(_instructor.Id, new ListClassesRequest(Status: ClassStatus.Active))).Items.Select(i => i.Name));
        Assert.Equal(["K18 - F16D"], (await _classes.ListAsync(_instructor.Id, new ListClassesRequest(Q: "f16d"))).Items.Select(i => i.Name));
    }

    // ───────────────────────────── archive (TC-ST-08)

    [Fact]
    public async Task ST08_Archive_lop_thanh_ARCHIVED_khong_vao_lop_duoc_nua_bai_giao_van_mo()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, _) = Exercise("Bài A");
        var assignment = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null));

        var archived = await _classes.ArchiveAsync(_instructor.Id, cls.Id);

        Assert.Equal(ClassStatus.Archived, archived.Status);
        var join = await Fails(() => _classes.JoinAsync(_t2.Id, new ClassCodeRequest(cls.ClassCode)));
        Assert.Equal("CLASS_CODE_INVALID", join.Code);
        Assert.Equal(ClassExerciseStatus.Open, Row(assignment.Id).Status); // SRS 3.7.1: bài giao vẫn mở tới khi huỷ
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _classes.ArchiveAsync(_instructor.Id, cls.Id))).Code);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _classes.RegenerateCodeAsync(_instructor.Id, cls.Id))).Code);
    }

    // Hội đồng 12/12 (contract.56): lớp sắp mở → đang học → đã kết thúc, kết thúc rồi mở lại được
    [Fact]
    public async Task Lop_sap_mo_chua_giao_bai_bat_dau_roi_ket_thuc_va_mo_lai()
    {
        var cls = await _classes.CreateAsync(_instructor.Id, Input() with { Planned = true });
        Assert.Equal(ClassStatus.Planned, cls.Status);
        await _classes.AddMembersAsync(_instructor.Id, cls.Id, new AddMembersRequest([_t1.Username]));
        await _classes.JoinAsync(_t2.Id, new ClassCodeRequest(cls.ClassCode)); // sắp mở vẫn nhận học viên
        var (ex, _) = Exercise("Bài A");
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null)))).Code);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _classes.ArchiveAsync(_instructor.Id, cls.Id))).Code);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _classes.ReopenAsync(_instructor.Id, cls.Id))).Code);

        Assert.Equal(ClassStatus.Active, (await _classes.StartAsync(_instructor.Id, cls.Id)).Status);
        await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null));
        await _classes.ArchiveAsync(_instructor.Id, cls.Id);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _classes.StartAsync(_instructor.Id, cls.Id))).Code);
        Assert.Equal(AppErrorKind.Forbidden, (await Fails(() => _classes.ReopenAsync(_manager.Id, cls.Id))).Kind);
        Assert.Equal(ClassStatus.Active, (await _classes.ReopenAsync(_instructor.Id, cls.Id)).Status);
    }

    [Fact]
    public async Task Giao_bai_co_trong_so_1_den_10()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, _) = Exercise("Bài A");
        var bad = await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null, Weight: 11)));
        Assert.Equal("weight", bad.Details.Single().Field);
        var a = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null, Weight: 3));
        Assert.Equal(3, a.Weight);
        Assert.Equal(5, (await _assign.UpdateAsync(_instructor.Id, a.Id, new UpdateAssignmentRequest(null, Weight: 5))).Weight);
        Assert.Equal(1, (await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(Exercise("Bài B").Exercise.Id, null))).Weight);
    }

    [Fact]
    public async Task Giao_bai_luu_so_luot_cach_lay_diem_cho_lam_tre_va_doi_duoc()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, _) = Exercise("Bài A");

        var bad = await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null, MaxAttempts: 0)));
        Assert.Equal(ErrorCodes.ValidationFailed, bad.Code);
        Assert.Equal("maxAttempts", bad.Details.Single().Field);

        var a = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null, 3, ScoringMethod.Average, false));
        Assert.Equal((3, ScoringMethod.Average, false), (a.MaxAttempts, a.ScoringMethod, a.AllowLate));

        // đổi: bỏ giới hạn, giữ cách lấy điểm (không gửi), cho làm trễ
        var u = await _assign.UpdateAsync(_instructor.Id, a.Id, new UpdateAssignmentRequest(null, null, null, true));
        Assert.Equal(((int?)null, ScoringMethod.Average, true), (u.MaxAttempts, u.ScoringMethod, u.AllowLate));

        var trainee = Assert.Single(await _assign.ListForTraineeAsync(_t1.Id));
        Assert.Equal(ScoringMethod.Average, trainee.ScoringMethod);
    }

    [Fact]
    public async Task Khong_giao_bai_hoc_quy_trinh_cho_lop()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, _) = Exercise("Học: Đẩy lùi A320");
        ex.Purpose = ExercisePurpose.Learn;

        var error = await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null)));

        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        Assert.Contains(error.Details, d => d.Field == "exerciseId");
    }

    // ───────────────────────────── thành viên (CLS-01, BR-25)

    [Fact]
    public async Task CLS02_Them_thanh_vien_bao_cao_tung_ten_bi_bo_qua_MSG32()
    {
        var cls = await ClassWith(_instructor, _t1);

        var result = await _classes.AddMembersAsync(_instructor.Id, cls.Id, new AddMembersRequest(
            [" TRAINEE02 ", "trainee01", "khong_co", "instructor", "trainee_off", "trainee03", "Trainee03"]));

        Assert.Equal(["trainee02", "trainee03"], result.Added);
        // Mỗi tên bị bỏ qua kèm lý do dạng "tên: lý do" (MSG-32), giữ tên như người dùng gõ; tên lặp (không phân biệt hoa thường) chỉ thêm một lần
        Assert.Equal(["Trainee03", "instructor", "khong_co", "trainee01", "trainee_off"], result.Skipped.Select(x => x.Message.Split(":")[0]).Order(StringComparer.Ordinal));
        Assert.Equal(3, (await _classes.ListMembersAsync(_instructor.Id, cls.Id)).Count);
        Assert.All(_store.Members.Where(m => m.UserId != _t1.Id), m => Assert.Equal(_instructor.Id, m.AddedById));
    }

    [Fact]
    public async Task CLS02_Ten_bi_bo_qua_ghi_ly_do_theo_field_usernames()
    {
        var cls = await ClassWith(_instructor, _t1);

        var result = await _classes.AddMembersAsync(_instructor.Id, cls.Id, new AddMembersRequest(["khong_co", "instructor", "trainee_off", "trainee01"]));

        Assert.Empty(result.Added);
        Assert.Equal(4, result.Skipped.Count);
        Assert.All(result.Skipped, s => Assert.Equal("usernames", s.Field));
        Assert.Contains(result.Skipped, s => s.Message.StartsWith("khong_co", StringComparison.Ordinal));
        Assert.Contains(result.Skipped, s => s.Message.StartsWith("instructor", StringComparison.Ordinal));
        Assert.Contains(result.Skipped, s => s.Message.StartsWith("trainee_off", StringComparison.Ordinal));
        Assert.Contains(result.Skipped, s => s.Message.StartsWith("trainee01", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Them_thanh_vien_danh_sach_rong_hoac_qua_500_ten_400_lop_archive_422()
    {
        var cls = await ClassWith(_instructor);

        Assert.Equal(ErrorCodes.ValidationFailed, (await Fails(() => _classes.AddMembersAsync(_instructor.Id, cls.Id, new AddMembersRequest([])))).Code);
        var tooMany = Enumerable.Range(0, 501).Select(i => $"u{i}").ToList();
        Assert.Equal(ErrorCodes.ValidationFailed, (await Fails(() => _classes.AddMembersAsync(_instructor.Id, cls.Id, new AddMembersRequest(tooMany)))).Code);

        await _classes.ArchiveAsync(_instructor.Id, cls.Id);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _classes.AddMembersAsync(_instructor.Id, cls.Id, new AddMembersRequest([_t1.Username])))).Code);
    }

    [Fact]
    public async Task BR25_Hoc_vien_them_sau_nhan_cac_bai_giao_dang_mo_khong_nhan_bai_da_huy()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (a, va) = Exercise("Bài mở");
        var (b, vb) = Exercise("Bài đã huỷ");
        await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(a.Id, null));
        var cancelled = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(b.Id, null));
        await _assign.CancelAsync(_instructor.Id, cancelled.Id);

        await _classes.AddMembersAsync(_instructor.Id, cls.Id, new AddMembersRequest([_t2.Username]));

        var mine = _store.Enrollments.Where(e => e.UserId == _t2.Id).ToList();
        var enrollment = Assert.Single(mine);
        Assert.Equal(va.Id, enrollment.VersionId);
        Assert.Equal(EnrollmentType.Assigned, enrollment.EnrollmentType);
        Assert.Equal(EnrollmentStatus.NotStarted, enrollment.Status);
        Assert.DoesNotContain(mine, e => e.VersionId == vb.Id);
    }

    [Fact]
    public async Task Bo_hoc_vien_khoi_lop_giu_nguyen_ket_qua_cu_BR25()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, v) = Exercise("Bài A");
        await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null));
        var enrollment = _store.Enrollments.Single(e => e.UserId == _t1.Id);
        (enrollment.AttemptCount, enrollment.BestScore, enrollment.Status) = (3, 92, EnrollmentStatus.Passed);

        await _classes.RemoveMemberAsync(_instructor.Id, cls.Id, _t1.Id);

        Assert.Empty(await _classes.ListMembersAsync(_instructor.Id, cls.Id));
        Assert.Same(enrollment, _store.Enrollments.Single(e => e.UserId == _t1.Id && e.VersionId == v.Id));
        Assert.Equal((short?)92, enrollment.BestScore);
        Assert.Equal(ErrorCodes.NotFound, (await Fails(() => _classes.RemoveMemberAsync(_instructor.Id, cls.Id, _t1.Id))).Code);
    }

    // ───────────────────────────── vào lớp bằng mã (CLS-03, TC-F09-01, BR-40)

    [Fact]
    public async Task QA_Vao_lop_cung_luc_ban_sau_vap_khoa_thi_ALREADY_MEMBER_khong_500()
    {
        var cls = await ClassWith(_instructor);
        _store.FailSavesWithUniqueViolation = 1; // yêu cầu vào lớp khác của cùng học viên vừa ghi trước

        var ex = await Fails(() => _classes.JoinAsync(_t1.Id, new ClassCodeRequest(cls.ClassCode)));

        Assert.Equal("ALREADY_MEMBER", ex.Code);
        Assert.Equal(AppErrorKind.BusinessRule, ex.Kind);
    }

    [Fact]
    public async Task QA_Giao_bai_cung_luc_ban_sau_vap_khoa_thi_409_DUPLICATE_khong_500()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (exercise, _) = Exercise("Bài A");
        _store.FailSavesWithUniqueViolation = 1;

        var ex = await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(exercise.Id, null)));

        Assert.Equal("DUPLICATE", ex.Code);
        Assert.Equal(AppErrorKind.Conflict, ex.Kind);
    }

    [Fact]
    public async Task CLS03_Vao_lop_bang_ma_khong_phan_biet_hoa_thuong_tao_thanh_vien_ghi_audit()
    {
        var cls = await ClassWith(_instructor);

        var info = await _classes.JoinAsync(_t1.Id, new ClassCodeRequest(cls.ClassCode.ToLowerInvariant()));

        Assert.Equal(cls.Id, info.Id);
        Assert.Equal("Trần Thị Bình", info.InstructorName);
        Assert.NotNull(info.JoinedAt);
        var member = Assert.Single(_store.Members);
        Assert.Equal(_t1.Id, member.UserId);
        Assert.Equal(_t1.Id, member.AddedById); // tự vào lớp: người thêm chính là học viên
        Assert.Contains(_store.Audit, a => a.Action == "CLASS_JOINED" && a.UserId == _t1.Id);
        var listed = Assert.Single(await _classes.ListMembersAsync(_instructor.Id, cls.Id));
        Assert.Equal("trainee01", listed.AddedBy);
    }

    [Theory]
    [InlineData("ZZZZZZ")]
    [InlineData("AB")]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CLS03_Ma_khong_ton_tai_MSG77_khong_tao_thanh_vien_TC_F09_01(string code)
    {
        await ClassWith(_instructor);

        var ex = await Fails(() => _classes.JoinAsync(_t1.Id, new ClassCodeRequest(code)));

        Assert.Equal("CLASS_CODE_INVALID", ex.Code);
        Assert.Equal(AppErrorKind.BusinessRule, ex.Kind);
        Assert.Empty(_store.Members);
    }

    [Fact]
    public async Task CLS03_Lop_dong_tham_gia_hoac_da_archive_MSG77()
    {
        var closed = await NewClass(_instructor, "Lớp đóng");
        await _classes.UpdateAsync(_instructor.Id, closed.Id, Input("Lớp đóng", joiningOpen: false, rowVersion: closed.RowVersion));
        Assert.Equal("CLASS_CODE_INVALID", (await Fails(() => _classes.JoinAsync(_t1.Id, new ClassCodeRequest(closed.ClassCode)))).Code);

        var archived = await NewClass(_instructor, "Lớp lưu trữ");
        await _classes.ArchiveAsync(_instructor.Id, archived.Id);
        Assert.Equal("CLASS_CODE_INVALID", (await Fails(() => _classes.JoinAsync(_t1.Id, new ClassCodeRequest(archived.ClassCode)))).Code);
        Assert.Empty(_store.Members);
    }

    [Fact]
    public async Task CLS03_Da_la_thanh_vien_ALREADY_MEMBER_MSG78()
    {
        var cls = await ClassWith(_instructor, _t1);

        var ex = await Fails(() => _classes.JoinAsync(_t1.Id, new ClassCodeRequest(cls.ClassCode)));

        Assert.Equal("ALREADY_MEMBER", ex.Code);
        Assert.Equal(AppErrorKind.BusinessRule, ex.Kind);
        Assert.Single(_store.Members);
    }

    [Fact]
    public async Task CLS03_Vao_lop_nhan_cac_bai_giao_dang_mo_BR25()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, v) = Exercise("Bài A");
        await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null));

        await _classes.JoinAsync(_t3.Id, new ClassCodeRequest(cls.ClassCode));

        var enrollment = Assert.Single(_store.Enrollments, e => e.UserId == _t3.Id);
        Assert.Equal(v.Id, enrollment.VersionId);
        Assert.Equal(EnrollmentType.Assigned, enrollment.EnrollmentType);
    }

    [Fact]
    public async Task Tra_cuu_ma_lop_khong_tham_gia_va_danh_sach_lop_cua_toi()
    {
        var cls = await ClassWith(_instructor);

        var info = await _classes.LookupAsync(_t1.Id, new ClassCodeRequest(cls.ClassCode));
        Assert.Equal(cls.Name, info.Name);
        Assert.Null(info.JoinedAt);
        Assert.Empty(_store.Members);
        Assert.Equal("CLASS_CODE_INVALID", (await Fails(() => _classes.LookupAsync(_t1.Id, new ClassCodeRequest("NOPE00")))).Code);

        Assert.Empty(await _classes.ListMyClassesAsync(_t1.Id));
        await _classes.JoinAsync(_t1.Id, new ClassCodeRequest(cls.ClassCode));
        var mine = Assert.Single(await _classes.ListMyClassesAsync(_t1.Id));
        Assert.Equal(cls.Id, mine.Id);
        Assert.NotNull(mine.JoinedAt);
        Assert.Empty(await _classes.ListMyClassesAsync(_t2.Id));
    }

    // ───────────────────────────── giao bài (3.7.2, BR-26)

    [Fact]
    public async Task BR26_Giao_bai_READY_tao_bai_giao_OPEN_va_mot_enrollment_ASSIGNED_cho_moi_thanh_vien()
    {
        var cls = await ClassWith(_instructor, _t1, _t2);
        var (ex, v) = Exercise("Đẩy lùi A320");
        var due = Now.AddDays(7);

        var a = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, due));

        Assert.Equal(ClassExerciseStatus.Open, a.Status);
        Assert.Equal(v.Id, a.ExerciseVersionId);
        Assert.Equal(1, a.VersionNumber);
        Assert.Equal("Đẩy lùi A320", a.ExerciseName);
        Assert.Equal(due, a.DueAt);
        Assert.Equal("instructor", a.AssignedBy);
        Assert.Equal(2, a.TraineeCount);
        Assert.Equal(0, a.PassedCount);
        Assert.Equal(2, _store.Enrollments.Count(e => e.VersionId == v.Id && e.EnrollmentType == EnrollmentType.Assigned));
        Assert.Contains(_store.Audit, x => x.Action == "EXERCISE_ASSIGNED");
        Assert.Equal(1, (await _classes.GetAsync(_instructor.Id, cls.Id)).OpenAssignmentCount);
    }

    [Theory]
    [InlineData(VersionStatus.Ready)]
    [InlineData(VersionStatus.Published)]
    public async Task BR26_Giao_duoc_ca_bai_READY_va_PUBLISHED(VersionStatus status)
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, _) = Exercise("Bài A", status);

        Assert.Equal(ClassExerciseStatus.Open, (await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null))).Status);
    }

    [Fact]
    public async Task Giang_vien_chi_giao_bai_cua_minh_hoac_bai_da_dang_Duy_0612()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ready, _) = Exercise("Bài READY của người khác", VersionStatus.Ready, owner: _manager);
        var (published, _) = Exercise("Bài đã đăng của người khác", VersionStatus.Published, owner: _manager);

        var ex = await Assert.ThrowsAsync<AppException>(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ready.Id, null)));
        Assert.Equal(ErrorCodes.Forbidden, ex.Code);
        Assert.Equal(ClassExerciseStatus.Open, (await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(published.Id, null))).Status);
    }

    [Theory]
    [InlineData(VersionStatus.Draft)]
    [InlineData(VersionStatus.Pending)]
    [InlineData(VersionStatus.Returned)]
    [InlineData(VersionStatus.Retired)]
    public async Task BR26_Giao_bai_chua_duyet_hoac_da_ngung_EXERCISE_NOT_READY_MSG55_TC_F09_02(VersionStatus status)
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, _) = Exercise("Bài B", status);

        var err = await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null)));

        Assert.Equal("EXERCISE_NOT_READY", err.Code);
        Assert.Equal(AppErrorKind.BusinessRule, err.Kind);
        Assert.Empty(_store.ClassExercises);
        Assert.Empty(_store.Enrollments);
    }

    [Fact]
    public async Task BR20_Giao_phien_ban_da_duyet_hien_hanh_khong_phai_ban_nhap_moi()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, v1) = Exercise("Bài A");
        var v2 = new ExerciseVersion { ExerciseId = ex.Id, Exercise = ex, VersionNumber = 2, LearningObjective = "x", ReferenceProcedure = "x", Status = VersionStatus.Draft };
        ex.Versions.Add(v2);
        _store.Versions.Add(v2);

        var a = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null));

        Assert.Equal(v1.Id, a.ExerciseVersionId);
        Assert.Equal(1, a.VersionNumber);
    }

    /// <summary>Thêm phiên bản thứ hai cho bài (đã có v1) với trạng thái cho trước; bản đã duyệt thì thành bản hiện hành.</summary>
    private ExerciseVersion AddVersion(Exercise ex, short number, VersionStatus status)
    {
        var v = new ExerciseVersion { ExerciseId = ex.Id, Exercise = ex, VersionNumber = number, LearningObjective = "x", ReferenceProcedure = "x", Status = status };
        ex.Versions.Add(v);
        _store.Versions.Add(v);
        if (status is VersionStatus.Ready or VersionStatus.Published) ex.CurrentVersionId = v.Id;
        return v;
    }

    [Fact]
    public async Task Duy_1012_Giao_duoc_phien_ban_da_duyet_cu_hon_va_ca_hai_phien_ban_cho_cung_lop()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, v1) = Exercise("Bài A");
        var v2 = AddVersion(ex, 2, VersionStatus.Ready);

        var old = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null, VersionId: v1.Id));
        var current = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null));

        Assert.Equal((v1.Id, 1), (old.ExerciseVersionId, old.VersionNumber));
        Assert.Equal((v2.Id, 2), (current.ExerciseVersionId, current.VersionNumber));
        Assert.Equal(1, _store.Enrollments.Count(e => e.VersionId == v1.Id && e.UserId == _t1.Id));
        Assert.Equal(1, _store.Enrollments.Count(e => e.VersionId == v2.Id && e.UserId == _t1.Id));
        // giao lại đúng phiên bản đang mở vẫn là trùng
        Assert.Equal(ErrorCodes.Duplicate, (await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null, VersionId: v1.Id)))).Code);
    }

    [Theory]
    [InlineData(VersionStatus.Returned)]
    [InlineData(VersionStatus.Draft)]
    [InlineData(VersionStatus.Pending)]
    [InlineData(VersionStatus.Retired)]
    public async Task Duy_1012_Phien_ban_chua_duyet_hoac_da_ngung_khong_giao_duoc_EXERCISE_NOT_READY(VersionStatus status)
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, v1) = Exercise("Bài A", status);
        AddVersion(ex, 2, VersionStatus.Ready);

        Assert.Equal(ErrorCodes.ExerciseNotReady, (await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null, VersionId: v1.Id)))).Code);
        Assert.DoesNotContain(_store.ClassExercises, c => c.VersionId == v1.Id);
    }

    [Fact]
    public async Task Duy_1012_Phien_ban_cua_bai_khac_bi_tu_choi_400()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (a, _) = Exercise("Bài A");
        var (_, vb) = Exercise("Bài B");

        var e = await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(a.Id, null, VersionId: vb.Id)));
        Assert.Equal(ErrorCodes.ValidationFailed, e.Code);
        Assert.Contains(e.Details!, d => d.Field == "versionId");
    }

    [Fact]
    public async Task Duy_1012_Giang_vien_khong_giao_phien_ban_chua_dang_cua_nguoi_khac()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, v1) = Exercise("Bài của Training Manager", VersionStatus.Ready, owner: _manager);
        var v2 = AddVersion(ex, 2, VersionStatus.Published);

        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null, VersionId: v1.Id)))).Code);
        Assert.Equal(v2.Id, (await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null, VersionId: v2.Id))).ExerciseVersionId);
    }

    [Fact]
    public async Task Giao_bai_khong_ton_tai_404_lop_rong_CLASS_EMPTY_MSG18_lop_archive_422()
    {
        var cls = await ClassWith(_instructor);
        var (ex, _) = Exercise("Bài A");

        Assert.Equal(ErrorCodes.NotFound, (await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(Guid.NewGuid(), null)))).Code);
        Assert.Equal("CLASS_EMPTY", (await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null)))).Code);

        await _classes.AddMembersAsync(_instructor.Id, cls.Id, new AddMembersRequest([_t1.Username]));
        await _classes.ArchiveAsync(_instructor.Id, cls.Id);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null)))).Code);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public async Task Han_nop_phai_o_tuong_lai_400_MSG31(int hours)
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, _) = Exercise("Bài A");

        var err = await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, Now.AddHours(hours))));

        Assert.Equal(ErrorCodes.ValidationFailed, err.Code);
        Assert.Contains(err.Details, d => d.Field == "dueAt");
        Assert.Empty(_store.ClassExercises);
    }

    [Fact]
    public async Task Giao_cung_phien_ban_hai_lan_409_sau_khi_huy_thi_mo_lai_dong_cu_va_khong_nhan_doi_enrollment()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, _) = Exercise("Bài A");
        var first = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null));

        Assert.Equal(ErrorCodes.Duplicate, (await Fails(() => _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null)))).Code);

        await _assign.CancelAsync(_instructor.Id, first.Id);
        var again = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, Now.AddDays(3)));

        Assert.Equal(first.Id, again.Id);
        Assert.Equal(ClassExerciseStatus.Open, again.Status);
        Assert.Equal(Now.AddDays(3), again.DueAt);
        Assert.Single(_store.ClassExercises);
        Assert.Single(_store.Enrollments);
    }

    [Fact]
    public async Task Hoc_vien_da_co_enrollment_cung_phien_ban_o_lop_khac_thi_dung_lai_khong_nhan_doi()
    {
        var c1 = await NewClass(_instructor, "Lớp 1");
        var c2 = await NewClass(_instructor, "Lớp 2");
        await _classes.AddMembersAsync(_instructor.Id, c1.Id, new AddMembersRequest([_t1.Username]));
        await _classes.AddMembersAsync(_instructor.Id, c2.Id, new AddMembersRequest([_t1.Username, _t2.Username]));
        var (ex, _) = Exercise("Bài A");

        await _assign.AssignAsync(_instructor.Id, c1.Id, new AssignExerciseRequest(ex.Id, null));
        await _assign.AssignAsync(_instructor.Id, c2.Id, new AssignExerciseRequest(ex.Id, null));

        Assert.Equal(2, _store.Enrollments.Count); // trainee01 một dòng, trainee02 một dòng (khoá duy nhất người + phiên bản + loại)
        Assert.Equal(1, _store.Enrollments.Count(e => e.UserId == _t1.Id));
    }

    [Fact]
    public async Task Bai_giao_dem_so_hoc_vien_dat()
    {
        var cls = await ClassWith(_instructor, _t1, _t2, _t3);
        var (ex, _) = Exercise("Bài A");
        var a = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null));
        // đếm theo lượt làm từ lúc giao (enrollment ASSIGNED dùng chung giữa các lớp): t1 đạt, t2 trượt, t3 đạt trước khi lớp giao
        void Attempt(User u, SessionOutcome outcome, DateTimeOffset at) => _store.Sessions.Add(new TrainingSession
        {
            EnrollmentId = _store.Enrollments.Single(e => e.UserId == u.Id).Id,
            Mode = EnrollmentType.Assigned,
            StartedAt = at,
            EndedAt = at.AddMinutes(10),
            Outcome = outcome,
            Score = 90,
            ClientVersion = "1.0.0",
        });
        var assignedAt = _store.ClassExercises.Single(c => c.Id == a.Id).CreatedAt;
        Attempt(_t1, SessionOutcome.Passed, assignedAt.AddHours(1));
        Attempt(_t2, SessionOutcome.Failed, assignedAt.AddHours(1));
        Attempt(_t3, SessionOutcome.Passed, assignedAt.AddHours(-1));

        var listed = Assert.Single(await _assign.ListAsync(_instructor.Id, cls.Id));

        Assert.Equal(a.Id, listed.Id);
        Assert.Equal(3, listed.TraineeCount);
        Assert.Equal(1, listed.PassedCount);
    }

    // ───────────────────────────── đổi hạn, huỷ (TC-ST-07, TC-F09-03)

    [Fact]
    public async Task Doi_han_nop_trong_tuong_lai_hoac_xoa_han_han_qua_khu_400_bai_da_huy_422()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, _) = Exercise("Bài A");
        var a = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, Now.AddDays(2)));

        Assert.Equal(Now.AddDays(5), (await _assign.UpdateAsync(_instructor.Id, a.Id, new UpdateAssignmentRequest(Now.AddDays(5)))).DueAt);
        Assert.Null((await _assign.UpdateAsync(_instructor.Id, a.Id, new UpdateAssignmentRequest(null))).DueAt);
        var past = await Fails(() => _assign.UpdateAsync(_instructor.Id, a.Id, new UpdateAssignmentRequest(Now.AddMinutes(-5))));
        Assert.Contains(past.Details, d => d.Field == "dueAt");

        await _assign.CancelAsync(_instructor.Id, a.Id);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _assign.UpdateAsync(_instructor.Id, a.Id, new UpdateAssignmentRequest(Now.AddDays(9))))).Code);
    }

    [Fact]
    public async Task Hoc_vien_o_ba_lop_cung_duoc_giao_mot_bai_lam_o_lop_nao_chi_tinh_cho_lop_do()
    {
        // Duy 28/11: 3 lớp giao cùng một bài, học viên ở cả 3 lớp → 3 thẻ; làm ở lớp A thì lớp B, C vẫn chưa làm
        var (exercise, _) = Exercise("Bài chung");
        var assignments = new List<AssignmentDto>();
        foreach (var name in new[] { "Lớp A", "Lớp B", "Lớp C" })
        {
            var c = await NewClass(_instructor, name);
            await _classes.AddMembersAsync(_instructor.Id, c.Id, new AddMembersRequest([_t1.Username]));
            assignments.Add(await _assign.AssignAsync(_instructor.Id, c.Id, new AssignExerciseRequest(exercise.Id, null)));
        }
        _store.Sessions.Add(new TrainingSession
        {
            EnrollmentId = _store.Enrollments.Single().Id,
            ClassExerciseId = assignments[0].Id,
            Mode = EnrollmentType.Assigned,
            StartedAt = Now.AddMinutes(5),
            EndedAt = Now.AddMinutes(15),
            Outcome = SessionOutcome.Passed,
            Score = 95,
            ClientVersion = "1.0.0",
        });

        var rows = await _assign.ListForTraineeAsync(_t1.Id);
        Assert.Equal(3, rows.Count);
        Assert.Equal(["Lớp A", "Lớp B", "Lớp C"], rows.Select(r => r.ClassName).Order().ToArray());
        Assert.Equal(EnrollmentStatus.Passed, rows.Single(r => r.AssignmentId == assignments[0].Id).Status);
        Assert.All(rows.Where(r => r.AssignmentId != assignments[0].Id), r => Assert.Equal(EnrollmentStatus.NotStarted, r.Status));

        var passed = new List<int>();
        foreach (var a in assignments)
            passed.Add(Assert.Single(await _assign.ListAsync(_instructor.Id, a.ClassId)).PassedCount);
        Assert.Equal([1, 0, 0], passed);
    }

    [Fact]
    public async Task Lop_khac_giao_lai_bai_da_lam_thi_hoc_vien_phai_lam_lai()
    {
        // Duy 27/11: làm rồi ở lớp A, lớp B giao lại cùng bài → /client/exercises không còn mang lượt / điểm cũ
        var a = await NewClass(_instructor, "Lớp A");
        await _classes.AddMembersAsync(_instructor.Id, a.Id, new AddMembersRequest([_t1.Username]));
        _store.Members.Single(m => m.ClassId == a.Id).JoinedAt = Now.AddDays(-4); // vào lớp trước khi làm bài
        var (exercise, _) = Exercise("Bài chung");
        var first = await _assign.AssignAsync(_instructor.Id, a.Id, new AssignExerciseRequest(exercise.Id, null));
        var assignedA = _store.ClassExercises.Single(c => c.Id == first.Id);
        assignedA.CreatedAt = Now.AddDays(-3);
        _store.Sessions.Add(new TrainingSession
        {
            EnrollmentId = _store.Enrollments.Single().Id,
            Mode = EnrollmentType.Assigned,
            StartedAt = Now.AddDays(-2),
            EndedAt = Now.AddDays(-2).AddMinutes(10),
            Outcome = SessionOutcome.Passed,
            Score = 95,
            ClientVersion = "1.0.0",
        });
        Assert.Equal(EnrollmentStatus.Passed, Assert.Single(await _assign.ListForTraineeAsync(_t1.Id)).Status);

        var b = await NewClass(_instructor, "Lớp B");
        await _classes.AddMembersAsync(_instructor.Id, b.Id, new AddMembersRequest([_t1.Username]));
        await _assign.AssignAsync(_instructor.Id, b.Id, new AssignExerciseRequest(exercise.Id, null));

        var rows = await _assign.ListForTraineeAsync(_t1.Id);
        Assert.Equal(EnrollmentStatus.Passed, rows.Single(r => r.ClassName == "Lớp A").Status);
        var row = rows.Single(r => r.ClassName == "Lớp B");
        Assert.Equal(EnrollmentStatus.NotStarted, row.Status);
        Assert.Equal(0, row.Attempts!.Count);
    }

    [Fact]
    public async Task ST07_Huy_bai_giao_OPEN_thanh_CANCELLED_khong_con_trong_danh_sach_hoc_vien_phien_da_lam_van_giu_TC_F09_03()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (ex, v) = Exercise("Bài A");
        var a = await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(ex.Id, null));
        var enrollment = _store.Enrollments.Single();
        (enrollment.AttemptCount, enrollment.BestScore) = (2, 88);
        var before = Assert.Single(await _assign.ListForTraineeAsync(_t1.Id));
        Assert.Equal(a.Id, before.AssignmentId);
        Assert.Equal(v.Id, before.ExerciseVersionId);

        var cancelled = await _assign.CancelAsync(_instructor.Id, a.Id);

        Assert.Equal(ClassExerciseStatus.Cancelled, cancelled.Status);
        Assert.Empty(await _assign.ListForTraineeAsync(_t1.Id));
        Assert.Same(enrollment, _store.Enrollments.Single()); // kết quả đã ghi giữ nguyên
        Assert.Equal((short?)88, enrollment.BestScore);
        Assert.Contains(_store.Audit, x => x.Action == "ASSIGNMENT_CANCELLED");
        Assert.Equal(0, (await _classes.GetAsync(_instructor.Id, cls.Id)).OpenAssignmentCount);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _assign.CancelAsync(_instructor.Id, a.Id))).Code);
    }

    [Fact]
    public async Task Danh_sach_bai_cua_hoc_vien_gom_ca_bai_o_lop_da_archive_va_chi_lop_minh_la_thanh_vien()
    {
        var cls = await ClassWith(_instructor, _t1);
        var (a, _) = Exercise("Bài A");
        var (b, _) = Exercise("Bài B", owner: _other);
        await _assign.AssignAsync(_instructor.Id, cls.Id, new AssignExerciseRequest(a.Id, Now.AddDays(1)));
        var other = await ClassWith(_other, _t2);
        await _assign.AssignAsync(_other.Id, other.Id, new AssignExerciseRequest(b.Id, null));
        await _classes.ArchiveAsync(_instructor.Id, cls.Id);

        var mine = Assert.Single(await _assign.ListForTraineeAsync(_t1.Id));
        Assert.Equal("Bài A", mine.ExerciseName);
        Assert.Equal("K18 - F16D - Ca sáng", mine.ClassName);
        Assert.Equal(Now.AddDays(1), mine.DueAt);
        Assert.Equal(EnrollmentStatus.NotStarted, mine.Status);
        Assert.Equal("Bài B", Assert.Single(await _assign.ListForTraineeAsync(_t2.Id)).ExerciseName);
    }

    [Fact]
    public async Task BR12_Instructor_khong_giao_doi_han_huy_bai_o_lop_nguoi_khac()
    {
        var theirs = await ClassWith(_other, _t1);
        var (ex, _) = Exercise("Bài A", VersionStatus.Published);
        var a = await _assign.AssignAsync(_other.Id, theirs.Id, new AssignExerciseRequest(ex.Id, null));

        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _assign.AssignAsync(_instructor.Id, theirs.Id, new AssignExerciseRequest(ex.Id, null)))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _assign.ListAsync(_instructor.Id, theirs.Id))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _assign.UpdateAsync(_instructor.Id, a.Id, new UpdateAssignmentRequest(null)))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _assign.CancelAsync(_instructor.Id, a.Id))).Code);

        Assert.Equal(ErrorCodes.NotFound, (await Fails(() => _assign.CancelAsync(_manager.Id, Guid.NewGuid()))).Code);
    }

    [Fact]
    public async Task Training_Manager_xem_duoc_bai_giao_moi_lop_nhung_chi_giao_doi_han_huy_o_lop_minh_tao()
    {
        var theirs = await ClassWith(_other, _t1);
        var mine = await ClassWith(_manager, _t2);
        var (ex, _) = Exercise("Bài A", VersionStatus.Published);
        var a = await _assign.AssignAsync(_other.Id, theirs.Id, new AssignExerciseRequest(ex.Id, null));

        // Hoàng 03/12: lớp người khác tạo → xem được, không giao / đổi hạn / huỷ
        Assert.Single(await _assign.ListAsync(_manager.Id, theirs.Id));
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _assign.AssignAsync(_manager.Id, theirs.Id, new AssignExerciseRequest(ex.Id, null)))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _assign.UpdateAsync(_manager.Id, a.Id, new UpdateAssignmentRequest(null)))).Code);
        Assert.Equal(ErrorCodes.Forbidden, (await Fails(() => _assign.CancelAsync(_manager.Id, a.Id))).Code);
        Assert.Equal(ClassExerciseStatus.Open, Row(a.Id).Status);

        // lớp của chính mình thì giao bình thường
        var own = await _assign.AssignAsync(_manager.Id, mine.Id, new AssignExerciseRequest(ex.Id, null));
        Assert.Equal(ClassExerciseStatus.Cancelled, (await _assign.CancelAsync(_manager.Id, own.Id)).Status);
    }

    /// <summary>Bộ sinh mã có kịch bản: nạp trước các mã để thử trùng; hết kịch bản thì sinh ngẫu nhiên thật.</summary>
    private sealed class SequenceCodes : IClassCodeGenerator
    {
        private readonly Queue<string> _queue = new();
        public void Enqueue(params string[] codes) { foreach (var c in codes) _queue.Enqueue(c); }
        public string Next() => _queue.Count > 0 ? _queue.Dequeue() : new RandomClassCodeGenerator().Next();
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
