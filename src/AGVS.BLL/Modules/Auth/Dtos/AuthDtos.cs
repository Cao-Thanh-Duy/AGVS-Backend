using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Auth.Dtos;

/// <summary>
/// Client ứng dụng đang đăng nhập — quyết định vai trò được phép:
/// "launcher" cho mọi vai trò trừ Admin (CLIENT_ACCESS); "portal" cho mọi vai trò trừ Trainee (PORTAL_ACCESS).
/// "simulator" không đăng nhập bằng mật khẩu — chỉ có được khi Unity đổi vé của Launcher.
/// </summary>
public static class AuthClients
{
    public const string Launcher = "launcher";
    public const string Portal = "portal";
    public const string Simulator = "simulator";
    public static readonly string[] All = [Launcher, Portal];
    /// <summary>Các client thuộc phiên Launcher duy nhất (BR-43).</summary>
    public static readonly string[] LauncherSession = [Launcher, Simulator];
}

public sealed record LoginRequest(string Username, string Password, string Client, bool RememberMe = false);

public sealed record RefreshRequest(string RefreshToken);

public sealed record LogoutRequest(string RefreshToken);

/// <summary>RefreshToken = null khi client = portal (refresh token nằm trong cookie agvs_rt).</summary>
public sealed record TokenResponse(
    string AccessToken,
    int ExpiresIn,
    string? RefreshToken,
    UserProfileDto User);

/// <summary>Kết quả nội bộ cho API: API quyết định trả refresh token trong body hay đặt cookie theo Client.</summary>
public sealed record AuthResult(TokenResponse Tokens, string Client, DateTimeOffset SessionEndsAt);

public sealed record UserProfileDto(
    Guid Id,
    string Username,
    string FullName,
    string? Email,
    UserRole Role,
    bool MustChangePassword,
    // ClassCode/ClassName: deprecated trong hợp đồng 0.3 (học viên có thể ở nhiều lớp → GET /me/classes)
    string? ClassCode,
    string? ClassName);

public sealed record LaunchTicketResponse(string Ticket, DateTimeOffset ExpiresAt);

public sealed record ExchangeTicketRequest(string Ticket);

/// <summary>Kết quả kiểm tra access token ở mỗi request: RejectCode = null là hợp lệ.</summary>
public sealed record AccessCheck(string? RejectCode, bool MustChangePassword)
{
    public static AccessCheck Reject(string code) => new(code, false);
}

public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);

/// <summary>Danh tính lấy từ claim của access token đang gọi.</summary>
public sealed record CallerIdentity(Guid UserId, string Client, Guid SessionId);
