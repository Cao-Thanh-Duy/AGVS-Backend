using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Seed;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace AGVS.BLL.Tests.Seed;

public class DevSeedServiceTests
{
    private readonly InMemoryStore _store = new();
    private readonly BcryptPasswordHasher _hasher = new();

    private DevSeedService Sut(SeedOptions options) => new(
        _store, _store, _store, _store, _hasher, Options.Create(options), TimeProvider.System,
        NullLogger<DevSeedService>.Instance);

    private static SeedOptions Demo(string password = "Abc12345") => new() { Enabled = true, DemoPassword = password };

    [Fact]
    public async Task Mac_dinh_tao_4_tai_khoan_admin_manager_instructor_trainee()
    {
        await Sut(Demo()).SeedAsync();

        Assert.Equal(["admin", "manager", "instructor", "trainee"], _store.Users.Select(u => u.Username));
        Assert.All(_store.Users, u => Assert.Null(u.Email));
        Assert.Single(_store.Classes);
    }

    [Fact]
    public async Task Dat_ten_va_email_tung_tai_khoan_theo_cau_hinh()
    {
        var options = Demo("Agvs123aA@");
        options.Admin = new() { Username = "admin_01", Email = "admin_01@admin.agvs.vn" };
        options.Manager = new() { Username = "manager_01", Email = "manager_01@manager.agvs.vn" };
        options.Instructor = new() { Username = "Instructor_01", Email = "instructor_01@Instructor.agvs.vn" };
        options.Trainee = new() { Username = "trainee_01", Email = "trainee_01@trainee.agvs.vn" };

        await Sut(options).SeedAsync();

        var byRole = _store.Users.ToDictionary(u => u.Role);
        Assert.Equal("admin_01", byRole[UserRole.Admin].Username);
        Assert.Equal("manager_01@manager.agvs.vn", byRole[UserRole.TrainingManager].Email);
        // tên đăng nhập và email lưu chữ thường
        Assert.Equal("instructor_01", byRole[UserRole.Instructor].Username);
        Assert.Equal("instructor_01@instructor.agvs.vn", byRole[UserRole.Instructor].Email);
        Assert.All(_store.Users, u => Assert.True(_hasher.Verify("Agvs123aA@", u.PasswordHash)));
        // bản Launcher mẫu gắn người đăng là admin theo tên mới
        Assert.Equal("admin_01", Assert.Single(_store.Releases).PublishedBy.Username);
    }

    [Theory]
    [InlineData("admin_01@admin.agvs.vn")]
    [InlineData("ab")]
    [InlineData("ten co dau cach")]
    public async Task Ten_dang_nhap_sai_luat_BR04_thi_dung_khoi_dong(string username)
    {
        var options = Demo();
        options.Admin = new() { Username = username };

        await Assert.ThrowsAsync<InvalidOperationException>(() => Sut(options).SeedAsync());
        Assert.Empty(_store.Users);
    }

    [Fact]
    public async Task Email_sai_hoac_trung_ten_thi_dung_khoi_dong()
    {
        var badEmail = Demo();
        badEmail.Trainee = new() { Username = "trainee_01", Email = "khong-phai-email" };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sut(badEmail).SeedAsync());

        var duplicate = Demo();
        duplicate.Manager = new() { Username = "ADMIN" };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sut(duplicate).SeedAsync());
        Assert.Empty(_store.Users);
    }

    [Fact]
    public async Task Da_co_nguoi_dung_thi_khong_tao_them()
    {
        _store.Users.Add(new User { Username = "quantri", FullName = "Quản trị", Role = UserRole.Admin, PasswordHash = _hasher.Hash("CuCu1234") });

        await Sut(Demo()).SeedAsync();

        Assert.Single(_store.Users);
    }
}
