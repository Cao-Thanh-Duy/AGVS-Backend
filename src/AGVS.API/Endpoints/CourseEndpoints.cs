using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Modules.Courses;
using AGVS.BLL.Modules.Results.Dtos;
using AGVS.DAL.Entities;

using Microsoft.AspNetCore.Mvc;

namespace AGVS.API.Endpoints;

/// <summary>
/// Khoá học (contract.53, nhận xét hội đồng 12/12): giảng viên và Training Manager xem (chọn khoá khi tạo lớp, báo cáo khoá);
/// chỉ Training Manager tạo / sửa / kết thúc / mở lại (Duy 14/12).
/// </summary>
public static class CourseEndpoints
{
    public static RouteGroupBuilder MapCourseEndpoints(this RouteGroupBuilder api)
    {
        var g = api.MapGroup("/courses").WithTags("Courses").RequireAuthorization(Policies.Instructor);

        g.MapGet("/", ([FromQuery] string? status, [FromQuery] string? q, ICourseService service, CancellationToken ct) =>
                service.ListAsync(new ListCoursesRequest(QueryEnum.Parse<CourseStatus>(status, "status"), q), ct))
            .WithSummary("Danh sách khoá học (khoá đang mở trước)")
            .Produces<IReadOnlyList<CourseDto>>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        g.MapPost("/", async (CourseInput body, HttpContext http, ICourseService service, CancellationToken ct) =>
            {
                var created = await service.CreateAsync(http.User.GetUserId(), body, ct);
                return TypedResults.Created($"/api/v1/courses/{created.Id}", created);
            })
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Tạo khoá học (Training Manager)")
            .Produces<CourseDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        g.MapGet("/{courseId:guid}", (Guid courseId, ICourseService service, CancellationToken ct) => service.GetAsync(courseId, ct))
            .WithSummary("Chi tiết khoá học")
            .Produces<CourseDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        g.MapPut("/{courseId:guid}", (Guid courseId, CourseInput body, HttpContext http, ICourseService service, CancellationToken ct) =>
                service.UpdateAsync(http.User.GetUserId(), courseId, body, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Sửa mã, tên, mô tả, ngày bắt đầu / kết thúc (Training Manager)")
            .Produces<CourseDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        g.MapPost("/{courseId:guid}/end", (Guid courseId, HttpContext http, ICourseService service, CancellationToken ct) =>
                service.EndAsync(http.User.GetUserId(), courseId, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Kết thúc khoá học: không nhận lớp mới, lớp cũ giữ nguyên (Training Manager)")
            .Produces<CourseDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        g.MapPost("/{courseId:guid}/reopen", (Guid courseId, HttpContext http, ICourseService service, CancellationToken ct) =>
                service.ReopenAsync(http.User.GetUserId(), courseId, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Mở lại khoá học đã kết thúc (Training Manager)")
            .Produces<CourseDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        g.MapGet("/{courseId:guid}/report", (Guid courseId, HttpContext http, ICourseService service, CancellationToken ct) =>
                service.ReportAsync(http.User.GetUserId(), courseId, ct))
            .WithSummary("Báo cáo tổng kết khoá học: từng lớp và cả khoá — giảng viên chỉ thấy lớp của mình")
            .Produces<CourseReportDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        g.MapGet("/{courseId:guid}/report/file", async ([FromQuery] string? format, Guid courseId, HttpContext http, ICourseService service, CancellationToken ct) =>
            {
                var kind = QueryEnum.Parse<ResultExportFormat>(format, "format") ?? ResultExportFormat.Pdf;
                var file = await service.ExportReportAsync(http.User.GetUserId(), courseId, kind, ct);
                return Results.File(file.Content, kind == ResultExportFormat.Csv ? "text/csv; charset=utf-8" : file.ContentType, file.FileName);
            })
            .WithSummary("Bản tổng kết khoá học PDF / CSV: từng lớp, xếp loại, học viên từng lớp — giảng viên chỉ lớp của mình (contract.65)")
            .Produces(StatusCodes.Status200OK, null, "application/pdf", "text/csv")
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
        return api;
    }
}
