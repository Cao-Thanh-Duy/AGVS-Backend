using AGVS.BLL.Common;
using AGVS.BLL.Modules.Auth.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using FluentValidation;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AGVS.BLL.Modules.Auth;

public interface IAuthService
{
    Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<AuthResult> RefreshAsync(RefreshRequest request, CancellationToken ct = default);
    Task LogoutAsync(LogoutRequest request, CancellationToken ct = default);
    Task<UserProfileDto> GetProfileAsync(Guid userId, CancellationToken ct = default);

    /// <summary>Đổi mật khẩu: thu hồi mọi phiên khác, trả token mới cho chính phiên đang gọi (BR-05).</summary>
    Task<AuthResult> ChangePasswordAsync(CallerIdentity caller, ChangePasswordRequest request, CancellationToken ct = default);

    /// <summary>Launcher xin vé mở Unity (SRS 3.8.2) — chỉ phiên Launcher còn hiệu lực.</summary>
    Task<LaunchTicketResponse> CreateLaunchTicketAsync(CallerIdentity caller, CancellationToken ct = default);

    /// <summary>Unity đổi vé lấy token riêng (client = simulator, cùng phiên với Launcher).</summary>
    Task<AuthResult> ExchangeTicketAsync(ExchangeTicketRequest request, CancellationToken ct = default);

    /// <summary>
    /// Kiểm tra access token còn dùng được ở mỗi request (sau khi chữ ký + hạn đã hợp lệ). Trả mã lỗi, null = hợp lệ:
    /// tài khoản bị vô hiệu / token phát hành trước TokenValidAfter → AUTH_REQUIRED; phiên Launcher đã bị thay → AUTH_SESSION_REPLACED.
    /// Kèm cờ mustChangePassword để API chặn các request khác cho tới khi đổi mật khẩu (BR-05).
    /// </summary>
    Task<AccessCheck> ValidateAccessAsync(CallerIdentity caller, DateTimeOffset issuedAt, CancellationToken ct = default);
}

