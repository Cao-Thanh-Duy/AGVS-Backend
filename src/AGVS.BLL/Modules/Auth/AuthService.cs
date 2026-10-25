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
    Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<TokenResponse> RefreshAsync(RefreshRequest request, CancellationToken ct = default);
    Task LogoutAsync(LogoutRequest request, CancellationToken ct = default);
    Task<UserProfileDto> GetProfileAsync(Guid userId, CancellationToken ct = default);
}

public sealed class AuthService(
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork uow,
    ITokenService tokens,
    IPasswordHasher hasher,
    IValidator<LoginRequest> loginValidator,
    IValidator<RefreshRequest> refreshValidator,
    IOptions<JwtOptions> jwt,
    TimeProvider clock,
    ILogger<AuthService> logger) : IAuthService
{
    // Hash giả để khi sai tên đăng nhập vẫn tốn thời gian như khi sai mật khẩu → không dò được tên nào tồn tại
    private static readonly string DummyHash = BCrypt.Net.BCrypt.EnhancedHashPassword("agvs-dummy-password", 11);

    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        await loginValidator.EnsureValidAsync(request, ct);

        var user = await users.GetByUsernameAsync(request.Username, ct);
        var passwordOk = hasher.Verify(request.Password, user?.PasswordHash ?? DummyHash);
        if (user is null || !passwordOk)
            throw new AppException(ErrorCodes.AuthInvalid, "Sai tên đăng nhập hoặc mật khẩu", AppErrorKind.Unauthorized);

        if (!user.IsActive)
            throw new AppException(ErrorCodes.AuthAccountDisabled, "Tài khoản đã bị khoá", AppErrorKind.Forbidden);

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

        var response = IssueTokens(user, request.Client);
        await uow.SaveChangesAsync(ct);
        logger.LogInformation("Đăng nhập: {Username} ({Role}) qua {Client}", user.Username, user.Role, request.Client);
        return response;
    }

    public async Task<TokenResponse> RefreshAsync(RefreshRequest request, CancellationToken ct = default)
    {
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

        if (!stored.IsActive(now)) throw RefreshInvalid();
        if (!stored.User.IsActive)
            throw new AppException(ErrorCodes.AuthAccountDisabled, "Tài khoản đã bị khoá", AppErrorKind.Forbidden);

        var response = IssueTokens(stored.User, stored.Client);
        stored.RevokedAt = now;
        stored.ReplacedByHash = tokens.Hash(response.RefreshToken);
        await uow.SaveChangesAsync(ct);
        return response;
    }

    public async Task LogoutAsync(LogoutRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken)) return;
        var stored = await refreshTokens.GetByHashAsync(tokens.Hash(request.RefreshToken), ct);
        if (stored is null || stored.RevokedAt is not null) return; // đăng xuất lặp lại vẫn coi là thành công
        stored.RevokedAt = clock.GetUtcNow();
        await uow.SaveChangesAsync(ct);
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy người dùng", AppErrorKind.NotFound);
        return ToProfile(user);
    }

    private TokenResponse IssueTokens(User user, string client)
    {
        var (access, expiresIn) = tokens.CreateAccessToken(user, client);
        var refresh = tokens.CreateRefreshToken();
        refreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = tokens.Hash(refresh),
            ExpiresAt = clock.GetUtcNow().AddDays(jwt.Value.RefreshTokenDays),
            Client = client,
        });
        return new TokenResponse(access, expiresIn, refresh, ToProfile(user));
    }

    private static UserProfileDto ToProfile(User u) =>
        new(u.Id, u.Username, u.FullName, u.Email, u.Role, u.MustChangePassword, u.Class?.Code, u.Class?.Name);

    private static AppException RefreshInvalid() =>
        new(ErrorCodes.AuthRefreshInvalid, "Phiên đăng nhập đã hết hạn, hãy đăng nhập lại", AppErrorKind.Unauthorized);
}
