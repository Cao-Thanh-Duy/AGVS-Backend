using System.Reflection;

using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Common;
using AGVS.BLL.Modules.Releases;
using AGVS.DAL.Entities;

using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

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
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .RequireAuthorization(Policies.Client); // CLIENT_ACCESS như hợp đồng (QA 03/12: trước đây Admin cũng đọc được)

        // W-15 (RELEASE_MANAGE = Admin, BR-12)
        var releases = api.MapGroup("/client-releases").WithTags("Releases").RequireAuthorization(Policies.Admin);

        releases.MapGet("", (string? app, bool? trash, int? page, int? pageSize, IReleaseService service, CancellationToken ct) =>
                service.ListAsync(QueryEnum.Parse<ReleaseApp>(app, "app"), trash ?? false, page ?? 1, pageSize ?? 20, ct))
            .WithSummary("Lịch sử bản phát hành Simulation Client và Launcher (W-15); trash=true là thùng rác")
            .Produces<ClientReleasePageDto>();

        releases.MapPost("", async (HttpContext http, IReleaseService service, IOptions<ReleaseStorageOptions> options, CancellationToken ct) =>
            {
                var form = await http.Request.ReadFormAsync(ct);
                var package = form.Files.GetFile("package")
                    ?? throw new AppException(ErrorCodes.ValidationFailed, "Chọn file gói cài") { Details = [new ErrorDetail("package", "Chọn file gói cài")] };
                var app = QueryEnum.Parse<ReleaseApp>(form["app"].ToString(), "app") ?? ReleaseApp.Simulator;
                var baseUrl = string.IsNullOrWhiteSpace(options.Value.PublicBaseUrl)
                    ? $"{http.Request.Scheme}://{http.Request.Host}{http.Request.PathBase}"
                    : options.Value.PublicBaseUrl;
                await using var stream = package.OpenReadStream();
                var created = await service.PublishAsync(http.User.GetUserId(), new UploadReleaseCommand(
                    app, form["version"].ToString(), package.FileName, stream,
                    form["signature"].ToString() is { Length: > 0 } sig ? sig : null,
                    bool.TryParse(form["mandatory"].ToString(), out var mandatory) && mandatory,
                    form["releaseNotes"].ToString(), baseUrl), ct);
                return Results.Created($"/api/v1/client-releases/{created.Id}", created);
            })
            .WithSummary("Tải lên và phát hành bản mới (UC-04): SHA-256 tính khi tải, phiên bản phải lớn hơn bản đang phát hành")
            .Accepts<IFormFile>("multipart/form-data")
            .Produces<ClientReleaseDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity)
            // bản build Simulator ~2 GB: bỏ giới hạn body của Kestrel cho riêng route này, form giới hạn theo Releases:MaxPackageBytes
            .WithMetadata(new DisableRequestSizeLimitAttribute(), new RequestFormLimitsAttribute { MultipartBodyLengthLimit = long.MaxValue })
            .DisableAntiforgery();

        releases.MapPost("/{releaseId:guid}/rollback", (Guid releaseId, HttpContext http, IReleaseService service, CancellationToken ct) =>
                service.RollbackAsync(http.User.GetUserId(), releaseId, ct))
            .WithSummary("Thu hồi bản đang phát hành, phát hành lại bản trước (UC-05)")
            .Produces<ClientReleaseDto>()
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        releases.MapDelete("/{releaseId:guid}", (Guid releaseId, HttpContext http, IReleaseService service, CancellationToken ct) =>
                service.TrashAsync(http.User.GetUserId(), releaseId, ct))
            .WithSummary("Chuyển bản không còn dùng vào thùng rác (file giữ lại, khôi phục được)")
            .Produces<ClientReleaseDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        releases.MapPost("/{releaseId:guid}/restore", (Guid releaseId, HttpContext http, IReleaseService service, CancellationToken ct) =>
                service.RestoreAsync(http.User.GetUserId(), releaseId, ct))
            .WithSummary("Khôi phục bản trong thùng rác về lịch sử")
            .Produces<ClientReleaseDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        releases.MapDelete("/{releaseId:guid}/purge", async (Guid releaseId, HttpContext http, IReleaseService service, CancellationToken ct) =>
            {
                await service.PurgeAsync(http.User.GetUserId(), releaseId, ct);
                return Results.NoContent();
            })
            .WithSummary("Xoá vĩnh viễn bản trong thùng rác: xoá file gói khỏi máy chủ")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        // Tải gói: công khai như trang tải Launcher; Range để Launcher tải tiếp khi đứt mạng (LCH-02)
        api.MapGet("/downloads/{app}/{version}/{fileName}", async (string app, string version, string fileName, HttpContext http,
                IReleaseStorage storage, IReleaseService releases, CancellationToken ct) =>
            {
                if (storage.Resolve(app, version, fileName) is not { } path) return Results.NotFound();
                // Đếm lượt tải (dashboard Admin): chỉ yêu cầu tải từ đầu file — tải tiếp (Range bắt đầu > 0) và HEAD không tính
                if (HttpMethods.IsGet(http.Request.Method) && IsFromStart(http.Request.Headers.Range.ToString()))
                    await releases.RecordDownloadAsync(app, version, fileName, ct);
                return Results.File(path, "application/octet-stream", fileName, enableRangeProcessing: true);
            })
            .WithTags("Releases")
            .WithSummary("Tải gói cài của bản phát hành (hỗ trợ Range — tải tiếp)")
            .Produces(StatusCodes.Status200OK, contentType: "application/octet-stream")
            .Produces(StatusCodes.Status404NotFound)
            .AllowAnonymous();
        return api;
    }

    /// <summary>Không có Range, hoặc Range bắt đầu từ byte 0 ("bytes=0-…").</summary>
    internal static bool IsFromStart(string range) =>
        string.IsNullOrWhiteSpace(range) || range.Replace(" ", "", StringComparison.Ordinal).StartsWith("bytes=0-", StringComparison.OrdinalIgnoreCase);
}