public sealed class AuthService(
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    ILaunchTicketRepository tickets,
    IUnitOfWork uow,
    IAuditTrail audit,
    ITokenService tokens,
    IPasswordHasher hasher,
    IValidator<LoginRequest> loginValidator,
    IValidator<RefreshRequest> refreshValidator,
    IValidator<ExchangeTicketRequest> ticketValidator,
    IValidator<ChangePasswordRequest> passwordValidator,
    IOptions<JwtOptions> jwt,
    TimeProvider clock,
    ILogger<AuthService> logger) : IAuthService
{
    // BR-01 — giá trị cố định trong cấu hình máy chủ
    private const int MaxFailedLogins = 5;
    private static readonly TimeSpan FailedLoginWindow = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(15);

    // Hash giả để khi sai tên đăng nhập vẫn tốn thời gian như khi sai mật khẩu → không dò được tên nào tồn tại
    private static readonly string DummyHash = BCrypt.Net.BCrypt.EnhancedHashPassword("agvs-dummy-password", 11);

    private TimeSpan SessionLength => TimeSpan.FromHours(jwt.Value.SessionHours);

    public async Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        await loginValidator.EnsureValidAsync(request, ct);
        var now = clock.GetUtcNow();

        var user = await users.GetByUsernameAsync(request.Username, ct);
        if (user?.LockedUntil > now) throw AccountLocked(user.LockedUntil.Value);

        var passwordOk = hasher.Verify(request.Password, user?.PasswordHash ?? DummyHash);
        if (user is null || !passwordOk)
        {
            if (user is not null) await RegisterFailedLoginAsync(user, now, ct);
            throw new AppException(ErrorCodes.AuthInvalid, "Sai tên đăng nhập hoặc mật khẩu", AppErrorKind.Unauthorized);
        }

        if (!user.IsActive)
            throw new AppException(ErrorCodes.AuthAccountDisabled, "Tài khoản đã bị khoá", AppErrorKind.Forbidden);

        // Mật khẩu tạm (Admin cấp / import) chỉ dùng được tới TempPasswordExpiresAt (72 giờ) — hết hạn thì xin cấp lại.
        // Chỉ báo sau khi mật khẩu đúng nên không lộ tài khoản nào tồn tại.
        if (user.MustChangePassword && user.TempPasswordExpiresAt is { } expires && expires <= now)
        {
            throw new AppException(
                ErrorCodes.AuthInvalid, "Mật khẩu tạm đã hết hạn, hãy nhờ quản trị viên cấp lại", AppErrorKind.Unauthorized);
        }

        // Launcher: CLIENT_ACCESS (mọi vai trò trừ Admin); Portal: PORTAL_ACCESS (mọi vai trò trừ Trainee) — SRS Table 7
        var allowed = request.Client == AuthClients.Launcher
            ? user.Role != UserRole.Admin
            : user.Role != UserRole.Trainee;
        if (!allowed)
        {
            throw new AppException(
                ErrorCodes.AuthRoleNotAllowed,
                $"Vai trò {user.Role} không đăng nhập được vào {request.Client}",
                AppErrorKind.Forbidden);
        }

        user.FailedLoginCount = 0;
        user.FailedLoginWindowStart = null;
        user.LockedUntil = null;
        user.LastLoginAt = now;

        var sessionId = Guid.CreateVersion7();
        if (request.Client == AuthClients.Launcher)
        {
            // BR-43: một phiên Launcher / tài khoản — phiên cũ (Launcher + Unity của nó) bị thay ngay
            if (user.LauncherSessionId is not null)
                await refreshTokens.RevokeForClientsAsync(user.Id, AuthClients.LauncherSession, now, ct);
            user.LauncherSessionId = sessionId;
            user.LauncherSessionStartedAt = now;
        }

        var result = IssueTokens(user, request.Client, sessionId, now);
        audit.Record(user, AuditActions.Login, "USER", user.Id.ToString(), new { request.Client });
        await uow.SaveChangesAsync(ct);
        logger.LogInformation(
            "Đăng nhập: {Username} ({Role}) qua {Client}, ghi nhớ = {RememberMe}",
            user.Username, user.Role, request.Client, request.RememberMe);
        return result;
    }

    public async Task<AuthResult> RefreshAsync(RefreshRequest request, CancellationToken ct = default)
    {
        // Không có token (Portal mở trang khi chưa đăng nhập → không có cookie agvs_rt) là "chưa có phiên",
        // không phải dữ liệu sai: hợp đồng chỉ có 200 / 401 cho /auth/refresh.
        if (string.IsNullOrWhiteSpace(request.RefreshToken)) throw RefreshInvalid();
        await refreshValidator.EnsureValidAsync(request, ct);
        var now = clock.GetUtcNow();
        var stored = await refreshTokens.GetByHashAsync(tokens.Hash(request.RefreshToken), ct);

        if (stored is null) throw RefreshInvalid();

        // Token đã bị thay mà vẫn được gửi lại → có thể bị đánh cắp: thu hồi mọi phiên của người dùng
        if (stored.ReplacedByHash is not null)
        {
            await refreshTokens.RevokeAllForUserAsync(stored.UserId, now, ct);
            logger.LogWarning("Refresh token bị dùng lại cho user {UserId} — đã thu hồi mọi phiên", stored.UserId);
            throw RefreshInvalid();
        }

        var user = stored.User;
        if (IsLauncherSession(stored.Client) && user.LauncherSessionId != stored.SessionId) throw SessionReplaced();
        if (!stored.IsActive(now)) throw RefreshInvalid();
        if (!user.IsActive)
            throw new AppException(ErrorCodes.AuthAccountDisabled, "Tài khoản đã bị khoá", AppErrorKind.Forbidden);
        if (user.TokenValidAfter > stored.CreatedAt) throw RefreshInvalid();

        var result = IssueTokens(user, stored.Client, stored.SessionId, stored.SessionStartedAt);
        stored.RevokedAt = now;
        stored.ReplacedByHash = tokens.Hash(result.Tokens.RefreshToken!);
        await uow.SaveChangesAsync(ct);
        return result;
    }

    public async Task LogoutAsync(LogoutRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken)) return;
        var stored = await refreshTokens.GetByHashAsync(tokens.Hash(request.RefreshToken), ct);
        if (stored is null || stored.RevokedAt is not null) return; // đăng xuất lặp lại vẫn coi là thành công
        var now = clock.GetUtcNow();
        stored.RevokedAt = now;

        // Đăng xuất Launcher kết thúc cả phiên Unity đi kèm (Unity bị đóng bởi Launcher, token của nó hết dùng được)
        if (stored.Client == AuthClients.Launcher && stored.User.LauncherSessionId == stored.SessionId)
        {
            await refreshTokens.RevokeForClientsAsync(stored.UserId, AuthClients.LauncherSession, now, ct);
            stored.User.LauncherSessionId = null;
            stored.User.LauncherSessionStartedAt = null;
        }
        audit.Record(stored.User, AuditActions.Logout, "USER", stored.UserId.ToString(), new { stored.Client });
        await uow.SaveChangesAsync(ct);
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy người dùng", AppErrorKind.NotFound);
        return ToProfile(user);
    }

    public async Task<AuthResult> ChangePasswordAsync(CallerIdentity caller, ChangePasswordRequest request, CancellationToken ct = default)
    {
        await passwordValidator.EnsureValidAsync(request, ct);
        var user = await users.GetByIdAsync(caller.UserId, ct)
            ?? throw new AppException(ErrorCodes.AuthRequired, "Cần đăng nhập", AppErrorKind.Unauthorized);
        if (!hasher.Verify(request.CurrentPassword, user.PasswordHash))
            throw new AppException(ErrorCodes.AuthInvalid, "Mật khẩu hiện tại không đúng", AppErrorKind.Unauthorized);

        var now = clock.GetUtcNow();
        user.PasswordHash = hasher.Hash(request.NewPassword);
        user.MustChangePassword = false;
        // Mọi token khác hết hiệu lực: JWT cũ bị chặn qua TokenValidAfter, refresh token bị thu hồi.
        // Làm tròn xuống giây vì claim iat của JWT tính theo giây — token mới phát ngay dưới đây vẫn hợp lệ.
        user.TokenValidAfter = new DateTimeOffset(now.Ticks - now.Ticks % TimeSpan.TicksPerSecond, TimeSpan.Zero);
        await refreshTokens.RevokeAllForUserAsync(user.Id, now, ct);

        // Giữ mốc 8 giờ của phiên Launcher; Portal tính lại từ lúc đổi
        var started = IsLauncherSession(caller.Client) ? user.LauncherSessionStartedAt ?? now : now;
        var result = IssueTokens(user, caller.Client, caller.SessionId, started);
        audit.Record(user, AuditActions.PasswordChanged, "USER", user.Id.ToString(), new { caller.Client });
        await uow.SaveChangesAsync(ct);
        logger.LogInformation("Đổi mật khẩu: {Username}", user.Username);
        return result;
    }

    public async Task<LaunchTicketResponse> CreateLaunchTicketAsync(CallerIdentity caller, CancellationToken ct = default)
    {
        if (caller.Client != AuthClients.Launcher)
            throw new AppException(ErrorCodes.Forbidden, "Chỉ Launcher được xin vé mở mô phỏng", AppErrorKind.Forbidden);
        var user = await users.GetByIdAsync(caller.UserId, ct)
            ?? throw new AppException(ErrorCodes.AuthRequired, "Cần đăng nhập", AppErrorKind.Unauthorized);
        if (user.LauncherSessionId != caller.SessionId) throw SessionReplaced();

        var now = clock.GetUtcNow();
        var raw = "lt_" + tokens.CreateRefreshToken();
        var ticket = new LaunchTicket
        {
            UserId = user.Id,
            TicketHash = tokens.Hash(raw),
            SessionId = caller.SessionId,
            // Phiên Unity không dài hơn phiên Launcher đã xin vé (BR-02)
            SessionStartedAt = user.LauncherSessionStartedAt ?? now,
            ExpiresAt = now.AddSeconds(jwt.Value.LaunchTicketSeconds),
        };
        tickets.Add(ticket);
        await uow.SaveChangesAsync(ct);
        return new LaunchTicketResponse(raw, ticket.ExpiresAt);
    }

    public async Task<AuthResult> ExchangeTicketAsync(ExchangeTicketRequest request, CancellationToken ct = default)
    {
        await ticketValidator.EnsureValidAsync(request, ct);
        var now = clock.GetUtcNow();
        var ticket = await tickets.GetByHashAsync(tokens.Hash(request.Ticket), ct);
        if (ticket is null || ticket.UsedAt is not null || ticket.ExpiresAt <= now)
        {
            throw new AppException(
                ErrorCodes.AuthTicketInvalid, "Vé mở mô phỏng không hợp lệ hoặc đã hết hạn", AppErrorKind.Unauthorized);
        }

        ticket.UsedAt = now; // dùng đúng một lần
        var user = ticket.User;
        if (!user.IsActive)
            throw new AppException(ErrorCodes.AuthAccountDisabled, "Tài khoản đã bị khoá", AppErrorKind.Forbidden);
        if (user.LauncherSessionId != ticket.SessionId)
        {
            await uow.SaveChangesAsync(ct);
            throw SessionReplaced();
        }

        var result = IssueTokens(user, AuthClients.Simulator, ticket.SessionId, ticket.SessionStartedAt);
        await uow.SaveChangesAsync(ct);
        logger.LogInformation("Mở Simulation Client: {Username}", user.Username);
        return result;
    }

    public async Task<AccessCheck> ValidateAccessAsync(CallerIdentity caller, DateTimeOffset issuedAt, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(caller.UserId, ct);
        if (user is null || !user.IsActive) return AccessCheck.Reject(ErrorCodes.AuthRequired);
        if (user.TokenValidAfter > issuedAt) return AccessCheck.Reject(ErrorCodes.AuthRequired);
        if (IsLauncherSession(caller.Client) && user.LauncherSessionId != caller.SessionId)
            return AccessCheck.Reject(ErrorCodes.AuthSessionReplaced);
        // SR-29: Portal đăng xuất (refresh token của phiên bị thu hồi) thì access token cùng phiên hết dùng ngay,
        // không chờ hết 15 phút. Launcher / Unity đã có kiểm tra launcher_session_id ở trên.
        if (caller.Client == AuthClients.Portal
            && !await refreshTokens.IsSessionActiveAsync(user.Id, caller.SessionId, clock.GetUtcNow(), ct))
            return AccessCheck.Reject(ErrorCodes.AuthRequired);
        return new AccessCheck(null, user.MustChangePassword);
    }

    private async Task RegisterFailedLoginAsync(User user, DateTimeOffset now, CancellationToken ct)
    {
        // Cửa sổ 15 phút tính từ lần sai đầu tiên; quá cửa sổ thì đếm lại từ đầu
        if (user.FailedLoginWindowStart is null || now - user.FailedLoginWindowStart > FailedLoginWindow)
        {
            user.FailedLoginWindowStart = now;
            user.FailedLoginCount = 0;
        }
        user.FailedLoginCount++;
        if (user.FailedLoginCount >= MaxFailedLogins)
        {
            user.LockedUntil = now + LockDuration;
            user.FailedLoginCount = 0;
            user.FailedLoginWindowStart = null;
            logger.LogWarning("Khoá tài khoản {Username} tới {LockedUntil} do sai mật khẩu nhiều lần", user.Username, user.LockedUntil);
        }
        await uow.SaveChangesAsync(ct);
    }

    private AuthResult IssueTokens(User user, string client, Guid sessionId, DateTimeOffset sessionStartedAt)
    {
        var (access, expiresIn) = tokens.CreateAccessToken(user, client, sessionId);
        var refresh = tokens.CreateRefreshToken();
        var sessionEndsAt = sessionStartedAt + SessionLength;
        refreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = tokens.Hash(refresh),
            ExpiresAt = sessionEndsAt,
            Client = client,
            SessionId = sessionId,
            SessionStartedAt = sessionStartedAt,
            CreatedAt = clock.GetUtcNow(),
        });
        return new AuthResult(new TokenResponse(access, expiresIn, refresh, ToProfile(user)), client, sessionEndsAt);
    }

    private static bool IsLauncherSession(string client) => AuthClients.LauncherSession.Contains(client);

    private static UserProfileDto ToProfile(User u) =>
        new(u.Id, u.Username, u.FullName, u.Email, u.Role, u.MustChangePassword, null, null);

    private static AppException RefreshInvalid() =>
        new(ErrorCodes.AuthRefreshInvalid, "Phiên đăng nhập đã hết hạn, hãy đăng nhập lại", AppErrorKind.Unauthorized);

    private static AppException SessionReplaced() =>
        new(ErrorCodes.AuthSessionReplaced, "Tài khoản vừa đăng nhập Launcher ở máy khác", AppErrorKind.Unauthorized);

    private static AppException AccountLocked(DateTimeOffset until) =>
        new(ErrorCodes.AuthAccountLocked, "Tài khoản tạm khoá do đăng nhập sai nhiều lần", AppErrorKind.Forbidden)
        {
            Details = [new ErrorDetail("lockedUntil", until.ToString("O"))],
        };
}
