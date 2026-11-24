using AGVS.DAL.Postgres;
using AGVS.DAL.Repositories;

using Microsoft.Extensions.Logging;

namespace AGVS.BLL.Modules.Seed;

/// <summary>
/// Bộ phận xe lấy từ danh mục "Tìm hiểu xe" của Unity (<see cref="ReferenceData.UnityVehicleComponents"/>). Chạy ở mọi môi trường lúc
/// khởi tạo CSDL, nhưng chỉ thêm vào xe <b>chưa có bộ phận nào</b>: Training Manager đã thêm / sửa / xoá bộ phận ở W-04 thì giữ
/// nguyên, khởi động lại không ghi đè và không thêm lại bộ phận đã xoá.
/// </summary>
public sealed class VehicleComponentSeedService(
    ICatalogRepository catalog,
    IUnitOfWork uow,
    ILogger<VehicleComponentSeedService> logger)
{
    public async Task SeedAsync(CancellationToken ct = default)
    {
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
        if (added == 0) return;
        await uow.SaveChangesAsync(ct);
        logger.LogInformation("Đã thêm {Count} bộ phận xe theo danh mục Unity", added);
    }
}
