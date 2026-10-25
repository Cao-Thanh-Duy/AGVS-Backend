using AGVS.BLL.Common;
using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Auth.Dtos;
using AGVS.BLL.Modules.Auth.Validators;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace AGVS.BLL.Tests.Auth;

public class AuthServiceTests
{
    private const string Password = "Agvs@123";
    private readonly FakeStore _store = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        var hasher = new BcryptPasswordHasher();
        var jwt = Options.Create(new JwtOptions { SigningKey = new string('k', 40) });
        var hash = hasher.Hash(Password);
        _store.Users.Add(new User { Username = "trainee", FullName = "Nguyễn Văn An", Role = UserRole.Trainee, PasswordHash = hash });
        _store.Users.Add(new User { Username = "admin", FullName = "Quản trị", Role = UserRole.Admin, PasswordHash = hash });
        _store.Users.Add(new User { Username = "instructor", FullName = "Trần Thị Bình", Role = UserRole.Instructor, PasswordHash = hash });
        _store.Users.Add(new User { Username = "locked", FullName = "Bị khoá", Role = UserRole.Trainee, PasswordHash = hash, IsActive = false });

        _sut = new AuthService(
            _store, _store, _store,
            new TokenService(jwt, TimeProvider.System),
            hasher,
            new LoginRequestValidator(),
            new RefreshRequestValidator(),
            jwt,
            TimeProvider.System,
            NullLogger<AuthService>.Instance);
    }

    [Fact]
    public async Task Login_trainee_qua_launcher_tra_token()
    {
        var res = await _sut.LoginAsync(new LoginRequest("Trainee", Password, AuthClients.Launcher));

        Assert.False(string.IsNullOrEmpty(res.AccessToken));
        Assert.Equal(UserRole.Trainee, res.User.Role);
        Assert.Single(_store.Tokens);
        Assert.NotEqual(res.RefreshToken, _store.Tokens[0].TokenHash); // CSDL chỉ giữ hash
    }

    [Fact]
    public async Task Sai_mat_khau_tra_AUTH_INVALID()
    {
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.LoginAsync(new LoginRequest("trainee", "sai", AuthClients.Launcher)));
        Assert.Equal(ErrorCodes.AuthInvalid, ex.Code);
    }

    [Fact]
    public async Task Ten_khong_ton_tai_cung_tra_AUTH_INVALID()
    {
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.LoginAsync(new LoginRequest("khong-co", Password, AuthClients.Launcher)));
        Assert.Equal(ErrorCodes.AuthInvalid, ex.Code);
    }

    [Theory]
    [InlineData("instructor")]
    [InlineData("trainee")]
    public async Task Launcher_cho_phep_vai_tro_CLIENT_ACCESS(string username)
    {
        var res = await _sut.LoginAsync(new LoginRequest(username, Password, AuthClients.Launcher));
        Assert.False(string.IsNullOrEmpty(res.AccessToken));
    }

    [Theory]
    [InlineData("admin", AuthClients.Launcher)]
    [InlineData("trainee", AuthClients.Portal)]
    public async Task Sai_vai_tro_theo_client_tra_AUTH_ROLE_NOT_ALLOWED(string username, string client)
    {
        var ex = await Assert.ThrowsAsync<AppException>(() => _sut.LoginAsync(new LoginRequest(username, Password, client)));
        Assert.Equal(ErrorCodes.AuthRoleNotAllowed, ex.Code);
        Assert.Equal(AppErrorKind.Forbidden, ex.Kind);
    }

    [Fact]
    public async Task Tai_khoan_bi_khoa_tra_AUTH_ACCOUNT_DISABLED()
    {
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.LoginAsync(new LoginRequest("locked", Password, AuthClients.Launcher)));
        Assert.Equal(ErrorCodes.AuthAccountDisabled, ex.Code);
    }

    [Fact]
    public async Task Thieu_truong_tra_VALIDATION_FAILED_kem_chi_tiet()
    {
        var ex = await Assert.ThrowsAsync<AppException>(() => _sut.LoginAsync(new LoginRequest("", "", "web")));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "username");
        Assert.Contains(ex.Details, d => d.Field == "client");
    }

    [Fact]
    public async Task Refresh_xoay_vong_va_token_cu_het_dung_duoc()
    {
        var login = await _sut.LoginAsync(new LoginRequest("trainee", Password, AuthClients.Launcher));

        var refreshed = await _sut.RefreshAsync(new RefreshRequest(login.RefreshToken));

        Assert.NotEqual(login.RefreshToken, refreshed.RefreshToken);
        Assert.NotNull(_store.Tokens[0].RevokedAt);
        Assert.NotNull(_store.Tokens[0].ReplacedByHash);
    }

    [Fact]
    public async Task Dung_lai_refresh_token_cu_thu_hoi_moi_phien()
    {
        var login = await _sut.LoginAsync(new LoginRequest("trainee", Password, AuthClients.Launcher));
        await _sut.RefreshAsync(new RefreshRequest(login.RefreshToken));

        var ex = await Assert.ThrowsAsync<AppException>(() => _sut.RefreshAsync(new RefreshRequest(login.RefreshToken)));

        Assert.Equal(ErrorCodes.AuthRefreshInvalid, ex.Code);
        Assert.All(_store.Tokens, t => Assert.NotNull(t.RevokedAt));
    }

    [Fact]
    public async Task Logout_thu_hoi_token_va_goi_lai_khong_loi()
    {
        var login = await _sut.LoginAsync(new LoginRequest("trainee", Password, AuthClients.Launcher));

        await _sut.LogoutAsync(new LogoutRequest(login.RefreshToken));
        await _sut.LogoutAsync(new LogoutRequest(login.RefreshToken));

        Assert.NotNull(_store.Tokens[0].RevokedAt);
    }

    /// <summary>Kho giả trong bộ nhớ thay cho DAL — test BLL không cần CSDL.</summary>
    private sealed class FakeStore : IUserRepository, IRefreshTokenRepository, IUnitOfWork
    {
        public List<User> Users { get; } = [];
        public List<RefreshToken> Tokens { get; } = [];

        public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            Task.FromResult(Users.FirstOrDefault(u => u.Id == id));

        public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
            Task.FromResult(Users.FirstOrDefault(u => u.Username == username.Trim().ToLowerInvariant()));

        public Task<bool> AnyAsync(CancellationToken ct = default) => Task.FromResult(Users.Count > 0);

        public void Add(User user) => Users.Add(user);

        public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default)
        {
            var t = Tokens.FirstOrDefault(x => x.TokenHash == tokenHash);
            if (t is not null) t.User = Users.First(u => u.Id == t.UserId);
            return Task.FromResult(t);
        }

        public Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken ct = default)
        {
            foreach (var t in Tokens.Where(t => t.UserId == userId && t.RevokedAt is null)) t.RevokedAt = now;
            return Task.CompletedTask;
        }

        public void Add(RefreshToken token) => Tokens.Add(token);

        public Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(0);
    }
}
