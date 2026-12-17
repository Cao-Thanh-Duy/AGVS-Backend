using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Modules.Catalog;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Seed;
using AGVS.DAL.Entities;

using Microsoft.AspNetCore.Mvc;

namespace AGVS.API.Endpoints;

/// <summary>
/// Danh mục W-04, W-05, P-08, P-09 (SRS 3.4.1 – 3.4.3). Đọc: PORTAL_ACCESS (bộ lọc W-07/W-08 của giảng viên cũng dùng);
/// sửa: VEHICLE_MANAGE / SCENARIO_MANAGE của Training Manager. Không có thêm kịch bản (BR-09); thêm phương tiện ở VehicleAuthoringEndpoints.
/// </summary>
public static class CatalogEndpoints
{
    public static RouteGroupBuilder MapCatalogEndpoints(this RouteGroupBuilder api)
    {
        MapVehicles(api.MapGroup("/vehicles").WithTags("Vehicles").RequireAuthorization(Policies.Portal));
        MapScenarios(api);
        return api;
    }

    private static void MapVehicles(RouteGroupBuilder vehicles)
    {
        vehicles.MapGet("/", ([FromQuery] string? status, [FromQuery] bool? trash, HttpContext http, ICatalogService service, CancellationToken ct) =>
                service.ListVehiclesAsync(QueryEnum.Parse<VehicleStatus>(status, "status"), ct, includeDrafts: CanSeeDrafts(http), trash: trash ?? false))
            .WithSummary("Danh sách xe (W-04, cũng dùng cho bộ lọc W-07/W-08); trash=true là thùng rác (chỉ Training Manager)")
            .Produces<IReadOnlyList<VehicleDto>>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        vehicles.MapGet("/{vehicleId:guid}", (Guid vehicleId, HttpContext http, ICatalogService service, CancellationToken ct) =>
                service.GetVehicleAsync(vehicleId, ct, includeDrafts: CanSeeDrafts(http)))
            .WithSummary("Chi tiết xe kèm bộ phận")
            .Produces<VehicleDetailDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        vehicles.MapPut("/{vehicleId:guid}", (Guid vehicleId, UpdateVehicleRequest body, HttpContext http, ICatalogService service, CancellationToken ct) =>
                service.UpdateVehicleAsync(http.User.GetUserId(), vehicleId, body, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Sửa thông tin xe (SRS 3.4.1) — mã, loại, asset 3D chỉ đọc")
            .Produces<VehicleDetailDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        vehicles.MapPut("/{vehicleId:guid}/status", (Guid vehicleId, SetActiveStatusRequest body, HttpContext http, ICatalogService service, CancellationToken ct) =>
                service.SetVehicleStatusAsync(http.User.GetUserId(), vehicleId, body, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Ngừng dùng / dùng lại xe — phải còn ít nhất một xe ACTIVE (LAST_ACTIVE_VEHICLE, MSG-27)")
            .Produces<VehicleDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        vehicles.MapPost("/{vehicleId:guid}/trash", (Guid vehicleId, HttpContext http, ICatalogService service, CancellationToken ct) =>
                service.TrashVehicleAsync(http.User.GetUserId(), vehicleId, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Chuyển xe / thiết bị tự thêm đang ngừng dùng vào thùng rác (giữ dữ liệu, khôi phục được)")
            .Produces<VehicleDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        vehicles.MapPost("/{vehicleId:guid}/restore", (Guid vehicleId, HttpContext http, ICatalogService service, CancellationToken ct) =>
                service.RestoreVehicleAsync(http.User.GetUserId(), vehicleId, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Khôi phục từ thùng rác — vẫn ngừng dùng")
            .Produces<VehicleDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        vehicles.MapPost("/{vehicleId:guid}/components", async (Guid vehicleId, VehicleComponentInput body, HttpContext http, ICatalogService service, CancellationToken ct) =>
            {
                var created = await service.CreateComponentAsync(http.User.GetUserId(), vehicleId, body, ct);
                return TypedResults.Created($"/api/v1/vehicles/{vehicleId}/components/{created.Id}", created);
            })
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Thêm bộ phận (SRS 3.4.2) — highlight key duy nhất trong xe (MSG-08)")
            .Produces<VehicleComponentDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        vehicles.MapPut("/{vehicleId:guid}/components/{componentId:guid}", (Guid vehicleId, Guid componentId, VehicleComponentInput body, HttpContext http, ICatalogService service, CancellationToken ct) =>
                service.UpdateComponentAsync(http.User.GetUserId(), vehicleId, componentId, body, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Sửa bộ phận")
            .Produces<VehicleComponentDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        vehicles.MapPut("/{vehicleId:guid}/components/{componentId:guid}/status", (Guid vehicleId, Guid componentId, SetActiveStatusRequest body, HttpContext http, ICatalogService service, CancellationToken ct) =>
                service.SetComponentStatusAsync(http.User.GetUserId(), vehicleId, componentId, body, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Ngừng dùng / dùng lại bộ phận — bộ phận ngừng dùng không gửi cho client")
            .Produces<VehicleComponentDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        vehicles.MapDelete("/{vehicleId:guid}/components/{componentId:guid}", async (Guid vehicleId, Guid componentId, HttpContext http, ICatalogService service, CancellationToken ct) =>
            {
                await service.DeleteComponentAsync(http.User.GetUserId(), vehicleId, componentId, ct);
                return TypedResults.NoContent();
            })
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Xoá bộ phận")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }

    /// <summary>Bản nháp phương tiện chỉ người soạn (Training Manager) thấy.</summary>
    private static bool CanSeeDrafts(HttpContext http) => http.User.IsInRole(nameof(UserRole.TrainingManager));

    private static void MapScenarios(RouteGroupBuilder api)
    {
        api.MapGet("/syllabi", (ICatalogService service, CancellationToken ct) => service.ListSyllabiAsync(ct))
            .WithTags("Scenarios").RequireAuthorization(Policies.Portal)
            .WithSummary("Giáo trình tham chiếu (VJC-VJAA-M-095, M-096)")
            .Produces<IReadOnlyList<SyllabusDto>>();

        api.MapGet("/maps", (ICatalogService service, CancellationToken ct) => service.ListMapsAsync(ct))
            .WithTags("Scenarios").RequireAuthorization(Policies.Portal)
            .WithSummary("Khu sân đỗ, tuyến, vị trí đỗ, điểm xuất phát, vùng tốc độ (chỉ đọc)")
            .Produces<IReadOnlyList<ApronMapDto>>();

        var scenarios = api.MapGroup("/scenarios").WithTags("Scenarios").RequireAuthorization(Policies.Portal);

        scenarios.MapGet("/", ([FromQuery] Guid? vehicleId, [FromQuery] string? exerciseGroup, [FromQuery] string? status, ICatalogService service, CancellationToken ct) =>
                service.ListScenariosAsync(new ListScenariosRequest(vehicleId,
                    QueryEnum.Parse<ExerciseGroup>(exerciseGroup, "exerciseGroup"), QueryEnum.Parse<CatalogStatus>(status, "status")), ct))
            .WithSummary("Danh sách kịch bản định sẵn (W-05; W-08 bước 2 lọc theo xe + nhóm)")
            .Produces<IReadOnlyList<ScenarioSummaryDto>>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        scenarios.MapGet("/{scenarioId:guid}", (Guid scenarioId, ICatalogService service, CancellationToken ct) =>
                service.GetScenarioAsync(scenarioId, ct))
            .WithSummary("Chi tiết kịch bản (mục tiêu, bước, lưu lượng sân đỗ, sự cố cho phép)")
            .Produces<ScenarioDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        scenarios.MapPut("/{scenarioId:guid}", (Guid scenarioId, UpdateScenarioRequest body, HttpContext http, ICatalogService service, CancellationToken ct) =>
                service.UpdateScenarioAsync(http.User.GetUserId(), scenarioId, body, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Cấu hình kịch bản (SRS 3.4.3) — vùng tốc độ ≤ giới hạn hệ thống (MSG-07), sự cố tối đa một lần (MSG-08)")
            .Produces<ScenarioDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        scenarios.MapPut("/{scenarioId:guid}/rule-penalties", (Guid scenarioId, UpdateRulePenaltiesRequest body, HttpContext http, IScenarioPenaltyService service, CancellationToken ct) =>
                service.UpdateAsync(http.User.GetUserId(), scenarioId, body, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Điểm trừ riêng theo loại lỗi của kịch bản (BE-PENALTY) — trong khoảng score_rules (MSG-54); bài định sẵn dùng kịch bản lên phiên bản mới")
            .Produces<ScenarioDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        scenarios.MapPut("/{scenarioId:guid}/status", (Guid scenarioId, SetActiveStatusRequest body, HttpContext http, ICatalogService service, CancellationToken ct) =>
                service.SetScenarioStatusAsync(http.User.GetUserId(), scenarioId, body, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Ngừng dùng / dùng lại kịch bản — bị chặn khi bài READY/PUBLISHED đang dùng (IN_USE, MSG-66)")
            .Produces<ScenarioSummaryDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);
    }
}
