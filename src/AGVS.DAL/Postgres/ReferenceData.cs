using AGVS.DAL.Entities;

namespace AGVS.DAL.Postgres;

/// <summary>
/// Dữ liệu tham chiếu đi kèm migration (HasData) — Id cố định để migration không đổi mỗi lần build.
/// Hai xe ở đây; giáo trình, bản đồ, 19 kịch bản, thời tiết, quy tắc chấm và 29 bài LEARN/PRACTICE seed ở task BE-02.
/// </summary>
public static class ReferenceData
{
    public static readonly Guid F16dId = Guid.Parse("0199e5a0-0000-7000-8000-000000000016");
    public static readonly Guid F4dId = Guid.Parse("0199e5a0-0000-7000-8000-000000000004");

    public static readonly Vehicle[] Vehicles =
    [
        new()
        {
            Id = F16dId,
            Code = "F16D",
            Name = "BLISS-FOX F16D",
            Category = VehicleKind.TowbarTug,
            Manufacturer = "BLISS-FOX",
            Guidelines = "Xe kéo đẩy tàu bay dùng towbar (A320, A321). Giáo trình M-096.",
            ModelAssetKey = "F16D",
        },
        new()
        {
            Id = F4dId,
            Code = "F4D",
            Name = "BLISS-FOX F4D",
            Category = VehicleKind.BaggageTractor,
            Manufacturer = "BLISS-FOX",
            Guidelines = "Xe đầu kéo dolly hành lý, hàng hoá, rơ-moóc GPU. Giáo trình M-095.",
            ModelAssetKey = "F4D",
        },
    ];
}
