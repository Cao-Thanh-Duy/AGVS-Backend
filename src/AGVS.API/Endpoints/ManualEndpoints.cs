using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Common;
using AGVS.BLL.Modules.Manuals;
using AGVS.BLL.Modules.Manuals.Dtos;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace AGVS.API.Endpoints;

/// <summary>
/// Ảnh trang giáo trình + mục lục (tab Tham chiếu giáo trình). Giáo trình là tài liệu nội bộ của VJC / VJAA nên ảnh chỉ
/// phục vụ sau đăng nhập Portal, không công khai. Nạp gói ảnh: Training Manager, gói do tools/manuals xuất từ PDF.
/// </summary>
public static class ManualEndpoints
{
    public static RouteGroupBuilder MapManualEndpoints(this RouteGroupBuilder api)
    {
        var manual = api.MapGroup("/syllabi/{syllabusId:guid}/manual").WithTags("Manuals");

        manual.MapGet("", (Guid syllabusId, IManualService service, CancellationToken ct) => service.GetManualAsync(syllabusId, ct))
            .RequireAuthorization(Policies.Portal)
            .WithSummary("Lần ban hành đã nạp ảnh, danh sách trang có ảnh, mục lục của giáo trình")
            .Produces<ManualDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        manual.MapGet("/pages/{pageIndex:int}", async (Guid syllabusId, int pageIndex, HttpContext http, IManualService service, CancellationToken ct) =>
            {
                var file = await service.GetPageImageAsync(syllabusId, pageIndex, ct)
                    ?? throw new AppException(ErrorCodes.NotFound, "Trang này chưa có ảnh", AppErrorKind.NotFound);
                // ảnh cố định theo nội dung (đổi ảnh = nạp lại = SHA khác): cache trên trình duyệt, không cache chung (cần đăng nhập)
                http.Response.Headers.CacheControl = "private, max-age=86400";
                return Results.File(file.Path, "image/webp", entityTag: new EntityTagHeaderValue($"\"{file.Sha256}\""));
            })
            .RequireAuthorization(Policies.Portal)
            .WithSummary("Ảnh một trang giáo trình (WebP, theo số thứ tự trang trong PDF)")
            .Produces(StatusCodes.Status200OK, contentType: "image/webp")
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        manual.MapPost("", async (Guid syllabusId, HttpContext http, IManualService service, CancellationToken ct) =>
            {
                var form = await http.Request.ReadFormAsync(ct);
                var file = form.Files.GetFile("file")
                    ?? throw new AppException(ErrorCodes.ValidationFailed, "Chọn gói zip") { Details = [new ErrorDetail("file", "Chọn gói zip")] };
                await using var stream = file.OpenReadStream();
                return await service.UploadAsync(http.User.GetUserId(), syllabusId, stream, ct);
            })
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Nạp gói ảnh trang + mục lục do tools/manuals xuất (cùng lần ban hành thì thay bản cũ)")
            .Accepts<IFormFile>("multipart/form-data")
            .Produces<ManualDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .WithMetadata(new DisableRequestSizeLimitAttribute(), new RequestFormLimitsAttribute { MultipartBodyLengthLimit = long.MaxValue })
            .DisableAntiforgery();

        api.MapGet("/manuals/usage", (IManualService service, CancellationToken ct) => service.GetUsageAsync(ct))
            .WithTags("Manuals").RequireAuthorization(Policies.Manager)
            .WithSummary("Mọi mục giáo trình đang được trích (đầu vào của script xuất ảnh)")
            .Produces<ManualUsageDto>();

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
