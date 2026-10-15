namespace AGVS.BLL.Modules.Auth.Dtos;

/// <summary>
/// Client ứng dụng đang đăng nhập — quyết định vai trò được phép:
/// "launcher" chỉ Trainee; "portal" chỉ Admin/TrainingManager/Instructor.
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
    string Role,
    string? ClassCode,
    string? ClassName);
