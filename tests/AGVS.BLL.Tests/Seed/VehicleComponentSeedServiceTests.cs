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
        // Bản sao — seed ghi Specifications, không được sửa mảng static của ReferenceData
        _store.Vehicles.AddRange(ReferenceData.Vehicles.Select(v => new Vehicle
        {
            Id = v.Id,
            Code = v.Code,
            Name = v.Name,
            Category = v.Category,
            ModelAssetKey = v.ModelAssetKey,
        }));
    }

    private VehicleComponentSeedService Sut() => new(_store, _store, NullLogger<VehicleComponentSeedService>.Instance);

    private List<VehicleComponent> Of(Guid vehicleId) => [.. _store.Components.Where(c => c.VehicleId == vehicleId)];

    [Fact]
    public async Task Xe_va_thiet_bi_chua_co_bo_phan_thi_them_bo_phan_theo_danh_muc_Unity()
    {
        await Sut().SeedAsync();

        var f16d = Of(ReferenceData.F16dId);
        Assert.Equal(35, f16d.Count);
        Assert.Equal(35, Of(ReferenceData.F4dId).Count);
        Assert.Equal(12, Of(ReferenceData.TowbarAeroId).Count);
        Assert.Equal(12, Of(ReferenceData.TowbarHydroId).Count);
        Assert.Equal(12, Of(ReferenceData.DollyId).Count);
        // highlight key duy nhất trong một xe (ràng buộc unique của bảng)
        Assert.Equal(f16d.Count, f16d.Select(c => c.HighlightKey).Distinct().Count());
        Assert.DoesNotContain(_store.Components, c => c.Zone == "EXTERNAL_EQUIPMENT" || c.HighlightKey.Contains('/'));
        Assert.Contains(Of(ReferenceData.TowbarHydroId), c => c.HighlightKey == "chot_cat" && c.Zone == "EXTERIOR");
        Assert.Contains(Of(ReferenceData.F4dId), c => c.HighlightKey == "can_so" && c.Zone == "CABIN");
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

        Assert.Single(Of(ReferenceData.F16dId));
        Assert.Equal(35, Of(ReferenceData.F4dId).Count);
    }

    [Fact]
    public async Task CSDL_cu_co_can_keo_trong_F16D_thi_chuyen_sang_thiet_bi_giu_noi_dung_da_sua()
    {
        // CSDL trước BE-EQUIP: F16D có bộ phận của mình + 2 bộ phận cần kéo (towbar/…), một cái Training Manager đã sửa
        _store.Components.AddRange(
        [
            Part(ReferenceData.F16dId, "vo_lang", "EXTERIOR", 1),
            Part(ReferenceData.F16dId, "towbar/chot_cat", "EXTERNAL_EQUIPMENT", 37, "Chốt cắt — đã sửa trên Portal"),
            Part(ReferenceData.F16dId, "towbar/than_can", "EXTERNAL_EQUIPMENT", 36),
            Part(ReferenceData.F4dId, "dolly/khung", "EXTERNAL_EQUIPMENT", 36),
        ]);

        await Sut().SeedAsync();
        await Sut().SeedAsync();

        Assert.Equal("vo_lang", Assert.Single(Of(ReferenceData.F16dId)).HighlightKey);
        var hydro = Of(ReferenceData.TowbarHydroId).OrderBy(c => c.DisplayOrder).ToList();
        Assert.Equal(["than_can", "chot_cat"], hydro.Select(c => c.HighlightKey));
        Assert.Equal([1, 2], hydro.Select(c => (int)c.DisplayOrder));
        Assert.All(hydro, c => Assert.Equal("EXTERIOR", c.Zone));
        Assert.Equal("Chốt cắt — đã sửa trên Portal", hydro[1].Name);
        Assert.Equal("khung", Assert.Single(Of(ReferenceData.DollyId)).HighlightKey);
        // F4D chỉ còn bộ phận dolly đã chuyển đi → trống, nên seed thêm lại 35 bộ phận của chính F4D
        Assert.Equal(35, Of(ReferenceData.F4dId).Count);
        // AERO chưa có bộ phận nào nên được thêm đủ theo Unity
        Assert.Equal(12, Of(ReferenceData.TowbarAeroId).Count);
    }

    [Fact]
    public async Task Thong_so_chi_dien_vao_xe_con_trong()
    {
        var f16d = _store.Vehicles.Single(v => v.Id == ReferenceData.F16dId);
        f16d.Specifications = """[{"label":"Tự nhập","value":"1","manualSection":null}]""";

        await Sut().SeedAsync();

        Assert.Contains("Tự nhập", f16d.Specifications);
        foreach (var id in new[] { ReferenceData.F4dId, ReferenceData.TowbarAeroId, ReferenceData.TowbarHydroId, ReferenceData.DollyId })
        {
            var specs = _store.Vehicles.Single(v => v.Id == id).Specifications;
            Assert.Equal(ReferenceData.UnityVehicleSpecifications[id], specs);
            Assert.Contains("\"label\"", specs);
        }
    }

    private static VehicleComponent Part(Guid vehicleId, string key, string zone, short order, string? name = null) => new()
    {
        VehicleId = vehicleId,
        Name = name ?? key,
        Zone = zone,
        Location = "x",
        Function = "x",
        HighlightKey = key,
        DisplayOrder = order,
    };
}
