using System.Text.Json;

using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Modules.Client;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace AGVS.API.Endpoints;

/// <summary>Nội dung và bài tập đồng bộ cho Simulation Client (Table 8 #6, #7; CLIENT_ACCESS: mọi vai trò trừ Admin).</summary>
public static class ClientContentEndpoints
{
    public static RouteGroupBuilder MapClientContentEndpoints(this RouteGroupBuilder api)
    {
        var g = api.MapGroup("/client").WithTags("ClientContent").RequireAuthorization(Policies.Client);

        g.MapGet("/content", async ([FromHeader(Name = "If-None-Match")] string? ifNoneMatch, HttpContext http, IClientContentService service, CancellationToken ct) =>
            {
                var result = await service.GetContentAsync(ifNoneMatch, ct);
                http.Response.Headers[HeaderNames.ETag] = $"\"{result.ContentVersion}\"";
                return result.Package is null ? Results.StatusCode(StatusCodes.Status304NotModified) : Results.Ok(result.Package);
            })
            .WithSummary("Gói nội dung đồng bộ khi Unity khởi động: xe, bộ phận, bản đồ, kịch bản, thời tiết, chấm điểm, tốc độ, sự cố; 304 khi If-None-Match khớp contentVersion")
            .Produces<ClientContentPackageDto>()
            .Produces(StatusCodes.Status304NotModified)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

        g.MapGet("/exercises", (HttpContext http, IClientContentService service, CancellationToken ct) =>
                service.GetExercisesAsync(http.User.GetUserId(), ct))
            .WithSummary("Bài tập của người dùng trong Unity: học (mọi vai trò), luyện tập + bài giao (học viên), demo + chạy thử (giảng viên, Training Manager)")
            .Produces<ClientExerciseDeliveryDto>()
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

        // Duy 09/12 (contract.46): Server-Sent Events — Portal lưu xe / bộ phận / kịch bản / cấu hình thì gửi "content-changed",
        // Unity đang mở tải lại /client/content (ETag) và cập nhật liền. 25 giây gửi một dòng ping để Cloudflare / nginx không cắt.
        g.MapGet("/events", async (HttpContext http, IContentChangeNotifier notifier, CancellationToken ct) =>
            {
                http.Response.ContentType = "text/event-stream";
                http.Response.Headers.CacheControl = "no-cache";
                http.Response.Headers["X-Accel-Buffering"] = "no"; // nginx không gom đệm
                using var subscription = notifier.Subscribe();
                try
                {
                    await http.Response.WriteAsync("retry: 3000\n: connected\n\n", ct);
                    await http.Response.Body.FlushAsync(ct);
                    while (!ct.IsCancellationRequested)
                    {
                        using var wait = CancellationTokenSource.CreateLinkedTokenSource(ct);
                        wait.CancelAfter(PingInterval);
                        string frame;
                        try
                        {
                            var change = await subscription.Reader.ReadAsync(wait.Token);
                            var data = JsonSerializer.Serialize(new { scope = change.Scope, at = change.At });
                            frame = $"event: content-changed\ndata: {data}\n\n";
                        }
                        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
                        {
                            frame = ": ping\n\n";
                        }
                        await http.Response.WriteAsync(frame, ct);
                        await http.Response.Body.FlushAsync(ct);
                    }
                }
                catch (OperationCanceledException)
                {
                    // Unity đóng kết nối / máy chủ tắt
                }
            })
            .WithSummary("Luồng sự kiện (text/event-stream): content-changed khi Portal đổi dữ liệu của /client/content; Unity nghe để cập nhật liền")
            .Produces(StatusCodes.Status200OK, contentType: "text/event-stream")
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

        return api;
    }

    private static readonly TimeSpan PingInterval = TimeSpan.FromSeconds(25);
}
