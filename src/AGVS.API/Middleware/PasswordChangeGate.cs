using AGVS.API.Auth;
using AGVS.BLL.Common;

namespace AGVS.API.Middleware;

/// <summary>
/// BR-05: tài khoản đang dùng mật khẩu tạm (Admin cấp / import) phải đổi mật khẩu trước khi làm việc khác.
/// Client đã mở form đổi mật khẩu (MSG-20) nhưng server vẫn chặn để không gọi thẳng API được bằng mật khẩu tạm.
/// Chạy sau UseAuthentication (cờ do OnTokenValidated đặt).
/// </summary>
public sealed class PasswordChangeGate(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context)
    {
        if (context.Items.ContainsKey(AuthSetup.MustChangePasswordKey) && !IsAllowed(context.Request))
        {
            return ExceptionMiddleware.WriteAsync(
                context,
                StatusCodes.Status403Forbidden,
                new ErrorResponse(ErrorCodes.PasswordChangeRequired, "Hãy đổi mật khẩu tạm trước khi tiếp tục", []));
        }
        return next(context);
    }

    // Chỉ được: xem hồ sơ, đổi mật khẩu, làm mới / đăng xuất. Xin vé mở Unity cũng bị chặn.
    private static bool IsAllowed(HttpRequest request)
    {
        var path = request.Path;
        if (HttpMethods.IsGet(request.Method) && path.Equals("/api/v1/me", StringComparison.OrdinalIgnoreCase)) return true;
        if (HttpMethods.IsPut(request.Method) && path.Equals("/api/v1/me/password", StringComparison.OrdinalIgnoreCase)) return true;
        return path.Equals("/api/v1/auth/refresh", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/api/v1/auth/logout", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/api/v1/auth/login", StringComparison.OrdinalIgnoreCase);
    }
}
