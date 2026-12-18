namespace AGVS.BLL.Modules.Vehicles;

/// <summary>
/// Hộp bao model của 5 xe / thiết bị có sẵn trong bản mô phỏng (hệ GLB, mét), theo mã xe. Lấy từ <c>explore-parts.json</c> do Unity xuất
/// (AGVS ▸ Portal ▸ Xuất model 5 xe có sẵn cho Web, Duy 18/12, contract.64): máy chủ không có file model của các xe này nên dùng hộp này
/// để kiểm chấm Portal đặt. Unity đổi cảnh Tìm hiểu thì xuất lại và chép số vào đây.
/// </summary>
public static class BuiltInModels
{
    private static readonly Dictionary<string, GlbBounds> Bounds = new(StringComparer.OrdinalIgnoreCase)
    {
        ["F16D"] = new([-1.3277, -0.0095, -3.0088], [1.5338, 2.1952, 2.9359]),
        ["F4D"] = new([-1.0383, -0.0001, -1.4099], [1.0333, 2.0801, 1.4312]),
        ["TOWBAR_HYDRO"] = new([-0.452, -0.55, -5.1571], [0.4605, 0.322, 0.1035]),
        ["TOWBAR_AERO"] = new([-0.385, -0.55, -4.228], [0.385, 0.383, 0.076]),
        ["DOLLY_5FT"] = new([-0.887, -0.29, -3.085], [0.887, 0.35, 0.068]),
    };

    public static GlbBounds? BoundsOf(string vehicleCode) => Bounds.GetValueOrDefault(vehicleCode);
}
