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

        return api;
    }
}
