using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Vehicles;
using AGVS.DAL.Entities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace AGVS.API.Endpoints;

/// <summary>
/// Thêm phương tiện mới trên Portal (W-04, hội đồng 12/12, contract.54): loại, bản nháp, model GLB, cây bộ phận, hoạt động. Soạn: chỉ Training
/// Manager. File model: mọi người đã đăng nhập (Unity tải về), bản nháp chỉ Training Manager.
/// </summary>
public static class VehicleAuthoringEndpoints
{
    /// <summary>
    /// Bằng giới hạn của nginx / Cloudflare. Giới hạn thật là VehicleModels:MaxUploadBytes (50 MB); nhận tới 100 MB để file vừa quá cỡ vẫn được trả
    /// câu lỗi rõ ràng thay vì bị Kestrel ngắt kết nối.
    /// </summary>
    private const long MaxRequestBytes = 100L * 1024 * 1024;

    public static RouteGroupBuilder MapVehicleAuthoringEndpoints(this RouteGroupBuilder api)
    {
        MapTypes(api);
        MapFiles(api);
        var vehicles = api.MapGroup("/vehicles").WithTags("Vehicles").RequireAuthorization(Policies.Manager);
        MapLifecycle(vehicles);
        MapModels(vehicles);
        MapComponents(vehicles);
        return api;
    }

