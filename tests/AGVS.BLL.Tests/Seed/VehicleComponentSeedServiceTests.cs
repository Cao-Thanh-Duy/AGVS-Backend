using AGVS.BLL.Modules.Seed;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

using Microsoft.Extensions.Logging.Abstractions;

namespace AGVS.BLL.Tests.Seed;

public class VehicleComponentSeedServiceTests
{
    private readonly InMemoryStore _store = new();

    public VehicleComponentSeedServiceTests()
    {
        _store.Vehicles.AddRange(ReferenceData.Vehicles);
    }

    private VehicleComponentSeedService Sut() => new(_store, _store, NullLogger<VehicleComponentSeedService>.Instance);

    [Fact]
    public async Task Xe_chua_co_bo_phan_thi_them_bo_phan_theo_danh_muc_Unity()
    {
        await Sut().SeedAsync();

        var f16d = _store.Components.Where(c => c.VehicleId == ReferenceData.F16dId).ToList();
        var f4d = _store.Components.Where(c => c.VehicleId == ReferenceData.F4dId).ToList();
        Assert.Equal(47, f16d.Count);
        Assert.Equal(47, f4d.Count);
        // highlight key duy nhất trong một xe (ràng buộc unique của bảng)
        Assert.Equal(f16d.Count, f16d.Select(c => c.HighlightKey).Distinct().Count());
        Assert.Contains(f16d, c => c.HighlightKey == "towbar/chot_cat" && c.Zone == "EXTERNAL_EQUIPMENT");
        Assert.Contains(f4d, c => c.HighlightKey == "can_so" && c.Zone == "CABIN");
        Assert.All(_store.Components, c => Assert.False(string.IsNullOrWhiteSpace(c.Function)));
    }

    [Fact]
    public async Task Xe_da_co_bo_phan_thi_giu_nguyen_khong_them()
    {
        _store.Components.Add(new VehicleComponent
        {
            VehicleId = ReferenceData.F16dId,
            Name = "Bộ phận Training Manager tự thêm",
            Zone = "EXTERIOR",
            Location = "Đầu xe",
            Function = "Thử",
            HighlightKey = "tu_them",
        });

        await Sut().SeedAsync();
        await Sut().SeedAsync();

        Assert.Single(_store.Components, c => c.VehicleId == ReferenceData.F16dId);
        Assert.Equal(47, _store.Components.Count(c => c.VehicleId == ReferenceData.F4dId));
    }
}
