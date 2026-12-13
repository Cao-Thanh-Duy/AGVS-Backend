using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Modules.Seed;
using AGVS.BLL.Modules.Settings;
using AGVS.BLL.Modules.Settings.Dtos;
using AGVS.DAL.Entities;

using Microsoft.AspNetCore.Mvc;

namespace AGVS.API.Endpoints;

/// <summary>Cấu hình mô phỏng W-06 (SRS 3.5.2 – 3.5.4). Đọc: PORTAL_ACCESS; sửa: SIMULATION_MANAGE của Training Manager.</summary>
public static class SettingsEndpoints
{
    public static RouteGroupBuilder MapSettingsEndpoints(this RouteGroupBuilder api)
    {
        var g = api.MapGroup("").WithTags("SimulationSettings").RequireAuthorization(Policies.Portal);

        g.MapGet("/weather-presets", ([FromQuery] string? status, ISettingsService service, CancellationToken ct) =>
                service.ListPresetsAsync(QueryEnum.Parse<CatalogStatus>(status, "status"), ct))
            .WithSummary("Thời tiết dựng sẵn (W-06)")
            .Produces<IReadOnlyList<WeatherPresetDto>>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        g.MapPost("/weather-presets", async (WeatherPresetInput body, HttpContext http, ISettingsService service, CancellationToken ct) =>
            {
                var created = await service.CreatePresetAsync(http.User.GetUserId(), body, ct);
                return TypedResults.Created($"/api/v1/weather-presets/{created.Id}", created);
            })
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Thêm thời tiết dựng sẵn (SRS 3.5.2) — tầm nhìn 50–10.000 m, ma sát 0,30–1,00 (MSG-07), tên duy nhất (MSG-08)")
            .Produces<WeatherPresetDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        g.MapPut("/weather-presets/{presetId:guid}", (Guid presetId, WeatherPresetInput body, HttpContext http, ISettingsService service, CancellationToken ct) =>
                service.UpdatePresetAsync(http.User.GetUserId(), presetId, body, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Sửa / ngừng dùng thời tiết dựng sẵn — bị chặn khi bài READY/PUBLISHED dùng (BR-33, IN_USE, MSG-65)")
            .Produces<WeatherPresetDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        g.MapGet("/score-rules", (ISettingsService service, CancellationToken ct) => service.GetScoringAsync(ct))
            .WithSummary("Quy tắc chấm điểm mặc định và giới hạn (SRS 3.5.3)")
            .Produces<ScoringSettingsDto>();

        g.MapPut("/score-rules", async (ScoringSettingsDto body, HttpContext http, ISettingsService service, ContentSeedService seed, CancellationToken ct) =>
            {
                var result = await service.UpdateScoringAsync(http.User.GetUserId(), body, ct);
                // hội đồng 12/12: đổi hệ số nhóm lỗi thì bài định sẵn lên phiên bản mới ngay (như điểm trừ theo kịch bản); bài khác giữ phiên bản cũ
                // không dùng ct của request: hệ số đã lưu, client ngắt giữa chừng thì bài định sẵn vẫn phải lên đủ phiên bản mới
                if (body.Groups is not null) await seed.SeedAsync(CancellationToken.None);
                return result;
            })
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Lưu quy tắc chấm điểm — min ≤ mặc định ≤ max (MSG-07), va chạm tàu bay/người luôn CRITICAL (BR-16)")
            .Produces<ScoringSettingsDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        g.MapGet("/speed-limits", (ISettingsService service, CancellationToken ct) => service.GetSpeedLimitsAsync(ct))
            .WithSummary("Giới hạn tốc độ theo xe và vùng / trạng thái (SRS 3.5.4)")
            .Produces<SpeedLimitSettingsDto>();

        g.MapPut("/speed-limits", (SpeedLimitSettingsDto body, HttpContext http, ISettingsService service, CancellationToken ct) =>
                service.UpdateSpeedLimitsAsync(http.User.GetUserId(), body, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Lưu giới hạn tốc độ (1–40 km/h kèm nguồn) — hạ dưới vùng của kịch bản ACTIVE thì hạ vùng đó theo")
            .Produces<SpeedLimitSettingsDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        g.MapGet("/faults", (ISettingsService service, CancellationToken ct) => service.ListFaultsAsync(ct))
            .WithSummary("Danh mục sự cố cố định của Simulation Client (chỉ đọc)")
            .Produces<IReadOnlyList<FaultDefinitionDto>>();

        return api;
    }
}
