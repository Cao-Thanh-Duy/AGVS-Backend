using AGVS.DAL.Entities;

namespace AGVS.DAL.Postgres;

/// <summary>
/// Dữ liệu tham chiếu đi kèm migration (HasData) — Id cố định để migration không đổi mỗi lần build.
/// Kịch bản hiện là MẪU (4 cái) để Web/Launcher/Unity có dữ liệu thật; thay bằng 12 kịch bản + 2 bài thử thách
/// chính thức khi SRS chốt (sửa ở đây + tạo migration mới).
/// </summary>
public static class ReferenceData
{
    public static readonly Guid F16dId = Guid.Parse("0199e5a0-0000-7000-8000-000000000016");
    public static readonly Guid F4dId = Guid.Parse("0199e5a0-0000-7000-8000-000000000004");

    private static readonly DateTimeOffset Seeded = new(2026, 10, 15, 0, 0, 0, TimeSpan.Zero);

    public static readonly Vehicle[] Vehicles =
    [
        new()
        {
            Id = F16dId,
            Code = "F16D",
            Name = "BLISS-FOX F16D",
            Kind = VehicleKind.TowbarTug,
            Description = "Xe kéo đẩy tàu bay dùng towbar (A320, A321).",
            CreatedAt = Seeded,
        },
        new()
        {
            Id = F4dId,
            Code = "F4D",
            Name = "BLISS-FOX F4D",
            Kind = VehicleKind.BaggageTractor,
            Description = "Xe đầu kéo dolly hành lý, hàng hoá.",
            CreatedAt = Seeded,
        },
    ];

    public static readonly Scenario[] Scenarios =
    [
        new()
        {
            Id = Guid.Parse("0199e5a0-0000-7000-8000-000000000101"),
            Code = "F16D-PUSHBACK-A320-STAND12",
            Name = "Đẩy lùi A320 khỏi vị trí 12",
            VehicleId = F16dId,
            Description = "Nối towbar, xác nhận với tổ lái, đẩy lùi ra đường lăn A, tháo towbar.",
            CreatedAt = Seeded,
        },
        new()
        {
            Id = Guid.Parse("0199e5a0-0000-7000-8000-000000000102"),
            Code = "F16D-TOWBAR-CONNECT",
            Name = "Nối và tháo towbar",
            VehicleId = F16dId,
            Description = "Tiếp cận càng mũi, nối towbar đúng vị trí, kiểm tra chốt, tháo theo thứ tự.",
            CreatedAt = Seeded,
        },
        new()
        {
            Id = Guid.Parse("0199e5a0-0000-7000-8000-000000000201"),
            Code = "F4D-DOLLY-TRAIN-T1",
            Name = "Kéo đoàn dolly ra nhà ga T1",
            VehicleId = F4dId,
            Description = "Kéo 3 dolly hành lý, giữ tốc độ theo khu vực, dừng đúng vị trí.",
            CreatedAt = Seeded,
        },
        new()
        {
            Id = Guid.Parse("0199e5a0-0000-7000-8000-000000000901"),
            Code = "F16D-CHALLENGE-NIGHT-RAIN",
            Name = "Thử thách: đẩy lùi đêm mưa",
            VehicleId = F16dId,
            IsChallenge = true,
            Description = "Không có gợi ý trên màn hình, mặt đường trơn.",
            CreatedAt = Seeded,
        },
    ];
}
