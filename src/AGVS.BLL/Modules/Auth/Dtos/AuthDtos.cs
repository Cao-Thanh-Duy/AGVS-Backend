using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Auth.Dtos;

/// <summary>
/// Client ứng dụng đang đăng nhập — quyết định vai trò được phép:
/// "launcher" cho mọi vai trò trừ Admin (CLIENT_ACCESS); "portal" cho mọi vai trò trừ Trainee (PORTAL_ACCESS).
/// </summary>
public static class AuthClients
{
    public const string Launcher = "launcher";
    public const string Portal = "portal";
    public static readonly string[] All = [Launcher, Portal];
}

public sealed record LoginRequest(string Username, string Password, string Client);

public sealed record RefreshRequest(string RefreshToken);

public sealed record LogoutRequest(string RefreshToken);

public sealed record TokenResponse(
    string AccessToken,
    int ExpiresIn,
    string RefreshToken,
    UserProfileDto User);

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