    private static void MapTypes(RouteGroupBuilder api)
    {
        api.MapGet("/vehicle-types", (IVehicleAuthoringService service, CancellationToken ct) => service.ListTypesAsync(ct))
            .WithTags("Vehicles").RequireAuthorization(Policies.Portal)
            .WithSummary("Loại phương tiện (nhóm VEHICLE / EQUIPMENT = tab ở S-02)")
            .Produces<IReadOnlyList<VehicleTypeDto>>();

        api.MapPost("/vehicle-types", async (VehicleTypeInput body, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
                TypedResults.Created("/api/v1/vehicle-types", await service.CreateTypeAsync(http.User.GetUserId(), body, ct)))
            .WithTags("Vehicles").RequireAuthorization(Policies.Manager)
            .WithSummary("Thêm loại phương tiện")
            .Produces<VehicleTypeDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        api.MapGet("/action-types", (IVehicleAuthoringService service, CancellationToken ct) => service.ListActionTypesAsync(ct))
            .WithTags("Vehicles").RequireAuthorization(Policies.Portal)
            .WithSummary("Kiểu chuyển động kèm định nghĩa tham số (Web sinh ô nhập từ đây)")
            .Produces<IReadOnlyList<ActionTypeDto>>();
    }

    private static void MapLifecycle(RouteGroupBuilder vehicles)
    {
        vehicles.MapPost("/", async (CreateVehicleRequest body, HttpContext http, IVehicleAuthoringService service, ICatalogService catalog, CancellationToken ct) =>
            {
                var id = await service.CreateAsync(http.User.GetUserId(), body, ct);
                return TypedResults.Created($"/api/v1/vehicles/{id}", await catalog.GetVehicleAsync(id, ct));
            })
            .WithSummary("Tạo phương tiện mới (bản nháp, chỉ để Tìm hiểu xe)")
            .Produces<VehicleDetailDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        vehicles.MapDelete("/{vehicleId:guid}", async (Guid vehicleId, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
            {
                await service.DeleteAsync(http.User.GetUserId(), vehicleId, ct);
                return TypedResults.NoContent();
            })
            .WithSummary("Xoá bản nháp kèm model, bộ phận, hoạt động")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        vehicles.MapDelete("/{vehicleId:guid}/purge", async (Guid vehicleId, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
            {
                await service.PurgeAsync(http.User.GetUserId(), vehicleId, ct);
                return TypedResults.NoContent();
            })
            .WithSummary("Xoá vĩnh viễn xe / thiết bị trong thùng rác kèm model, bộ phận, hoạt động và file GLB")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        vehicles.MapGet("/{vehicleId:guid}/readiness", (Guid vehicleId, IVehicleAuthoringService service, CancellationToken ct) => service.CheckAsync(vehicleId, ct))
            .WithSummary("Còn thiếu gì để đưa vào sử dụng")
            .Produces<VehicleReadinessDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        vehicles.MapPost("/{vehicleId:guid}/publish", async (Guid vehicleId, HttpContext http, IVehicleAuthoringService service, ICatalogService catalog, CancellationToken ct) =>
            {
                await service.PublishAsync(http.User.GetUserId(), vehicleId, ct);
                return await catalog.GetVehicleAsync(vehicleId, ct);
            })
            .WithSummary("Đưa vào sử dụng: Unity đang mở nhận được ngay (VEHICLE_INCOMPLETE kèm danh sách phần còn thiếu)")
            .Produces<VehicleDetailDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);
    }

    private static void MapModels(RouteGroupBuilder vehicles)
    {
        vehicles.MapGet("/{vehicleId:guid}/models", (Guid vehicleId, IVehicleAuthoringService service, CancellationToken ct) => service.ListModelsAsync(vehicleId, ct))
            .WithSummary("Các bản model của phương tiện, mới trước")
            .Produces<IReadOnlyList<VehicleModelDto>>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        vehicles.MapPost("/models/inspect", async (HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
            {
                var file = await FormFile(http, "Chọn file GLB", ct);
                await using var stream = file.OpenReadStream();
                return await service.InspectModelAsync(file.FileName, stream, ct);
            })
            .WithSummary("Đọc thử file GLB (không lưu): bộ phận P_, clip, số tam giác, lỗi / cảnh báo như lúc tải lên (contract.62)")
            .Accepts<IFormFile>("multipart/form-data")
            .Produces<ModelInspectionDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .WithMetadata(new RequestSizeLimitAttribute(MaxRequestBytes))
            .DisableAntiforgery();

        vehicles.MapPost("/{vehicleId:guid}/models", async (Guid vehicleId, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
            {
                var file = await FormFile(http, "Chọn file GLB", ct);
                await using var stream = file.OpenReadStream();
                var created = await service.UploadModelAsync(http.User.GetUserId(), vehicleId, file.FileName, stream, ct);
                return TypedResults.Created($"/api/v1/vehicles/{vehicleId}/models/{created.Id}/file", created);
            })
            .WithSummary("Tải model GLB 2.0 (tối đa 50 MB, 400.000 tam giác, ảnh PNG / JPEG ≤ 2048); bản đầu dùng luôn, bản sau phải bấm chuyển")
            .Accepts<IFormFile>("multipart/form-data")
            .Produces<VehicleModelDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .WithMetadata(new RequestSizeLimitAttribute(MaxRequestBytes))
            .DisableAntiforgery();

        vehicles.MapPost("/{vehicleId:guid}/models/{modelId:guid}/activate", (Guid vehicleId, Guid modelId, ActivateModelRequest body, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
                service.ActivateModelAsync(http.User.GetUserId(), vehicleId, modelId, body, ct))
            .WithSummary("Chuyển sang dùng bản model này, kèm gán lại tên mảnh / animation đã đổi")
            .Produces<VehicleModelDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        vehicles.MapPost("/{vehicleId:guid}/structure/extract", (Guid vehicleId, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
                service.ExtractStructureAsync(http.User.GetUserId(), vehicleId, ct))
            .WithSummary("Lấy cấu trúc từ model: tạo / cập nhật bộ phận theo node P_ của model đang dùng, thêm hoạt động nháp")
            .Produces<ExtractStructureResult>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        vehicles.MapDelete("/{vehicleId:guid}/models/{modelId:guid}", async (Guid vehicleId, Guid modelId, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
            {
                await service.DeleteModelAsync(http.User.GetUserId(), vehicleId, modelId, ct);
                return TypedResults.NoContent();
            })
            .WithSummary("Xoá một bản model không còn dùng")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        vehicles.MapPut("/{vehicleId:guid}/models/{modelId:guid}/thumbnail", async (Guid vehicleId, Guid modelId, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
            {
                var file = await FormFile(http, "Chọn ảnh đại diện", ct);
                await using var stream = file.OpenReadStream();
                await service.SetThumbnailAsync(http.User.GetUserId(), vehicleId, modelId, stream, ct);
                return TypedResults.NoContent();
            })
            .WithSummary("Ảnh đại diện (Web chụp từ khung 3D): PNG / JPEG ≤ 1 MB, 16 – 1024 điểm ảnh")
            .Accepts<IFormFile>("multipart/form-data")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .DisableAntiforgery();
    }

    private static void MapComponents(RouteGroupBuilder vehicles)
    {
        vehicles.MapPut("/{vehicleId:guid}/components/tree", async (Guid vehicleId, ComponentTreeRequest body, HttpContext http, IVehicleAuthoringService service, ICatalogService catalog, CancellationToken ct) =>
            {
                await service.MoveComponentsAsync(http.User.GetUserId(), vehicleId, body, ct);
                return await catalog.GetVehicleAsync(vehicleId, ct);
            })
            .WithSummary("Sắp lại cây bộ phận (gửi đủ mọi bộ phận, tối đa 3 cấp)")
            .Produces<VehicleDetailDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        vehicles.MapPut("/{vehicleId:guid}/components/{componentId:guid}/anchor", async (Guid vehicleId, Guid componentId, ComponentAnchorRequest body, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
            {
                await service.SetAnchorAsync(http.User.GetUserId(), vehicleId, componentId, body, ct);
                return TypedResults.NoContent();
            })
            .WithSummary("Đặt chấm của bộ phận ở màn Tìm hiểu (hệ GLB); anchor null = bản mô phỏng tự tính (contract.63)")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        vehicles.MapGet("/{vehicleId:guid}/actions", (Guid vehicleId, IVehicleAuthoringService service, CancellationToken ct) => service.ListActionsAsync(vehicleId, ct))
            .WithSummary("Mọi hoạt động của phương tiện kèm bước và chuyển động")
            .Produces<IReadOnlyList<ComponentActionDto>>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        vehicles.MapPost("/{vehicleId:guid}/components/{componentId:guid}/actions", async (Guid vehicleId, Guid componentId, ComponentActionInput body, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
                TypedResults.Created($"/api/v1/vehicles/{vehicleId}/actions", await service.CreateActionAsync(http.User.GetUserId(), vehicleId, componentId, body, ct)))
            .WithSummary("Thêm hoạt động cho bộ phận (lưu trọn các bước trong một lần)")
            .Produces<ComponentActionDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        vehicles.MapPut("/{vehicleId:guid}/actions/{actionId:guid}", (Guid vehicleId, Guid actionId, ComponentActionInput body, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
                service.UpdateActionAsync(http.User.GetUserId(), vehicleId, actionId, body, ct))
            .WithSummary("Sửa hoạt động: thay trọn các bước")
            .Produces<ComponentActionDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        vehicles.MapPut("/{vehicleId:guid}/actions/{actionId:guid}/status", (Guid vehicleId, Guid actionId, SetActiveStatusRequest body, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
                service.SetActionStatusAsync(http.User.GetUserId(), vehicleId, actionId, body, ct))
            .WithSummary("Ngừng dùng / dùng lại hoạt động")
            .Produces<ComponentActionDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        vehicles.MapDelete("/{vehicleId:guid}/actions/{actionId:guid}", async (Guid vehicleId, Guid actionId, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
            {
                await service.DeleteActionAsync(http.User.GetUserId(), vehicleId, actionId, ct);
                return TypedResults.NoContent();
            })
            .WithSummary("Xoá hoạt động")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }

    private static void MapFiles(RouteGroupBuilder api)
    {
        // Không nằm trong nhóm Portal / Manager: học viên mở từ Unity cũng phải tải được
        api.MapGet("/vehicles/{vehicleId:guid}/models/{modelId:guid}/file", (Guid vehicleId, Guid modelId, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
                SendFile(vehicleId, modelId, false, http, service, ct))
            .WithTags("Vehicles").RequireAuthorization()
            .WithSummary("File GLB của bản model (có Range để tải tiếp, ETag = SHA-256)")
            .Produces(StatusCodes.Status200OK, contentType: "model/gltf-binary")
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        api.MapGet("/vehicles/{vehicleId:guid}/models/{modelId:guid}/thumbnail", (Guid vehicleId, Guid modelId, HttpContext http, IVehicleAuthoringService service, CancellationToken ct) =>
                SendFile(vehicleId, modelId, true, http, service, ct))
            .WithTags("Vehicles").RequireAuthorization()
            .WithSummary("Ảnh đại diện của bản model")
            .Produces(StatusCodes.Status200OK, contentType: "image/png")
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> SendFile(Guid vehicleId, Guid modelId, bool thumbnail, HttpContext http, IVehicleAuthoringService service, CancellationToken ct)
    {
        var file = await service.GetFileAsync(vehicleId, modelId, thumbnail, http.User.IsInRole(nameof(UserRole.TrainingManager)), ct)
            ?? throw new AppException(ErrorCodes.NotFound, thumbnail ? "Chưa có ảnh đại diện" : "Không tìm thấy file model", AppErrorKind.NotFound);
        // Một bản model không bao giờ đổi nội dung; ảnh thì đổi được nên trình duyệt phải hỏi lại theo ETag
        http.Response.Headers.CacheControl = thumbnail ? "private, no-cache" : "private, max-age=31536000, immutable";
        return Results.File(file.Path, file.ContentType, entityTag: new EntityTagHeaderValue($"\"{file.Sha256}\""), enableRangeProcessing: true);
    }

    private static async Task<IFormFile> FormFile(HttpContext http, string message, CancellationToken ct)
    {
        IFormFile? file = null;
        if (http.Request.HasFormContentType)
        {
            try
            {
                file = (await http.Request.ReadFormAsync(ct)).Files.GetFile("file");
            }
            catch (BadHttpRequestException e) when (e.StatusCode == StatusCodes.Status413PayloadTooLarge)
            {
                message = "File quá lớn";
            }
        }
        return file ?? throw new AppException(ErrorCodes.ValidationFailed, message) { Details = [new ErrorDetail("file", message)] };
    }
}
