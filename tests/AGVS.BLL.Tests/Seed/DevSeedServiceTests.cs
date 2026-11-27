using AGVS.BLL.Common;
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
        _store, _store, _hasher, Options.Create(options), TimeProvider.System, NullLogger<DevSeedService>.Instance);

    private static SeedOptions Demo(string password = "Abc12345") => new() { Enabled = true, DemoPassword = password };

    [Fact]
    public async Task Tao_5_tai_khoan_nhom_dung_ten_vai_tro_va_mat_khau()
    {
        await Sut(Demo("Agvs123aA@")).SeedAsync();

        Assert.Equal(["AGVS.Admin", "AGVS.CT-Duy", "AGVS.TM-Hoang", "AGVS.NQ-Lanh", "AGVS.HNT-An"], _store.Users.Select(u => u.Username));
        var byName = _store.Users.ToDictionary(u => u.Username);
        Assert.Equal(UserRole.Admin, byName["AGVS.Admin"].Role);
        Assert.Equal(UserRole.TrainingManager, byName["AGVS.CT-Duy"].Role);
        Assert.Equal(UserRole.Instructor, byName["AGVS.TM-Hoang"].Role);
        Assert.Equal(UserRole.Trainee, byName["AGVS.HNT-An"].Role);
        Assert.Equal("caothanhduy295@gmail.com", byName["AGVS.CT-Duy"].Email);
        // tài khoản demo không bị bắt đổi mật khẩu; tên đúng luật BR-04 mới
        Assert.All(_store.Users, u => Assert.False(u.MustChangePassword));
        Assert.All(_store.Users, u => Assert.Matches(AccountRules.UsernamePattern(), u.Username));
        Assert.All(_store.Users, u => Assert.True(_hasher.Verify("Agvs123aA@", u.PasswordHash)));
    }

    [Fact]
    public async Task Thieu_mat_khau_demo_thi_dung_khoi_dong()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sut(Demo("")).SeedAsync());
        Assert.Empty(_store.Users);
    }

    [Fact]
    public async Task Tat_seed_hoac_da_co_nguoi_dung_thi_khong_tao()
    {
        await Sut(new SeedOptions { Enabled = false, DemoPassword = "Abc12345" }).SeedAsync();
        Assert.Empty(_store.Users);

        _store.Users.Add(new User { Username = "quantri", FullName = "Quản trị", Role = UserRole.Admin, PasswordHash = _hasher.Hash("CuCu1234") });
        await Sut(Demo()).SeedAsync();
        Assert.Single(_store.Users);
    }
}

public class UsernameGeneratorTests
{
    [Theory]
    [InlineData("Cao Thành Duy", "AGVS.CT-Duy")]
    [InlineData("Hoàng Nguyễn Thái An", "AGVS.HNT-An")]
    [InlineData("Lê Na", "AGVS.L-Na")]
    [InlineData("Madonna", "AGVS.Madonna")]
    [InlineData("Tôn Nữ Hoàng Thị Minh Khai", "AGVS.TNHT-Khai")]
    [InlineData("Đặng Thị Ánh", "AGVS.DT-Anh")]
    [InlineData("  cao   thành DUY ", "AGVS.CT-Duy")]
    [InlineData("Lê Jean-Pierre", "AGVS.L-JeanPierre")]
    [InlineData("Nguyễn Văn A", "AGVS.NV-A")]
    public void Sinh_ten_tu_ho_ten(string fullName, string expected) => Assert.Equal(expected, UsernameGenerator.Base(fullName));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("!!! ...")]
    public void Ho_ten_khong_co_chu_thi_khong_sinh(string fullName) => Assert.Null(UsernameGenerator.Base(fullName));

    [Fact]
    public void Ten_rat_dai_van_trong_32_ky_tu_va_dung_luat()
    {
        var name = UsernameGenerator.Base("Nguyễn Văn Abcdefghijklmnopqrstuvwxyz")!;
        Assert.True(name.Length <= 30);
        Assert.Matches(AccountRules.UsernamePattern(), name);
    }

    [Fact]
    public void Trung_ten_thi_them_so_khong_phan_biet_hoa_thuong()
    {
        Assert.Equal("AGVS.CT-Duy", UsernameGenerator.NextAvailable("AGVS.CT-Duy", ["AGVS.CT-Duyen"]));
        Assert.Equal("AGVS.CT-Duy2", UsernameGenerator.NextAvailable("AGVS.CT-Duy", ["agvs.ct-duy"]));
        Assert.Equal("AGVS.CT-Duy3", UsernameGenerator.NextAvailable("AGVS.CT-Duy", ["AGVS.CT-Duy", "AGVS.CT-DUY2"]));
    }
}
