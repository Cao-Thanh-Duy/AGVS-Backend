namespace AGVS.BLL.Common;

/// <summary>
/// Lỗi nghiệp vụ có mã. API (ExceptionMiddleware) đổi thành { code, message, details[] } với HTTP status tương ứng.
/// Message là tiếng Việt cho người đọc log/Swagger; client hiển thị theo Code, không hiển thị Message thô.
/// </summary>
public class AppException(string code, string message, AppErrorKind kind = AppErrorKind.BadRequest) : Exception(message)
{
    public string Code { get; } = code;
    public AppErrorKind Kind { get; } = kind;
    public IReadOnlyList<ErrorDetail> Details { get; init; } = [];
}

/// <summary>Loại lỗi — API ánh xạ sang HTTP status (BLL không biết HTTP).</summary>
public enum AppErrorKind
{
    BadRequest,
    Unauthorized,
    Forbidden,
    NotFound,
    Conflict,
    /// <summary>Vi phạm quy tắc nghiệp vụ → HTTP 422, Code là một BusinessErrorCode của openapi.yaml.</summary>
    BusinessRule,
}

public sealed record ErrorDetail(string Field, string Message);
