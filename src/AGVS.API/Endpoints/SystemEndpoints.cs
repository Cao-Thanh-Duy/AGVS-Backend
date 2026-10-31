using System.Reflection;

using AGVS.API.Middleware;
using AGVS.BLL.Modules.Releases;
using AGVS.DAL.Entities;

using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace AGVS.API.Endpoints;

public sealed record HealthResponse(string Status, string Version);

public static class SystemEndpoints
{
    private static readonly string Version =
        typeof(SystemEndpoints).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            .Split('+')[0] ?? "0.0.0";

    /// <summary>GET /health (hạ tầng, Docker) và /api/v1/health (Web hiển thị chấm "Máy chủ hoạt động").</summary>
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app, RouteGroupBuilder api)
    {
        var options = new HealthCheckOptions
        {
            // Healthy → "ok"; Degraded/Unhealthy → "degraded" (vẫn 200 để Web đọc được, chi tiết xem log)
            ResultStatusCodes =
            {
                [HealthStatus.Healthy] = StatusCodes.Status200OK,
                [HealthStatus.Degraded] = StatusCodes.Status200OK,
                [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable,
            },
            ResponseWriter = (ctx, report) => ctx.Response.WriteAsJsonAsync(
                new HealthResponse(report.Status == HealthStatus.Healthy ? "ok" : "degraded", Version)),
        };
        app.MapHealthChecks("/health", options);
        api.MapHealthChecks("/health", options).WithTags("System");
        return app;
    }

    public static RouteGroupBuilder MapReleaseEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/launcher/releases/latest", (IReleaseService service, CancellationToken ct) =>
                service.GetLatestAsync(ReleaseApp.Launcher, ct))
            .WithTags("Releases")
            .WithSummary("Bộ cài Launcher mới nhất (công khai — trang tải của Web)")
            .Produces<ReleaseDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .AllowAnonymous();

        api.MapGet("/launcher/update", async (IReleaseService service, CancellationToken ct) =>
                await service.GetLauncherUpdateAsync(ct) is { } update ? Results.Ok(update) : Results.NoContent())
            .WithTags("Releases")
            .WithSummary("Bản Launcher mới nhất cho tauri-plugin-updater (công khai, BR-45)")
            .Produces<LauncherUpdateDto>()
            .Produces(StatusCodes.Status204NoContent)
            .AllowAnonymous();

        api.MapGet("/client/version", (IReleaseService service, CancellationToken ct) =>
                service.GetClientVersionAsync(ct))
            .WithTags("Releases")
            .WithSummary("Bản Simulation Client đang phát hành (Launcher kiểm tra cập nhật)")
            .Produces<ClientVersionDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .RequireAuthorization();
        return api;
    }
}
