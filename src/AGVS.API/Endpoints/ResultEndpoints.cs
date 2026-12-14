using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Common;
using AGVS.BLL.Modules.Results;
using AGVS.BLL.Modules.Results.Dtos;
using AGVS.DAL.Entities;

using Microsoft.AspNetCore.Mvc;

namespace AGVS.API.Endpoints;

/// <summary>
/// Kết quả và lịch sử tập (SRS 3.13): S-07 của học viên, chi tiết phiên W-13 / S-06, W-12 kết quả học viên, trang chủ Portal W-02.
/// Phạm vi dữ liệu theo BR-11 do BLL kiểm tra (giảng viên chỉ thấy lớp mình).
/// </summary>
public static class ResultEndpoints
{
    public static RouteGroupBuilder MapResultEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/me/history", (HttpContext http, IResultService service, CancellationToken ct) => service.GetHistoryAsync(http.User.GetUserId(), ct))
            .WithTags("Results").RequireAuthorization(Policies.Trainee)
            .WithSummary("Lịch sử tập của tôi (S-07): bài học đã học, luyện tập, bài giao, các phiên gần nhất")
            .Produces<PracticeHistoryDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden);

        // /sessions/in-progress khai báo trước /sessions/{id:guid}; ràng buộc guid giữ hai đường dẫn không đè nhau
        var staff = api.MapGroup("").WithTags("Results").RequireAuthorization(Policies.Instructor);

        staff.MapGet("/sessions/in-progress", ([FromQuery] Guid? classId, HttpContext http, IResultService service, CancellationToken ct) =>
                service.ListInProgressAsync(http.User.GetUserId(), classId, ct))
            .WithSummary("Học viên đang tập (W-12): phiên IN_PROGRESS của học viên các lớp của tôi (Training Manager: mọi lớp)")
            .Produces<IReadOnlyList<InProgressSessionDto>>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        staff.MapPut("/sessions/{sessionId:guid}/comment", (Guid sessionId, CommentSessionRequest body, HttpContext http, IResultService service, CancellationToken ct) =>
                service.CommentAsync(http.User.GetUserId(), sessionId, body, ct))
            .WithSummary("Nhận xét của giảng viên cho một phiên (học viên thấy ở S-07); chuỗi trống xoá nhận xét")
            .Produces<SessionSummaryDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        staff.MapGet("/results", ([FromQuery] int? page, [FromQuery] int? pageSize, [FromQuery] string? sort, [FromQuery] Guid? classId,
                [FromQuery] Guid? traineeId, [FromQuery] Guid? exerciseId, [FromQuery] string? outcome, [FromQuery] DateTimeOffset? from,
                [FromQuery] DateTimeOffset? to, [FromQuery] string? source, HttpContext http, IResultService service, CancellationToken ct) =>
                service.ListResultsAsync(http.User.GetUserId(),
                    new ListResultsRequest(Filter(classId, traineeId, exerciseId, outcome, from, to, source), page ?? 1, pageSize ?? 20, sort), ct))
            .WithSummary("Kết quả học viên (W-12): học viên × bài giao qua lớp và học viên × bài tự luyện ngoài lớp (LEARN, PRACTICE); source = CLASS | SELF lọc nguồn")
            .Produces<TraineeResultPageDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        staff.MapGet("/results/summary", ([FromQuery] Guid? classId, [FromQuery] Guid? traineeId, [FromQuery] Guid? exerciseId, [FromQuery] string? outcome,
                [FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? to, [FromQuery] string? source, HttpContext http, IResultService service, CancellationToken ct) =>
                service.GetSummaryAsync(http.User.GetUserId(), Filter(classId, traineeId, exerciseId, outcome, from, to, source), ct))
            .WithSummary("Ô tóm tắt W-12 trên cùng bộ lọc: số học viên, điểm trung bình, tỉ lệ đạt theo bài, lỗi hay gặp")
            .Produces<ResultSummaryDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden);

        staff.MapGet("/results/export", async ([FromQuery] string? format, [FromQuery] Guid? classId, [FromQuery] Guid? traineeId,
                [FromQuery] Guid? exerciseId, [FromQuery] string? outcome, [FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? to,
                [FromQuery] string? source, HttpContext http, IResultService service, CancellationToken ct) =>
            {
                var kind = QueryEnum.Parse<ResultExportFormat>(format, "format")
                    ?? throw new AppException(ErrorCodes.ValidationFailed, "Thiếu định dạng") { Details = [new ErrorDetail("format", "Chọn PDF hoặc CSV")] };
                var file = await service.ExportAsync(http.User.GetUserId(), kind, Filter(classId, traineeId, exerciseId, outcome, from, to, source), ct);
                var contentType = kind == ResultExportFormat.Csv ? "text/csv; charset=utf-8" : file.ContentType;
                return Results.File(file.Content, contentType, file.FileName);
            })
            .WithSummary("Xuất PDF / CSV đúng các dòng đã lọc (tối đa 10.000 dòng)")
            .Produces(StatusCodes.Status200OK, null, "application/pdf", "text/csv")
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        staff.MapGet("/classes/{classId:guid}/progress", (Guid classId, HttpContext http, IResultService service, CancellationToken ct) =>
                service.GetClassProgressAsync(http.User.GetUserId(), classId, ct))
            .WithSummary("Tiến độ lớp: học viên × bài giao, mỗi học viên đã làm / đạt bao nhiêu bài, số bài tự luyện ngoài lớp (contract.51)")
            .Produces<ClassProgressDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        staff.MapGet("/classes/{classId:guid}/report", async ([FromQuery] string? format, Guid classId, HttpContext http, IResultService service, CancellationToken ct) =>
            {
                var kind = QueryEnum.Parse<ResultExportFormat>(format, "format") ?? ResultExportFormat.Pdf;
                var file = await service.ExportClassReportAsync(http.User.GetUserId(), classId, kind, ct);
                return Results.File(file.Content, kind == ResultExportFormat.Csv ? "text/csv; charset=utf-8" : file.ContentType, file.FileName);
            })
            .WithSummary("Bản tổng kết lớp PDF / CSV: xếp loại từng học viên, thống kê từng bài giao (contract.56)")
            .Produces(StatusCodes.Status200OK, null, "application/pdf", "text/csv")
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // Chi tiết + đường đi: học viên xem phiên của mình nên dùng CLIENT_ACCESS (mọi vai trò trừ Admin)
        var client = api.MapGroup("/sessions").WithTags("Results").RequireAuthorization(Policies.Client);

        client.MapGet("/{sessionId:guid}", (Guid sessionId, HttpContext http, IResultService service, CancellationToken ct) =>
                service.GetSessionAsync(http.User.GetUserId(), sessionId, ct))
            .WithSummary("Chi tiết một phiên (S-06, W-13): giai đoạn, bước, vi phạm kèm điểm trừ và lời nhắc")
            .Produces<SessionDetailDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        client.MapGet("/{sessionId:guid}/track", ([FromQuery] int? everyNth, Guid sessionId, HttpContext http, IResultService service, CancellationToken ct) =>
                service.GetTrackAsync(http.User.GetUserId(), sessionId, everyNth ?? 1, ct))
            .WithSummary("Đường đi (telemetry) của phiên để vẽ trên bản đồ W-13; everyNth lấy 1 mẫu mỗi N mẫu")
            .Produces<SessionTrackDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        api.MapGet("/dashboard", (HttpContext http, IDashboardService service, CancellationToken ct) => service.GetAsync(http.User.GetUserId(), ct))
            .WithTags("Dashboard").RequireAuthorization(Policies.Portal)
            .WithSummary("Số liệu trang chủ Portal theo vai trò (W-02); ô không thuộc vai trò là null")
            .Produces<DashboardDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden);

        return api;
    }

    private static ResultFilter Filter(Guid? classId, Guid? traineeId, Guid? exerciseId, string? outcome, DateTimeOffset? from, DateTimeOffset? to,
        string? source) =>
        new(classId, traineeId, exerciseId, QueryEnum.Parse<EnrollmentStatus>(outcome, "outcome"), from, to,
            QueryEnum.Parse<ResultSource>(source, "source") ?? ResultSource.All);
}
