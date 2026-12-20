using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Common;
using AGVS.BLL.Modules.Manuals;
using AGVS.BLL.Modules.Manuals.Dtos;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace AGVS.API.Endpoints;

/// <summary>
/// Giáo trình (Duy 27/11): mỗi bản (mã + lần ban hành + sửa đổi + ngày) một dòng syllabi, Training Manager nạp PDF, máy chủ đọc mục lục và lưu
/// nguyên file (không tạo ảnh). Giáo trình là tài liệu nội bộ VJC / VJAA nên file chỉ phục vụ sau đăng nhập Portal; Web hiển thị bằng pdf.js.
/// </summary>
public static class ManualEndpoints
{
    public static RouteGroupBuilder MapManualEndpoints(this RouteGroupBuilder api)
    {
        var manuals = api.MapGroup("/manuals").WithTags("Manuals");

        manuals.MapGet("", (IManualService service, CancellationToken ct) => service.ListAsync(ct))
            .RequireAuthorization(Policies.Portal)
            .WithSummary("Mọi bản giáo trình: lần ban hành, ngày, số kịch bản đang theo bản đó, PDF đã nạp chưa")
            .Produces<IReadOnlyList<ManualSummaryDto>>();

        manuals.MapPost("/preview", async (HttpContext http, IManualService service, CancellationToken ct) =>
            {
                var form = await http.Request.ReadFormAsync(ct);
                var file = form.Files.GetFile("file")
                    ?? throw new AppException(ErrorCodes.ValidationFailed, "Chọn file PDF giáo trình") { Details = [new ErrorDetail("file", "Chọn file PDF giáo trình")] };
                await using var stream = file.OpenReadStream();
                return await service.PreviewAsync(http.User.GetUserId(), file.FileName, stream, ct);
            })
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Đọc PDF giáo trình (mã, lần ban hành, ngày, mục lục) để xác nhận — chưa lưu gì, giữ 30 phút")
            .Accepts<IFormFile>("multipart/form-data")
            .Produces<ManualUploadPreviewDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .WithMetadata(new DisableRequestSizeLimitAttribute(), new RequestFormLimitsAttribute { MultipartBodyLengthLimit = long.MaxValue })
            .DisableAntiforgery();

        manuals.MapPost("/preview/{uploadId:guid}/confirm", (Guid uploadId, ConfirmManualUploadRequest body, HttpContext http, IManualService service, CancellationToken ct) =>
                service.ConfirmAsync(http.User.GetUserId(), uploadId, body, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Lưu PDF đã xem trước thành bản giáo trình (cùng bản thì thay file cũ, khác thì thêm bản mới)")
            .Produces<ManualDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        api.MapPut("/syllabi/{syllabusId:guid}/vehicles", (Guid syllabusId, SetManualVehiclesRequest body, HttpContext http, IManualService service, CancellationToken ct) =>
                service.SetVehiclesAsync(http.User.GetUserId(), syllabusId, body, ct))
            .WithTags("Manuals")
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Đặt lại xe / thiết bị dùng một bản giáo trình (ít nhất một)")
            .Produces<ManualSummaryDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        var manual = api.MapGroup("/syllabi/{syllabusId:guid}/manual").WithTags("Manuals");

        manual.MapGet("", (Guid syllabusId, IManualService service, CancellationToken ct) => service.GetManualAsync(syllabusId, ct))
            .RequireAuthorization(Policies.Portal)
            .WithSummary("Bản giáo trình: PDF đã nạp, các trang (số in, cỡ trang), mục lục")
            .Produces<ManualDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        manual.MapGet("/file", async (Guid syllabusId, HttpContext http, IManualService service, CancellationToken ct) =>
            {
                var file = await service.GetFileAsync(syllabusId, ct)
                    ?? throw new AppException(ErrorCodes.NotFound, "Bản giáo trình này chưa có PDF", AppErrorKind.NotFound);
                // file cố định theo nội dung (nạp lại = SHA khác): cache trên trình duyệt, không cache chung (cần đăng nhập)
                http.Response.Headers.CacheControl = "private, max-age=86400";
                return Results.File(file.Path, "application/pdf", entityTag: new EntityTagHeaderValue($"\"{file.Sha256}\""), enableRangeProcessing: true);
            })
            .RequireAuthorization(Policies.Portal)
            .WithSummary("File PDF của bản giáo trình (Web hiển thị bằng pdf.js)")
            .Produces(StatusCodes.Status200OK, contentType: "application/pdf")
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        api.MapGet("/exercise-versions/{versionId:guid}/references", (Guid versionId, HttpContext http, IManualService service, CancellationToken ct) =>
                service.GetVersionReferencesAsync(http.User.GetUserId(), versionId, ct))
            .WithTags("Manuals").RequireAuthorization(Policies.Instructor)
            .WithSummary("Tham chiếu giáo trình của một phiên bản bài tập: mục, trang có ảnh, khung tiêu đề, câu trích, chỗ dùng")
            .Produces<ExerciseReferencesDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
        return api;
    }
}
