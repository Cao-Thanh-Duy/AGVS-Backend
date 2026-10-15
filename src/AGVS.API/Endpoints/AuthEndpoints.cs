using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Auth.Dtos;

namespace AGVS.API.Endpoints;

public static class AuthEndpoints
{
    public const string LoginRateLimit = "login";

    public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder api)
    {
        var auth = api.MapGroup("/auth").WithTags("Auth");

        auth.MapPost("/login", (LoginRequest body, IAuthService service, CancellationToken ct) => service.LoginAsync(body, ct))
            .WithSummary("Đăng nhập (client = launcher | portal)")
            .WithDescription("Launcher chỉ nhận Trainee; Portal chỉ nhận Admin/TrainingManager/Instructor → sai vai trò trả 403 AUTH_ROLE_NOT_ALLOWED.")
            .RequireRateLimiting(LoginRateLimit)
            .Produces<TokenResponse>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status429TooManyRequests)
            .AllowAnonymous();

        auth.MapPost("/refresh", (RefreshRequest body, IAuthService service, CancellationToken ct) => service.RefreshAsync(body, ct))
            .WithSummary("Đổi refresh token lấy cặp token mới (token cũ bị thu hồi)")
            .Produces<TokenResponse>()
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .AllowAnonymous();

        auth.MapPost("/logout", async (LogoutRequest body, IAuthService service, CancellationToken ct) =>
            {
                await service.LogoutAsync(body, ct);
                return TypedResults.NoContent();
            })
            .WithSummary("Thu hồi refresh token hiện tại")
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
        return api;
    }
}
