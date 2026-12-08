using AGVS.BLL.Common;
using AGVS.BLL.Modules.Results;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Tests.Results;

// Viết trước, cài đặt ở BE-10 (#95): trang chủ Portal W-02 theo vai trò (schema Dashboard). Ô không thuộc vai trò để null.
public class DashboardServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 17, 8, 0, 0, TimeSpan.Zero);

    private readonly InMemoryStore _store = new InMemoryStore().WithReferenceData();
    private readonly DashboardService _sut;
    private readonly User _admin = new() { Username = "admin", FullName = "Quản trị", Role = UserRole.Admin, PasswordHash = "x" };
    private readonly User _mgr = new() { Username = "manager", FullName = "Lê Văn Quản", Role = UserRole.TrainingManager, PasswordHash = "x" };
    private readonly User _ins = new() { Username = "instructor", FullName = "Trần Thị Bình", Role = UserRole.Instructor, PasswordHash = "x" };
    private readonly User _ins2 = new() { Username = "instructor2", FullName = "Phạm Văn Cường", Role = UserRole.Instructor, PasswordHash = "x" };
    private readonly User _t1 = new() { Username = "trainee01", FullName = "Nguyễn Văn An", Role = UserRole.Trainee, PasswordHash = "x" };
    private readonly User _t2 = new() { Username = "trainee02", FullName = "Lê Thị Bảo", Role = UserRole.Trainee, PasswordHash = "x" };
    private readonly User _off = new() { Username = "old", FullName = "Đã nghỉ", Role = UserRole.Trainee, PasswordHash = "x", Status = UserStatus.Inactive };

    public DashboardServiceTests()
    {
        _store.Users.AddRange([_admin, _mgr, _ins, _ins2, _t1, _t2, _off]);
        _sut = new DashboardService(_store, _store, _store);

        var classA = Class("K18A01", _ins, _t1);
        var classB = Class("K18B01", _ins2, _t2);
        Class("K18C01", _ins, archived: true);
        var v1 = Version(_ins, "Bài nháp", VersionStatus.Draft);
        Version(_ins, "Bài bị trả", VersionStatus.Returned);
        Version(_ins2, "Bài chờ duyệt", VersionStatus.Pending);
        var published = Version(_mgr, "Bài đã publish", VersionStatus.Published);
        Version(_mgr, "Bài chờ duyệt 2", VersionStatus.Pending);
        Assign(classA, published);
        Assign(classB, published);
        _ = v1;

        // t1 đang tập; t1 có 1 phiên đã xong; t2 (lớp của ins2) có 1 phiên xong
        var e1 = Enrollment(_t1, published);
        Session(e1, Now.AddMinutes(-5), SessionOutcome.InProgress);
        Session(e1, Now.AddDays(-1), SessionOutcome.Passed);
        Session(Enrollment(_t2, published), Now.AddDays(-2), SessionOutcome.Failed);

        _store.Releases.Add(new Release
        {
            App = ReleaseApp.Simulator,
            Version = "1.2.0",
            FileName = "a",
            DownloadCount = 100,
            DownloadUrl = "u",
            Sha256 = new string('a', 64),
            ReleasedAt = Now.AddDays(-3),
            PublishedById = _admin.Id,
        });
        _store.Releases.Add(new Release
        {
            App = ReleaseApp.Launcher,
            Version = "9.9.9",
            FileName = "b",
            DownloadCount = 5,
            DownloadUrl = "u",
            Sha256 = new string('b', 64),
            ReleasedAt = Now.AddDays(-1),
            PublishedById = _admin.Id,
        });
    }

    private TrainingClass Class(string code, User instructor, User? member = null, bool archived = false)
    {
        var c = new TrainingClass { Code = code, Name = code, InstructorId = instructor.Id, Status = archived ? ClassStatus.Archived : ClassStatus.Active };
        _store.Classes.Add(c);
        if (member is not null) _store.Members.Add(new ClassMember { ClassId = c.Id, UserId = member.Id, AddedById = instructor.Id });
        return c;
    }

    private ExerciseVersion Version(User owner, string name, VersionStatus status)
    {
        var ex = new Exercise { OwnerId = owner.Id, Owner = owner, Code = $"EX-{_store.Exercises.Count + 1:D4}", Name = name };
        var v = new ExerciseVersion
        {
            ExerciseId = ex.Id,
            Exercise = ex,
            VersionNumber = 1,
            LearningObjective = "x",
            ReferenceProcedure = "x",
            Status = status,
        };
        v.Stages.Add(new ExerciseStage
        {
            VersionId = v.Id,
            StageNumber = 1,
            ScenarioId = _store.Scenarios[0].Id,
            RouteCode = "R",
            StartWeatherPresetId = _store.Presets[0].Id,
        });
        ex.Versions.Add(v);
        _store.Exercises.Add(ex);
        _store.Versions.Add(v);
        return v;
    }

    private void Assign(TrainingClass c, ExerciseVersion v) =>
        _store.ClassExercises.Add(new ClassExercise { ClassId = c.Id, VersionId = v.Id, AssignedById = c.InstructorId });

    private ExerciseEnrollment Enrollment(User u, ExerciseVersion v)
    {
        var e = new ExerciseEnrollment { UserId = u.Id, VersionId = v.Id, EnrollmentType = EnrollmentType.Assigned };
        _store.Enrollments.Add(e);
        return e;
    }

    private void Session(ExerciseEnrollment e, DateTimeOffset startedAt, SessionOutcome outcome, EnrollmentType mode = EnrollmentType.Assigned) =>
        _store.Sessions.Add(new TrainingSession
        {
            Id = Guid.CreateVersion7(),
            EnrollmentId = e.Id,
            Mode = mode,
            StartedAt = startedAt,
            Outcome = outcome,
            Score = outcome == SessionOutcome.InProgress ? null : (short)80,
            ClientVersion = "1.0.0",
        });

    [Fact]
    public async Task Admin_thay_so_tai_khoan_va_ban_client_moi_nhat()
    {
        var d = await _sut.GetAsync(_admin.Id);

        Assert.Equal(UserRole.Admin, d.Role);
        Assert.Equal(6, d.ActiveUserCount);
        Assert.Equal("1.2.0", d.PublishedClientVersion);
        Assert.Equal(5, d.LauncherDownloadCount); // chỉ tính Launcher, không cộng 100 lượt của Simulator
        Assert.Null(d.PendingReviewCount);
        Assert.Null(d.MyDraftCount);
        Assert.Null(d.InProgressSessionCount);
        Assert.Empty(d.RecentSessions);
    }

    [Fact]
    public async Task Giang_vien_thay_so_lieu_cua_minh_va_lop_minh()
    {
        var d = await _sut.GetAsync(_ins.Id);

        Assert.Equal(UserRole.Instructor, d.Role);
        Assert.Null(d.ActiveUserCount);
        Assert.Null(d.PendingReviewCount);
        Assert.Equal(1, d.MyDraftCount);
        Assert.Equal(1, d.MyReturnedCount);
        Assert.Equal(1, d.MyClassCount);
        Assert.Equal(1, d.OpenAssignmentCount);
        Assert.Equal(1, d.InProgressSessionCount);
        // Phiên đã xong của học viên lớp mình, không có phiên của lớp ins2
        var recent = Assert.Single(d.RecentSessions);
        Assert.Equal("trainee01", recent.TraineeUsername);
        Assert.Equal(SessionOutcome.Passed, recent.Outcome);
    }

    [Fact]
    public async Task Giang_vien_khong_thay_luot_tu_luyen_cua_hoc_vien_lop_minh_Training_Manager_thay()
    {
        // t1 (lớp của ins) tự luyện bài đã publish: một lượt mới xong, một lượt đang tập
        var practice = new ExerciseEnrollment { UserId = _t1.Id, VersionId = _store.Versions[3].Id, EnrollmentType = EnrollmentType.Practice };
        _store.Enrollments.Add(practice);
        Session(practice, Now.AddMinutes(-30), SessionOutcome.Passed, EnrollmentType.Practice);
        Session(practice, Now.AddMinutes(-2), SessionOutcome.InProgress, EnrollmentType.Practice);

        var ins = await _sut.GetAsync(_ins.Id);
        var recent = Assert.Single(ins.RecentSessions);
        Assert.Equal(EnrollmentType.Assigned, recent.Mode);
        Assert.Equal(1, ins.InProgressSessionCount);

        var mgr = await _sut.GetAsync(_mgr.Id);
        Assert.Equal(3, mgr.RecentSessions.Count);
        Assert.Equal(2, mgr.InProgressSessionCount);
    }

    [Fact]
    public async Task Training_Manager_thay_hang_cho_duyet_va_moi_lop()
    {
        var d = await _sut.GetAsync(_mgr.Id);

        Assert.Equal(UserRole.TrainingManager, d.Role);
        Assert.Equal(1, d.PendingReviewCount); // bài chờ duyệt của chính mình không tính (Duy 06/12)
        Assert.Equal(0, d.MyDraftCount);
        Assert.Equal(2, d.MyClassCount);
        Assert.Equal(2, d.OpenAssignmentCount);
        Assert.Equal(1, d.InProgressSessionCount);
        Assert.Equal(2, d.RecentSessions.Count);
        Assert.True(d.RecentSessions[0].StartedAt > d.RecentSessions[1].StartedAt);
    }

    [Fact]
    public async Task Nguoi_dung_khong_ton_tai_tra_401()
    {
        var ex = await Assert.ThrowsAsync<AppException>(() => _sut.GetAsync(Guid.NewGuid()));

        Assert.Equal(ErrorCodes.AuthRequired, ex.Code);
    }
}
