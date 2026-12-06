using AGVS.BLL.Common;
using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Auth.Dtos;
using AGVS.BLL.Modules.Auth.Validators;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace AGVS.BLL.Tests.Auth;

public class AuthServiceTests
{
    private const string Password = "Agvs@123";
    private readonly InMemoryStore _store = new();
    private readonly ManualClock _clock = new(new DateTimeOffset(2026, 10, 25, 8, 0, 0, TimeSpan.Zero));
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
            _store, _store, _store, _store,
            new AuditTrail(_store, _clock),
            new TokenService(jwt, _clock),
            hasher,
            new LoginRequestValidator(),
            new RefreshRequestValidator(),
            new ExchangeTicketRequestValidator(),
            new ChangePasswordRequestValidator(),
            jwt,
            _clock,
            NullLogger<AuthService>.Instance);
    }

    private User UserOf(string name) => _store.Users.Single(u => u.Username == name);

    private Task<AuthResult> Login(string user, string client = AuthClients.Launcher) =>
        _sut.LoginAsync(new LoginRequest(user, Password, client));

    private static CallerIdentity Caller(User u, string client, Guid sid) => new(u.Id, client, sid);

    // ───────────────────────────── đăng nhập cơ bản

    [Fact]
    public async Task Login_trainee_qua_launcher_tra_token()
    {
        var res = await _sut.LoginAsync(new LoginRequest("Trainee", Password, AuthClients.Launcher));

        Assert.False(string.IsNullOrEmpty(res.Tokens.AccessToken));
        Assert.Equal(UserRole.Trainee, res.Tokens.User.Role);
        Assert.Single(_store.Tokens);
        Assert.NotEqual(res.Tokens.RefreshToken, _store.Tokens[0].TokenHash); // CSDL chỉ giữ hash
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
        var ex = await Assert.ThrowsAsync<AppException>(() => Login("khong-co"));
        Assert.Equal(ErrorCodes.AuthInvalid, ex.Code);
    }

    [Theory]
    [InlineData("instructor")]
    [InlineData("trainee")]
    public async Task Launcher_cho_phep_vai_tro_CLIENT_ACCESS(string username)
    {
        var res = await Login(username);
        Assert.False(string.IsNullOrEmpty(res.Tokens.AccessToken));
    }

    [Theory]
    [InlineData("admin", AuthClients.Launcher)]
    [InlineData("trainee", AuthClients.Portal)]
    public async Task Sai_vai_tro_theo_client_tra_AUTH_ROLE_NOT_ALLOWED(string username, string client)
    {
        var ex = await Assert.ThrowsAsync<AppException>(() => Login(username, client));
        Assert.Equal(ErrorCodes.AuthRoleNotAllowed, ex.Code);
        Assert.Equal(AppErrorKind.Forbidden, ex.Kind);
    }

    [Fact]
    public async Task Tai_khoan_bi_vo_hieu_tra_AUTH_ACCOUNT_DISABLED()
    {
        var ex = await Assert.ThrowsAsync<AppException>(() => Login("locked"));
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

    // ───────────────────────────── BR-01 khoá tài khoản

    [Fact]
    public async Task Sai_5_lan_trong_15_phut_khoa_ca_Portal_lan_Launcher()
    {
        for (var i = 0; i < 4; i++)
            await Assert.ThrowsAsync<AppException>(() => _sut.LoginAsync(new LoginRequest("instructor", "sai", AuthClients.Portal)));
        await Assert.ThrowsAsync<AppException>(() => _sut.LoginAsync(new LoginRequest("instructor", "sai", AuthClients.Launcher)));

        // Đúng mật khẩu cũng bị chặn khi đang khoá, ở cả hai client
        var ex = await Assert.ThrowsAsync<AppException>(() => Login("instructor", AuthClients.Portal));
        Assert.Equal(ErrorCodes.AuthAccountLocked, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "lockedUntil");
        Assert.Equal(ErrorCodes.AuthAccountLocked, (await Assert.ThrowsAsync<AppException>(() => Login("instructor"))).Code);

        _clock.Advance(TimeSpan.FromMinutes(15));
        var ok = await Login("instructor");
        Assert.False(string.IsNullOrEmpty(ok.Tokens.AccessToken));
        Assert.Equal(0, UserOf("instructor").FailedLoginCount);
    }

    [Fact]
    public async Task Sai_rai_rac_qua_15_phut_khong_khoa()
    {
        for (var i = 0; i < 4; i++)
            await Assert.ThrowsAsync<AppException>(() => _sut.LoginAsync(new LoginRequest("trainee", "sai", AuthClients.Launcher)));
        _clock.Advance(TimeSpan.FromMinutes(16));
        await Assert.ThrowsAsync<AppException>(() => _sut.LoginAsync(new LoginRequest("trainee", "sai", AuthClients.Launcher)));

        Assert.Null(UserOf("trainee").LockedUntil);
        await Login("trainee");
    }

    // ───────────────────────────── refresh, BR-02 phiên 8 giờ

    [Fact]
    public async Task Refresh_xoay_vong_va_token_cu_het_dung_duoc()
    {
        var login = await Login("trainee");

        var refreshed = await _sut.RefreshAsync(new RefreshRequest(login.Tokens.RefreshToken!));

        Assert.NotEqual(login.Tokens.RefreshToken, refreshed.Tokens.RefreshToken);
        Assert.NotNull(_store.Tokens[0].RevokedAt);
        Assert.NotNull(_store.Tokens[0].ReplacedByHash);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Refresh_khong_co_token_tra_AUTH_REFRESH_INVALID_khong_phai_VALIDATION_FAILED(string token)
    {
        // Portal tải trang khi chưa đăng nhập: không có cookie agvs_rt → 401 theo hợp đồng, không phải 400
        var ex = await Assert.ThrowsAsync<AppException>(() => _sut.RefreshAsync(new RefreshRequest(token)));

        Assert.Equal(ErrorCodes.AuthRefreshInvalid, ex.Code);
        Assert.Equal(AppErrorKind.Unauthorized, ex.Kind);
    }

    [Fact]
    public async Task Dung_lai_refresh_token_cu_thu_hoi_moi_phien()
    {
        var login = await Login("trainee");
        await _sut.RefreshAsync(new RefreshRequest(login.Tokens.RefreshToken!));

        var ex = await Assert.ThrowsAsync<AppException>(() => _sut.RefreshAsync(new RefreshRequest(login.Tokens.RefreshToken!)));

        Assert.Equal(ErrorCodes.AuthRefreshInvalid, ex.Code);
        Assert.All(_store.Tokens, t => Assert.NotNull(t.RevokedAt));
    }

    [Fact]
    public async Task Refresh_khong_vuot_qua_8_gio_tu_luc_dang_nhap()
    {
        var login = await Login("trainee");
        _clock.Advance(TimeSpan.FromHours(7));
        var r1 = await _sut.RefreshAsync(new RefreshRequest(login.Tokens.RefreshToken!));
        Assert.Equal(login.SessionEndsAt, r1.SessionEndsAt); // xoay vòng không gia hạn phiên

        _clock.Advance(TimeSpan.FromHours(1));
        var ex = await Assert.ThrowsAsync<AppException>(() => _sut.RefreshAsync(new RefreshRequest(r1.Tokens.RefreshToken!)));
        Assert.Equal(ErrorCodes.AuthRefreshInvalid, ex.Code);
    }

    [Fact]
    public async Task Logout_thu_hoi_token_va_goi_lai_khong_loi()
    {
        var login = await Login("trainee");

        await _sut.LogoutAsync(new LogoutRequest(login.Tokens.RefreshToken!));
        await _sut.LogoutAsync(new LogoutRequest(login.Tokens.RefreshToken!));

        Assert.NotNull(_store.Tokens[0].RevokedAt);
        Assert.Null(UserOf("trainee").LauncherSessionId);
    }

    // ───────────────────────────── BR-43 một phiên Launcher

    [Fact]
    public async Task Dang_nhap_Launcher_may_khac_thay_phien_cu()
    {
        var first = await Login("instructor");
        var portal = await Login("instructor", AuthClients.Portal);
        var second = await Login("instructor");

        var ex = await Assert.ThrowsAsync<AppException>(() => _sut.RefreshAsync(new RefreshRequest(first.Tokens.RefreshToken!)));
        Assert.Equal(ErrorCodes.AuthSessionReplaced, ex.Code);

        // Phiên Portal và phiên Launcher mới vẫn dùng được
        await _sut.RefreshAsync(new RefreshRequest(portal.Tokens.RefreshToken!));
        await _sut.RefreshAsync(new RefreshRequest(second.Tokens.RefreshToken!));
    }

    [Fact]
    public async Task Access_token_cua_phien_Launcher_cu_bi_tu_choi_moi_request()
    {
        await Login("instructor", AuthClients.Portal);
        await Login("instructor");
        var user = UserOf("instructor");
        var oldSid = user.LauncherSessionId!.Value;
        var portalSid = _store.Tokens.Single(t => t.Client == AuthClients.Portal).SessionId;
        await Login("instructor");

        var code = (await _sut.ValidateAccessAsync(Caller(user, AuthClients.Launcher, oldSid), _clock.GetUtcNow())).RejectCode;
        Assert.Equal(ErrorCodes.AuthSessionReplaced, code);
        Assert.Null((await _sut.ValidateAccessAsync(Caller(user, AuthClients.Launcher, user.LauncherSessionId!.Value), _clock.GetUtcNow())).RejectCode);
        // Phiên Portal không bị ảnh hưởng khi phiên Launcher bị thay
        Assert.Null((await _sut.ValidateAccessAsync(Caller(user, AuthClients.Portal, portalSid), _clock.GetUtcNow())).RejectCode);
    }

    [Fact]
    public async Task SR29_Dang_xuat_Portal_thi_access_token_cung_phien_bi_tu_choi_ngay()
    {
        var first = await Login("instructor", AuthClients.Portal);
        var second = await Login("instructor", AuthClients.Portal);
        var user = UserOf("instructor");
        var sid1 = _store.Tokens[0].SessionId; // phiên của lần đăng nhập đầu
        var sid2 = _store.Tokens[1].SessionId;
        Assert.NotEqual(sid1, sid2);

        // Xoay vòng refresh vẫn giữ phiên dùng được
        var rotated = await _sut.RefreshAsync(new RefreshRequest(first.Tokens.RefreshToken!));
        Assert.Null((await _sut.ValidateAccessAsync(Caller(user, AuthClients.Portal, sid1), _clock.GetUtcNow())).RejectCode);

        await _sut.LogoutAsync(new LogoutRequest(rotated.Tokens.RefreshToken!));

        Assert.Equal(ErrorCodes.AuthRequired,
            (await _sut.ValidateAccessAsync(Caller(user, AuthClients.Portal, sid1), _clock.GetUtcNow())).RejectCode);
        // Phiên Portal khác (trình duyệt khác) vẫn dùng được
        Assert.Null((await _sut.ValidateAccessAsync(Caller(user, AuthClients.Portal, sid2), _clock.GetUtcNow())).RejectCode);
        Assert.NotNull(second);
    }

    [Fact]
    public async Task SR29_Phien_Portal_qua_8_gio_thi_access_token_bi_tu_choi()
    {
        await Login("instructor", AuthClients.Portal);
        var user = UserOf("instructor");
        var sid = _store.Tokens.Single(t => t.Client == AuthClients.Portal).SessionId;

        _clock.Advance(TimeSpan.FromHours(8) + TimeSpan.FromMinutes(1));
        Assert.Equal(ErrorCodes.AuthRequired,
            (await _sut.ValidateAccessAsync(Caller(user, AuthClients.Portal, sid), _clock.GetUtcNow())).RejectCode);
    }

    // ───────────────────────────── vé mở Unity

    [Fact]
    public async Task Ve_mo_Unity_doi_duoc_mot_lan_va_cung_phien_Launcher()
    {
        await Login("trainee");
        var user = UserOf("trainee");
        var sid = user.LauncherSessionId!.Value;

        var ticket = await _sut.CreateLaunchTicketAsync(Caller(user, AuthClients.Launcher, sid));
        Assert.StartsWith("lt_", ticket.Ticket);

        var unity = await _sut.ExchangeTicketAsync(new ExchangeTicketRequest(ticket.Ticket));
        Assert.Equal(AuthClients.Simulator, unity.Client);
        Assert.Contains(_store.Tokens, t => t.Client == AuthClients.Simulator && t.SessionId == sid);

        var again = await Assert.ThrowsAsync<AppException>(() => _sut.ExchangeTicketAsync(new ExchangeTicketRequest(ticket.Ticket)));
        Assert.Equal(ErrorCodes.AuthTicketInvalid, again.Code);
    }

    [Fact]
    public async Task Ve_qua_60_giay_bi_tu_choi()
    {
        await Login("trainee");
        var user = UserOf("trainee");
        var ticket = await _sut.CreateLaunchTicketAsync(Caller(user, AuthClients.Launcher, user.LauncherSessionId!.Value));

        _clock.Advance(TimeSpan.FromSeconds(61));
        var ex = await Assert.ThrowsAsync<AppException>(() => _sut.ExchangeTicketAsync(new ExchangeTicketRequest(ticket.Ticket)));
        Assert.Equal(ErrorCodes.AuthTicketInvalid, ex.Code);
    }

    [Fact]
    public async Task Portal_khong_xin_duoc_ve()
    {
        var res = await Login("instructor", AuthClients.Portal);
        var user = UserOf("instructor");
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.CreateLaunchTicketAsync(Caller(user, AuthClients.Portal, Guid.NewGuid())));
        Assert.Equal(ErrorCodes.Forbidden, ex.Code);
        Assert.NotNull(res);
    }

    [Fact]
    public async Task Dang_nhap_may_khac_lam_Unity_cu_mat_phien_va_ve_cu_vo_hieu()
    {
        await Login("trainee");
        var user = UserOf("trainee");
        var sid = user.LauncherSessionId!.Value;
        var t1 = await _sut.CreateLaunchTicketAsync(Caller(user, AuthClients.Launcher, sid));
        var unity = await _sut.ExchangeTicketAsync(new ExchangeTicketRequest(t1.Ticket));
        var t2 = await _sut.CreateLaunchTicketAsync(Caller(user, AuthClients.Launcher, sid));

        await Login("trainee"); // máy khác

        Assert.Equal(ErrorCodes.AuthSessionReplaced,
            (await Assert.ThrowsAsync<AppException>(() => _sut.RefreshAsync(new RefreshRequest(unity.Tokens.RefreshToken!)))).Code);
        Assert.Equal(ErrorCodes.AuthSessionReplaced,
            (await Assert.ThrowsAsync<AppException>(() => _sut.ExchangeTicketAsync(new ExchangeTicketRequest(t2.Ticket)))).Code);
    }

    // ───────────────────────────── đổi mật khẩu

    [Fact]
    public async Task Doi_mat_khau_thu_hoi_phien_khac_va_giu_phien_hien_tai()
    {
        var portal = await Login("instructor", AuthClients.Portal);
        await Login("instructor");
        var user = UserOf("instructor");
        user.MustChangePassword = true;
        var oldIssuedAt = _clock.GetUtcNow();
        _clock.Advance(TimeSpan.FromSeconds(5));

        var res = await _sut.ChangePasswordAsync(
            Caller(user, AuthClients.Launcher, user.LauncherSessionId!.Value), new ChangePasswordRequest(Password, "MoiMoi123"));

        Assert.False(res.Tokens.User.MustChangePassword);
        Assert.Equal(ErrorCodes.AuthRefreshInvalid,
            (await Assert.ThrowsAsync<AppException>(() => _sut.RefreshAsync(new RefreshRequest(portal.Tokens.RefreshToken!)))).Code);
        Assert.Equal(ErrorCodes.AuthRequired,
            (await _sut.ValidateAccessAsync(Caller(user, AuthClients.Portal, Guid.NewGuid()), oldIssuedAt)).RejectCode);
        Assert.Null((await _sut.ValidateAccessAsync(Caller(user, AuthClients.Launcher, user.LauncherSessionId!.Value), _clock.GetUtcNow())).RejectCode);
        await _sut.RefreshAsync(new RefreshRequest(res.Tokens.RefreshToken!));
        await _sut.LoginAsync(new LoginRequest("instructor", "MoiMoi123", AuthClients.Portal));
    }

    [Theory]
    [InlineData(Password, "ngan1A")]
    [InlineData(Password, "khongcoso")]  // BR-05: thiếu chữ số
    [InlineData(Password, "12345678")]   // BR-05: thiếu chữ cái
    [InlineData(Password, Password)]
    public async Task Mat_khau_moi_yeu_tra_VALIDATION_FAILED(string current, string next)
    {
        await Login("trainee");
        var user = UserOf("trainee");
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.ChangePasswordAsync(Caller(user, AuthClients.Launcher, user.LauncherSessionId!.Value), new ChangePasswordRequest(current, next)));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
    }

    [Fact]
    public async Task Mat_khau_chi_chu_thuong_va_so_hop_le_theo_BR05()
    {
        await Login("trainee");
        var user = UserOf("trainee");
        var res = await _sut.ChangePasswordAsync(Caller(user, AuthClients.Launcher, user.LauncherSessionId!.Value), new ChangePasswordRequest(Password, "khongcohoa123"));
        Assert.False(string.IsNullOrEmpty(res.Tokens.AccessToken));
    }

    [Fact]
    public async Task Sai_mat_khau_hien_tai_tra_AUTH_INVALID()
    {
        await Login("trainee");
        var user = UserOf("trainee");
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.ChangePasswordAsync(Caller(user, AuthClients.Launcher, user.LauncherSessionId!.Value), new ChangePasswordRequest("Sai12345", "MoiMoi123")));
        Assert.Equal(ErrorCodes.AuthInvalid, ex.Code);
    }

    // ───────────────────────────── audit đăng nhập, đăng xuất, đổi mật khẩu (SRS 3.5.5, NFR-23, BR-05)

    [Fact]
    public async Task Dang_nhap_dang_xuat_doi_mat_khau_deu_ghi_audit_khong_chua_mat_khau()
    {
        var login = await Login("instructor", AuthClients.Portal);
        var user = UserOf("instructor");
        await _sut.ChangePasswordAsync(Caller(user, AuthClients.Portal, Guid.NewGuid()), new ChangePasswordRequest(Password, "MoiMoi123"));
        var again = await _sut.LoginAsync(new LoginRequest("instructor", "MoiMoi123", AuthClients.Portal));
        await _sut.LogoutAsync(new LogoutRequest(again.Tokens.RefreshToken!));

        Assert.Equal([AuditActions.Login, AuditActions.PasswordChanged, AuditActions.Login, AuditActions.Logout], _store.Audit.Select(a => a.Action));
        Assert.All(_store.Audit, a => Assert.Equal(user.Id, a.UserId));
        Assert.DoesNotContain(_store.Audit, a => (a.Detail ?? "").Contains("MoiMoi123", StringComparison.Ordinal) || (a.Detail ?? "").Contains(Password, StringComparison.Ordinal));
        Assert.NotNull(login.Tokens.AccessToken);
    }

    [Fact]
    public async Task Dang_nhap_sai_khong_ghi_audit_dang_nhap()
    {
        await Assert.ThrowsAsync<AppException>(() => _sut.LoginAsync(new LoginRequest("trainee", "SaiMatKhau1", AuthClients.Launcher)));
        Assert.DoesNotContain(_store.Audit, a => a.Action == AuditActions.Login);
    }

    // ───────────────────────────── mật khẩu tạm (BR-05)

    [Fact]
    public async Task Mat_khau_tam_het_han_thi_khong_dang_nhap_duoc()
    {
        var user = UserOf("trainee");
        user.MustChangePassword = true;
        user.TempPasswordExpiresAt = _clock.GetUtcNow().AddHours(72);
        _clock.Advance(TimeSpan.FromHours(73));

        var ex = await Assert.ThrowsAsync<AppException>(() => Login("trainee"));
        Assert.Equal(ErrorCodes.AuthInvalid, ex.Code);
        Assert.Empty(_store.Tokens);
    }

    [Fact]
    public async Task Mat_khau_tam_con_han_dang_nhap_duoc_va_bi_danh_dau_phai_doi()
    {
        var user = UserOf("trainee");
        user.MustChangePassword = true;
        user.TempPasswordExpiresAt = _clock.GetUtcNow().AddHours(72);

        var res = await Login("trainee");
        Assert.True(res.Tokens.User.MustChangePassword);
        var check = await _sut.ValidateAccessAsync(Caller(user, AuthClients.Launcher, user.LauncherSessionId!.Value), _clock.GetUtcNow());
        Assert.Null(check.RejectCode);
        Assert.True(check.MustChangePassword);
    }

    [Fact]
    public async Task Doi_mat_khau_xong_thi_het_co_phai_doi()
    {
        var user = UserOf("instructor");
        user.MustChangePassword = true;
        await Login("instructor");
        _clock.Advance(TimeSpan.FromSeconds(5));

        await _sut.ChangePasswordAsync(Caller(user, AuthClients.Launcher, user.LauncherSessionId!.Value), new ChangePasswordRequest(Password, "MoiMoi123"));

        var check = await _sut.ValidateAccessAsync(Caller(user, AuthClients.Launcher, user.LauncherSessionId!.Value), _clock.GetUtcNow());
        Assert.False(check.MustChangePassword);
    }

    /// <summary>Đồng hồ chỉnh tay để thử khoá 15 phút, phiên 8 giờ, vé 60 giây.</summary>
    private sealed class ManualClock(DateTimeOffset start) : TimeProvider
    {
        private DateTimeOffset _now = start;
        public override DateTimeOffset GetUtcNow() => _now;
        public void Advance(TimeSpan by) => _now += by;
    }
}
