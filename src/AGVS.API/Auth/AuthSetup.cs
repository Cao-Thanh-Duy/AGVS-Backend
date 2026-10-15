using System.Security.Claims;
using System.Text;

using AGVS.API.Middleware;
using AGVS.BLL.Common;
using AGVS.BLL.Modules.Auth;
using AGVS.DAL.Entities;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace AGVS.API.Auth;

/// <summary>Tên policy phân quyền — dùng ở endpoint: .RequireAuthorization(Policies.Instructor)</summary>
public static class Policies
{
    public const string Admin = "admin";
    public const string Manager = "manager";       // Admin + TrainingManager
    public const string Instructor = "instructor"; // Admin + TrainingManager + Instructor
    public const string Trainee = "trainee";
}

public static class AuthSetup
{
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
                    OnChallenge = ctx =>
                    {
                        ctx.HandleResponse();
                        return ExceptionMiddleware.WriteAsync(
                            ctx.HttpContext,
                            StatusCodes.Status401Unauthorized,
                            new ErrorResponse(ErrorCodes.AuthRequired, "Cần đăng nhập", []));
                    },
                    OnForbidden = ctx => ExceptionMiddleware.WriteAsync(
                        ctx.HttpContext,
                        StatusCodes.Status403Forbidden,
                        new ErrorResponse(ErrorCodes.Forbidden, "Không có quyền thực hiện", [])),
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.Admin, p => p.RequireRole(nameof(UserRole.Admin)))
            .AddPolicy(Policies.Manager, p => p.RequireRole(nameof(UserRole.Admin), nameof(UserRole.TrainingManager)))
            .AddPolicy(Policies.Instructor, p => p.RequireRole(
                nameof(UserRole.Admin), nameof(UserRole.TrainingManager), nameof(UserRole.Instructor)))
            .AddPolicy(Policies.Trainee, p => p.RequireRole(nameof(UserRole.Trainee)));

        return services;
    }

    /// <summary>Id người dùng đang đăng nhập (claim "sub").</summary>
    public static Guid GetUserId(this ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirstValue("sub"), out var id)
            ? id
            : throw new AppException(ErrorCodes.AuthRequired, "Cần đăng nhập", AppErrorKind.Unauthorized);
}
