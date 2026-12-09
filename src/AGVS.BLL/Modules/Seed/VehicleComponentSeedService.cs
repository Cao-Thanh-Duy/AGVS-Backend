using AGVS.DAL.Postgres;
using AGVS.DAL.Repositories;

using Microsoft.Extensions.Logging;

namespace AGVS.BLL.Modules.Seed;

/// <summary>
/// Bộ phận + thông số xe / thiết bị lấy từ danh mục "Tìm hiểu xe" của Unity (<see cref="ReferenceData.UnityVehicleComponents"/>,
/// <see cref="ReferenceData.UnityVehicleSpecifications"/>). Chạy ở mọi môi trường lúc khởi tạo CSDL, theo 3 bước:
/// <list type="number">
/// <item>CSDL tạo trước BE-EQUIP có cần kéo HYDRO / dolly nằm trong bộ phận F16D / F4D (highlight_key <c>towbar/…</c>, <c>dolly/…</c>):
/// chuyển nguyên các dòng đó sang thiết bị riêng (giữ nội dung Training Manager đã sửa, bỏ tiền tố, khu vực thành EXTERIOR).</item>
/// <item>Thêm bộ phận vào xe / thiết bị <b>chưa có bộ phận nào</b>: bộ phận đã thêm / sửa / xoá ở W-04 giữ nguyên, khởi động lại
/// không ghi đè và không thêm lại bộ phận đã xoá.</item>
/// <item>Điền thông số kỹ thuật cho xe / thiết bị còn trống thông số.</item>
/// </list>
/// </summary>
public sealed class VehicleComponentSeedService(
    ICatalogRepository catalog,
    IUnitOfWork uow,
    ILogger<VehicleComponentSeedService> logger)
{
    /// <summary>(xe kéo, tiền tố highlight_key cũ, thiết bị nhận bộ phận).</summary>
    private static readonly (Guid From, string Prefix, Guid To)[] LegacyEquipment =
    [
        (ReferenceData.F16dId, "towbar/", ReferenceData.TowbarHydroId),
        (ReferenceData.F4dId, "dolly/", ReferenceData.DollyId),
    ];

    public async Task SeedAsync(CancellationToken ct = default)
    {
        var moved = await MoveLegacyEquipmentAsync(ct);
        if (moved > 0)
        {
            await uow.SaveChangesAsync(ct);
            logger.LogInformation("Đã chuyển {Count} bộ phận cần kéo / dolly sang thiết bị kéo đẩy riêng", moved);
        }

        var added = 0;
        foreach (var group in ReferenceData.UnityVehicleComponents().GroupBy(c => c.VehicleId))
        {
            var vehicle = await catalog.GetVehicleAsync(group.Key, withComponents: true, ct);
            if (vehicle is null || vehicle.Components.Count > 0) continue;
            foreach (var component in group)
            {
                catalog.Add(component);
                added++;
            }
        }

        var specified = 0;
        foreach (var (vehicleId, json) in ReferenceData.UnityVehicleSpecifications)
        {
            var vehicle = await catalog.GetVehicleAsync(vehicleId, withComponents: false, ct);
            if (vehicle is null || !IsEmptyList(vehicle.Specifications)) continue;
            vehicle.Specifications = json;
            specified++;
        }

        // Duy 09/12: chữ bảng Tổng quan theo Unity, chỉ điền vào xe còn trống (Training Manager sửa trên Portal thì giữ)
        var overviewed = 0;
        foreach (var (vehicleId, json) in ReferenceData.UnityVehicleOverviews)
        {
            var vehicle = await catalog.GetVehicleAsync(vehicleId, withComponents: false, ct);
            if (vehicle is null || !string.IsNullOrWhiteSpace(vehicle.Overview)) continue;
            vehicle.Overview = json;
            overviewed++;
        }

        if (added == 0 && specified == 0 && overviewed == 0) return;
        await uow.SaveChangesAsync(ct);
        logger.LogInformation("Đã thêm {Count} bộ phận, thông số cho {Vehicles} và chữ Tổng quan cho {Overviews} xe / thiết bị theo danh mục Unity",
            added, specified, overviewed);
    }

    private async Task<int> MoveLegacyEquipmentAsync(CancellationToken ct)
    {
        var moved = 0;
        foreach (var (fromId, prefix, toId) in LegacyEquipment)
        {
            var to = await catalog.GetVehicleAsync(toId, withComponents: true, ct);
            if (to is null || to.Components.Count > 0) continue;
            var from = await catalog.GetVehicleAsync(fromId, withComponents: true, ct);
            if (from is null) continue;
            short order = 1;
            foreach (var c in from.Components.Where(c => c.HighlightKey.StartsWith(prefix, StringComparison.Ordinal))
                         .OrderBy(c => c.DisplayOrder).ToList())
            {
                c.Vehicle = to;
                c.VehicleId = toId;
                c.HighlightKey = c.HighlightKey[prefix.Length..];
                if (c.Zone == "EXTERNAL_EQUIPMENT") c.Zone = "EXTERIOR";
                c.DisplayOrder = order++;
                moved++;
            }
        }
        return moved;
    }

    private static bool IsEmptyList(string? json) =>
        string.IsNullOrWhiteSpace(json) || json.Replace(" ", "", StringComparison.Ordinal) == "[]";
}
