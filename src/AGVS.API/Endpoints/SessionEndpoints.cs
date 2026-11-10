using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Modules.Sessions;
using AGVS.BLL.Modules.Sessions.Dtos;

namespace AGVS.API.Endpoints;

/// <summary>
/// Phiên tập của Simulation Client (SRS 3.12.10; CLIENT_ACCESS: mọi vai trò trừ Admin): đăng ký IN_PROGRESS, heartbeat 30 giây,
/// lô telemetry và bản ghi cuối. Backend chấm lại điểm (BR-17); gửi lại cùng sessionId không nhân đôi (NFR-11).
/// </summary>
public static class SessionEndpoints
{
    public static RouteGroupBuilder MapSessionEndpoints(this RouteGroupBuilder api)
    {
        var g = api.MapGroup("/sessions").WithTags("Sessions").RequireAuthorization(Policies.Client);

        g.MapPost("/start", async (StartSessionRequest body, HttpContext http, ISessionService service, CancellationToken ct) =>
            {
                var (session, created) = await service.StartAsync(http.User.GetUserId(), body, ct);
                return created ? Results.Created($"/api/v1/sessions/{session.SessionId}", session) : Results.Ok(session);
            })
            .WithSummary("Đăng ký phiên IN_PROGRESS khi bấm Start (BR-41); gửi lại cùng sessionId trả 200")
            .Produces<SessionStartedDto>(StatusCodes.Status201Created)
            .Produces<SessionStartedDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        g.MapPost("/{sessionId:guid}/heartbeat", async (Guid sessionId, SessionHeartbeat body, HttpContext http, ISessionService service, CancellationToken ct) =>
            {
                await service.HeartbeatAsync(http.User.GetUserId(), sessionId, body, ct);
                return Results.NoContent();
            })
            .WithSummary("Heartbeat mỗi 30 giây kèm giai đoạn hiện tại; quá 10 phút không có thì phiên bị đóng ABORTED (BR-41)")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        g.MapPost("/{sessionId:guid}/telemetry", async (Guid sessionId, TelemetryBatch body, HttpContext http, ISessionService service, CancellationToken ct) =>
            {
                await service.UploadTelemetryAsync(http.User.GetUserId(), sessionId, body, ct);
                return Results.NoContent();
            })
            .WithSummary("Gửi một lô telemetry (tối đa 1500 mẫu); khoá sessionId + sequence, gửi lại không nhân đôi")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        g.MapPost("/", async (SessionRecord body, HttpContext http, ISessionService service, CancellationToken ct) =>
            {
                var (result, created) = await service.SubmitAsync(http.User.GetUserId(), body, ct);
                return created ? Results.Created($"/api/v1/sessions/{result.SessionId}", result) : Results.Ok(result);
            })
            .WithSummary("Nộp bản ghi phiên khi kết thúc — Backend chấm lại điểm (BR-17), lưu trong một transaction (BR-18a); gửi lại trả 200 kết quả cũ")
            .Produces<SessionResultDto>(StatusCodes.Status201Created)
            .Produces<SessionResultDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        return api;
    }
}
