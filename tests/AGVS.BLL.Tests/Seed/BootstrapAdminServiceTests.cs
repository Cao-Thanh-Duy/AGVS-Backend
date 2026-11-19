using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Seed;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace AGVS.BLL.Tests.Seed;

public class BootstrapAdminServiceTests
{
    private readonly InMemoryStore _store = new();
    private readonly BcryptPasswordHasher _hasher = new();

    private BootstrapAdminService Sut(string password, string username = "admin") => new(
        _store, _store, _hasher,
        Options.Create(new BootstrapOptions { AdminUsername = username, AdminPassword = password }),
        NullLogger<BootstrapAdminService>.Instance);

    [Fact]
    public async Task CSDL_chua_co_admin_thi_tao_admin_phai_doi_mat_khau()
    {
        await Sut("TamThoi123").SeedAsync();

        var admin = Assert.Single(_store.Users);
        Assert.Equal("admin", admin.Username);
        Assert.Equal(UserRole.Admin, admin.Role);
        Assert.True(admin.MustChangePassword);
        Assert.True(_hasher.Verify("TamThoi123", admin.PasswordHash));
    }

    [Fact]
    public async Task Da_co_admin_thi_khong_tao_them_va_khong_doi_mat_khau()
    {
        var hash = _hasher.Hash("CuCu1234");
        _store.Users.Add(new User { Username = "quantri", FullName = "Quản trị", Role = UserRole.Admin, PasswordHash = hash });

        await Sut("TamThoi123").SeedAsync();

        var only = Assert.Single(_store.Users);
        Assert.Equal(hash, only.PasswordHash);
    }

    [Fact]
    public async Task Khong_dat_mat_khau_thi_khong_lam_gi()
    {
        await Sut("").SeedAsync();
        Assert.Empty(_store.Users);
    }

    [Fact]
    public async Task Ten_da_co_nhung_khong_phai_admin_thi_bo_qua()
    {
        _store.Users.Add(new User { Username = "admin", FullName = "Học viên", Role = UserRole.Trainee, PasswordHash = _hasher.Hash("Abc12345") });

        await Sut("TamThoi123").SeedAsync();

        Assert.Equal(UserRole.Trainee, Assert.Single(_store.Users).Role);
    }
}
