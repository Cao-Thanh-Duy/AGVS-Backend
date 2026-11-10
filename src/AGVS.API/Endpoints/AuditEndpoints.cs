using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Modules.Audit;

using Microsoft.AspNetCore.Mvc;

namespace AGVS.API.Endpoints;

/// <summary>Nhật ký kiểm tra W-14 (SRS 3.5.5) — chỉ Administrator (AUDIT_VIEW). Chỉ đọc, không có sửa / xoá.</summary>
public static class AuditEndpoints
{
    public static RouteGroupBuilder MapAuditEndpoints(this RouteGroupBuilder api)
    {
        var g = api.MapGroup("/audit-logs").WithTags("AuditLog").RequireAuthorization(Policies.Admin);

        g.MapGet("/", ([FromQuery] int? page, [FromQuery] int? pageSize, [FromQuery] Guid? userId, [FromQuery] string? action,
                [FromQuery] string? targetType, [FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? to,
                IAuditLogService service, CancellationToken ct) =>
                service.ListAsync(new ListAuditLogsRequest(page ?? 1, pageSize ?? 50, userId, action, targetType, from, to), ct))
            .WithSummary("Nhật ký kiểm tra (W-14), mới nhất trước — mặc định 7 ngày, tối đa 12 tháng, 50 dòng / trang")
            .Produces<AuditLogPageDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden);

        g.MapGet("/export", async ([FromQuery] Guid? userId, [FromQuery] string? action, [FromQuery] string? targetType,
                [FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? to, IAuditLogService service, CancellationToken ct) =>
            {
                var file = await service.ExportAsync(new ListAuditLogsRequest(1, 1, userId, action, targetType, from, to), ct);
                return Results.File(file.Content, "text/csv; charset=utf-8", file.FileName);
            })
            .WithSummary("Xuất CSV đúng các dòng đã lọc (tối đa 50.000 dòng)")
            .Produces(StatusCodes.Status200OK, contentType: "text/csv")
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        return api;
    }
}
