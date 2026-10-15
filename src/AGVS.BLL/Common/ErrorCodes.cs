namespace AGVS.BLL.Common;

/// <summary>
/// Mã lỗi dùng chung với Web + Launcher (client hiển thị thông báo theo mã). Thêm mã mới: thêm ở đây, ghi vào
/// AGENTS.md §7 và báo nhóm Web/Launcher.
/// </summary>
public static class ErrorCodes
{
    public const string ValidationFailed = "VALIDATION_FAILED";
    public const string NotFound = "NOT_FOUND";
    public const string Internal = "INTERNAL_ERROR";
    public const string RateLimited = "RATE_LIMITED";

    public const string AuthInvalid = "AUTH_INVALID";
    public const string AuthRoleNotAllowed = "AUTH_ROLE_NOT_ALLOWED";
    public const string AuthAccountDisabled = "AUTH_ACCOUNT_DISABLED";
    public const string AuthRefreshInvalid = "AUTH_REFRESH_INVALID";
    public const string AuthRequired = "AUTH_REQUIRED";
    public const string Forbidden = "FORBIDDEN";
}
