namespace AGVS.BLL.Common;

/// <summary>
/// Mã lỗi dùng chung với Web + Launcher (client hiển thị thông báo theo mã). Thêm mã mới: thêm ở đây, ghi vào
/// docs/api/openapi.yaml + Agent-Rules 01 §6 và báo nhóm Web/Launcher/Unity.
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
    public const string AuthAccountLocked = "AUTH_ACCOUNT_LOCKED";
    public const string AuthTicketInvalid = "AUTH_TICKET_INVALID";
    public const string AuthSessionReplaced = "AUTH_SESSION_REPLACED";
    /// <summary>Tài khoản đang dùng mật khẩu tạm: chỉ được đổi mật khẩu, xem /me, đăng xuất (BR-05).</summary>
    public const string PasswordChangeRequired = "PASSWORD_CHANGE_REQUIRED";
    public const string Forbidden = "FORBIDDEN";
    public const string Duplicate = "DUPLICATE";
    public const string ConcurrentEdit = "CONCURRENT_EDIT";

    // BusinessErrorCode (HTTP 422) — docs/api/openapi.yaml
    public const string LastAdmin = "LAST_ADMIN";
    public const string InvalidState = "INVALID_STATE";
    public const string LastActiveVehicle = "LAST_ACTIVE_VEHICLE";
    /// <summary>Phương tiện tự thêm chưa đủ model / bộ phận / mảnh để học viên mở được (contract.54).</summary>
    public const string VehicleIncomplete = "VEHICLE_INCOMPLETE";
    public const string InUse = "IN_USE";
    public const string ExportTooLarge = "EXPORT_TOO_LARGE";
    public const string ClassCodeInvalid = "CLASS_CODE_INVALID";
    public const string AlreadyMember = "ALREADY_MEMBER";
    public const string ExerciseNotReady = "EXERCISE_NOT_READY";
    public const string ClassEmpty = "CLASS_EMPTY";
    public const string SessionRejected = "SESSION_REJECTED";
    /// <summary>Bài giao đã dùng hết số lượt cho phép (Duy 28/11).</summary>
    public const string AttemptsExhausted = "ATTEMPTS_EXHAUSTED";
    /// <summary>Bài giao quá hạn và không cho làm trễ (Duy 28/11).</summary>
    public const string AssignmentOverdue = "ASSIGNMENT_OVERDUE";
    public const string ExerciseIncomplete = "EXERCISE_INCOMPLETE";
    public const string OutOfRange = "OUT_OF_RANGE";
    public const string StagesVehicleMismatch = "STAGES_VEHICLE_MISMATCH";
    public const string VersionNotGreater = "VERSION_NOT_GREATER";
    public const string NoPreviousRelease = "NO_PREVIOUS_RELEASE";
}
