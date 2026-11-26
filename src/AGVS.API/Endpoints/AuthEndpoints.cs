using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Auth.Dtos;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AGVS.API.Endpoints;

public static class AuthEndpoints
{
    public const string LoginRateLimit = "login";
    public const string TicketRateLimit = "ticket";

    /// <summary>Refresh token của Portal đi trong cookie này (HttpOnly) thay vì body — hợp đồng contract.2.</summary>
    public const string RefreshCookie = "agvs_rt";
    private const string RefreshCookiePath = "/api/v1/auth";

    public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder api)
    {
        var auth = api.MapGroup("/auth").WithTags("Auth");

        auth.MapPost("/login", async (LoginRequest body, HttpContext http, IAuthService service, CancellationToken ct) =>
                ToResponse(http, await service.LoginAsync(body, ct)))
            .WithSummary("Đăng nhập (client = launcher | portal)")
            .WithDescription("Launcher: mọi vai trò trừ Admin, một phiên / tài khoản. Portal: mọi vai trò trừ Trainee, refresh token trong cookie agvs_rt. 5 lần sai / 15 phút → khoá 15 phút.")
            .RequireRateLimiting(LoginRateLimit)
            .Produces<TokenResponse>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status429TooManyRequests)
            .AllowAnonymous();

        auth.MapPost("/refresh", async (
                [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RefreshRequest? body,
                HttpContext http, IAuthService service, CancellationToken ct) =>
            {
                // Launcher / Unity gửi trong body; Portal không gửi body — lấy từ cookie
                var token = body?.RefreshToken ?? http.Request.Cookies[RefreshCookie] ?? "";
                return ToResponse(http, await service.RefreshAsync(new RefreshRequest(token), ct));
            })
            .WithSummary("Đổi refresh token lấy cặp token mới (token cũ bị thu hồi)")
            .Produces<TokenResponse>()
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .AllowAnonymous();

        auth.MapPost("/logout", async (
                [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] LogoutRequest? body,
                HttpContext http, IAuthService service, CancellationToken ct) =>
            {
                var token = body?.RefreshToken ?? http.Request.Cookies[RefreshCookie] ?? "";
                await service.LogoutAsync(new LogoutRequest(token), ct);
                http.Response.Cookies.Delete(RefreshCookie, CookieOptions(null));
                return TypedResults.NoContent();
            })
            .WithSummary("Thu hồi refresh token hiện tại (Launcher: kết thúc luôn phiên Unity đi kèm)")
            .AllowAnonymous();

        auth.MapPost("/launch-ticket", (HttpContext http, IAuthService service, CancellationToken ct) =>
                service.CreateLaunchTicketAsync(http.User.GetCaller(), ct))
            .WithSummary("Launcher xin vé dùng một lần (60 giây) để mở Simulation Client")
            .Produces<LaunchTicketResponse>()
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .RequireAuthorization();

        auth.MapPost("/exchange-ticket", async (ExchangeTicketRequest body, HttpContext http, IAuthService service, CancellationToken ct) =>
                ToResponse(http, await service.ExchangeTicketAsync(body, ct)))
            .WithSummary("Simulation Client đổi vé lấy token riêng")
            .RequireRateLimiting(TicketRateLimit)
            .Produces<TokenResponse>()
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .AllowAnonymous();

        return api;
    }

    public static RouteGroupBuilder MapMeEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/me", (HttpContext http, IAuthService service, CancellationToken ct) =>
                service.GetProfileAsync(http.User.GetUserId(), ct))
            .WithTags("Me")
            .WithSummary("Hồ sơ người đang đăng nhập")
            .Produces<UserProfileDto>()
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();

        api.MapPut("/me/password", async (ChangePasswordRequest body, HttpContext http, IAuthService service, CancellationToken ct) =>
                ToResponse(http, await service.ChangePasswordAsync(http.User.GetCaller(), body, ct)))
            .WithTags("Me")
            .WithSummary("Đổi mật khẩu — thu hồi mọi phiên khác, trả token mới cho phiên hiện tại")
            .Produces<TokenResponse>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();
        return api;
    }

    /// <summary>Portal: refresh token vào cookie HttpOnly, body trả null. Client khác: trả trong body.</summary>
    private static TokenResponse ToResponse(HttpContext http, AuthResult result)
    {
        if (result.Client != AuthClients.Portal) return result.Tokens;
        http.Response.Cookies.Append(RefreshCookie, result.Tokens.RefreshToken!, CookieOptions(result.SessionEndsAt));
        return result.Tokens with { RefreshToken = null };
    }

    // Secure vẫn chạy với http://localhost (trình duyệt coi localhost là ngữ cảnh an toàn).
    // SameSite=Strict: Portal và API cùng tên miền (API dưới /api) nên không cần cookie cross-site.
    private static CookieOptions CookieOptions(DateTimeOffset? expires) => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = RefreshCookiePath,
        Expires = expires,
    };
}
