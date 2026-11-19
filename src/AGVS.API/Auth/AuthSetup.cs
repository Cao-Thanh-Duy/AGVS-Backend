using System.Security.Claims;
using System.Text;

using AGVS.API.Middleware;
using AGVS.BLL.Common;
using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Auth.Dtos;
using AGVS.DAL.Entities;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace AGVS.API.Auth;

/// <summary>Tên policy phân quyền — dùng ở endpoint: .RequireAuthorization(Policies.Instructor)</summary>
public static class Policies
{
    public const string Admin = "admin";
    // Admin chỉ quản lý tài khoản (BR-12, SRS Table 7) — không thuộc policy nghiệp vụ nào dưới đây
    public const string Manager = "manager";       // TrainingManager
    public const string Instructor = "instructor"; // TrainingManager + Instructor
    public const string Trainee = "trainee";
    public const string Client = "client";         // CLIENT_ACCESS: mọi vai trò trừ Admin (Launcher, Simulation Client)
    public const string Portal = "portal";         // PORTAL_ACCESS: Admin + TrainingManager + Instructor (đọc danh mục)
}

public static class AuthSetup
{
    private const string RejectCodeKey = "agvs.auth.reject";
    /// <summary>Items: tài khoản đang dùng mật khẩu tạm — PasswordChangeGate chặn request khác (BR-05).</summary>
    public const string MustChangePasswordKey = "agvs.auth.mustChangePassword";

    public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtOptions.Section).Get<JwtOptions>() ?? new JwtOptions();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.MapInboundClaims = false; // giữ nguyên tên claim "sub", "role"… như TokenService phát hành
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
                    NameClaimType = "unique_name",
                    RoleClaimType = "role",
                    ClockSkew = TimeSpan.FromSeconds(30),
                };
                // Trả lỗi đúng khuôn { code, message, details } thay cho 401/403 rỗng
                o.Events = new JwtBearerEvents
                {
                    // Chữ ký + hạn đã đúng → kiểm thêm: tài khoản còn hoạt động, token phát sau TokenValidAfter,
                    // phiên Launcher chưa bị thay (BR-43). Lý do từ chối để ở Items cho OnChallenge trả đúng mã.
                    OnTokenValidated = async ctx =>
                    {
                        var principal = ctx.Principal!;
                        if (!principal.TryGetCaller(out var caller))
                        {
                            ctx.Fail("Thiếu claim phiên");
                            return;
                        }
                        var iat = long.TryParse(principal.FindFirstValue("iat"), out var sec)
                            ? DateTimeOffset.FromUnixTimeSeconds(sec)
                            : DateTimeOffset.MinValue;
                        var auth = ctx.HttpContext.RequestServices.GetRequiredService<IAuthService>();
                        var check = await auth.ValidateAccessAsync(caller, iat, ctx.HttpContext.RequestAborted);
                        var code = check.RejectCode;
                        if (code is null)
                        {
                            if (check.MustChangePassword) ctx.HttpContext.Items[MustChangePasswordKey] = true;
                            return;
                        }
                        ctx.HttpContext.Items[RejectCodeKey] = code;
                        ctx.Fail(code);
                    },
                    OnChallenge = ctx =>
                    {
                        ctx.HandleResponse();
                        var code = ctx.HttpContext.Items[RejectCodeKey] as string ?? ErrorCodes.AuthRequired;
                        var message = code == ErrorCodes.AuthSessionReplaced
                            ? "Tài khoản vừa đăng nhập Launcher ở máy khác"
                            : "Cần đăng nhập";
                        return ExceptionMiddleware.WriteAsync(
                            ctx.HttpContext,
                            StatusCodes.Status401Unauthorized,
                            new ErrorResponse(code, message, []));
                    },
                    OnForbidden = ctx => ExceptionMiddleware.WriteAsync(
                        ctx.HttpContext,
                        StatusCodes.Status403Forbidden,
                        new ErrorResponse(ErrorCodes.Forbidden, "Không có quyền thực hiện", [])),
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.Admin, p => p.RequireRole(nameof(UserRole.Admin)))
            .AddPolicy(Policies.Manager, p => p.RequireRole(nameof(UserRole.TrainingManager)))
            .AddPolicy(Policies.Instructor, p => p.RequireRole(
                nameof(UserRole.TrainingManager), nameof(UserRole.Instructor)))
            .AddPolicy(Policies.Trainee, p => p.RequireRole(nameof(UserRole.Trainee)))
            .AddPolicy(Policies.Client, p => p.RequireRole(
                nameof(UserRole.TrainingManager), nameof(UserRole.Instructor), nameof(UserRole.Trainee)))
            .AddPolicy(Policies.Portal, p => p.RequireRole(
                nameof(UserRole.Admin), nameof(UserRole.TrainingManager), nameof(UserRole.Instructor)));

        return services;
    }

    /// <summary>Danh tính đầy đủ (sub, client, sid) của access token đang gọi.</summary>
    public static CallerIdentity GetCaller(this ClaimsPrincipal user) =>
        user.TryGetCaller(out var caller)
            ? caller
            : throw new AppException(ErrorCodes.AuthRequired, "Cần đăng nhập", AppErrorKind.Unauthorized);

    public static bool TryGetCaller(this ClaimsPrincipal user, out CallerIdentity caller)
    {
        caller = null!;
        if (!Guid.TryParse(user.FindFirstValue("sub"), out var id)) return false;
        if (!Guid.TryParse(user.FindFirstValue("sid"), out var sid)) return false;
        var client = user.FindFirstValue("client");
        if (string.IsNullOrEmpty(client)) return false;
        caller = new CallerIdentity(id, client, sid);
        return true;
    }

    /// <summary>Id người dùng đang đăng nhập (claim "sub").</summary>
    public static Guid GetUserId(this ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirstValue("sub"), out var id)
            ? id
            : throw new AppException(ErrorCodes.AuthRequired, "Cần đăng nhập", AppErrorKind.Unauthorized);
}
