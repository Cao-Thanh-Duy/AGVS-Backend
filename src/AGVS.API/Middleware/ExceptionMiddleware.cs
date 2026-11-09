using AGVS.BLL.Common;

namespace AGVS.API.Middleware;

/// <summary>Lỗi chuẩn trả cho mọi client — khớp ErrorResponse trong openapi của Web/Launcher.</summary>
public sealed record ErrorResponse(string Code, string Message, IReadOnlyList<ErrorDetail> Details);

/// <summary>
/// Bắt mọi exception → { code, message, details[] }. AppException mang mã nghiệp vụ; lỗi lạ → 500 INTERNAL_ERROR
/// (không lộ stack trace ra client, chỉ ghi log).
/// </summary>
public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException ex)
        {
            await WriteAsync(context, ToStatus(ex.Kind), new ErrorResponse(ex.Code, ex.Message, ex.Details));
        }
        catch (BadHttpRequestException ex)
        {
            // Body/query không bind được (JSON sai, kiểu sai) → 400 như lỗi dữ liệu, không phải 500
            await WriteAsync(context, StatusCodes.Status400BadRequest,
                new ErrorResponse(ErrorCodes.ValidationFailed, "Dữ liệu gửi lên không đúng định dạng", [new ErrorDetail("", ex.Message)]));
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // client tự huỷ request — không phải lỗi
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Lỗi không xử lý ở {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteAsync(
                context,
                StatusCodes.Status500InternalServerError,
                new ErrorResponse(ErrorCodes.Internal, "Lỗi máy chủ, vui lòng thử lại sau", []));
        }
    }

    public static Task WriteAsync(HttpContext context, int status, ErrorResponse body)
    {
        if (context.Response.HasStarted) return Task.CompletedTask;
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(body);
    }

    private static int ToStatus(AppErrorKind kind) => kind switch
    {
        AppErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
        AppErrorKind.Forbidden => StatusCodes.Status403Forbidden,
        AppErrorKind.NotFound => StatusCodes.Status404NotFound,
        AppErrorKind.Conflict => StatusCodes.Status409Conflict,
        AppErrorKind.BusinessRule => StatusCodes.Status422UnprocessableEntity,
        _ => StatusCodes.Status400BadRequest,
    };
}
