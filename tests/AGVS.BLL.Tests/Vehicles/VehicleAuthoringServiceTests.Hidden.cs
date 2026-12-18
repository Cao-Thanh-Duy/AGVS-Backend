using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Vehicles;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Tests.Vehicles;

// Bộ phận lấy từ model ẩn sẵn với học viên, bật bộ phận nào mới phải điền chữ (Duy 18/12, contract.61).
public partial class VehicleAuthoringServiceTests
{
    private VehicleComponent PartOf(Guid vehicleId, string code) => _store.Components.Single(c => c.VehicleId == vehicleId && c.Code == code);

    private static VehicleComponentInput Texts(VehicleComponent c, string location, string function) =>
        new(c.Code, c.Name, location, c.Zone, function, null, null, null, c.HighlightKey, c.DisplayOrder);

    [Fact]
    public async Task Lay_cau_truc_bo_phan_moi_an_san_chua_bat_cai_nao_thi_bao_thieu()
    {
        var id = await Mooc();

        await _sut.ExtractStructureAsync(_manager.Id, id);

        Assert.All(_store.Components.Where(c => c.VehicleId == id), c => Assert.Equal(CatalogStatus.Retired, c.Status));
        var check = await _sut.CheckAsync(id);
        // Chỉ thiếu "bật bộ phận", không đòi vị trí / chức năng của bộ phận đang ẩn
        Assert.Equal(["Chưa bật bộ phận nào cho học viên xem"], check.Issues.Select(i => i.Message));
    }

    [Fact]
    public async Task Bat_bo_phan_con_thi_bat_ca_cha_va_chi_bo_phan_dang_hien_moi_can_chu()
    {
        var id = await Mooc();
        await _sut.ExtractStructureAsync(_manager.Id, id);
        var door = PartOf(id, "cua_trai");

        await _catalog.SetComponentStatusAsync(_manager.Id, id, door.Id, new SetActiveStatusRequest(CatalogStatus.Active));

        Assert.Equal(CatalogStatus.Active, PartOf(id, "than").Status);
        Assert.Equal(CatalogStatus.Retired, PartOf(id, "banh_truoc").Status);
        var issues = (await _sut.CheckAsync(id)).Issues.Select(i => i.Message).ToList();
        Assert.Contains("Cửa trượt trái: chưa có vị trí, chức năng", issues);
        Assert.Contains("Thân moóc: chưa có vị trí, chức năng", issues);
        Assert.DoesNotContain(issues, m => m.StartsWith("Bánh trước"));

        foreach (var code in new[] { "than", "cua_trai" })
            await _catalog.UpdateComponentAsync(_manager.Id, id, PartOf(id, code).Id, Texts(PartOf(id, code), "Bên trái", "Che hàng"));
        Assert.True((await _sut.CheckAsync(id)).Ready);
    }

    [Fact]
    public async Task Xe_dang_dung_bo_phan_an_de_trong_chu_duoc_bat_len_thi_phai_du_chu()
    {
        var id = await Mooc();
        await _sut.ExtractStructureAsync(_manager.Id, id);
        var than = PartOf(id, "than");
        await _catalog.UpdateComponentAsync(_manager.Id, id, than.Id, Texts(than, "Cả moóc", "Chở hàng"));
        await _catalog.SetComponentStatusAsync(_manager.Id, id, than.Id, new SetActiveStatusRequest(CatalogStatus.Active));
        await _sut.PublishAsync(_manager.Id, id);
        var wheel = PartOf(id, "banh_truoc");

        // Đang ẩn: lưu chữ trống vẫn được dù xe đang dùng
        await _catalog.UpdateComponentAsync(_manager.Id, id, wheel.Id, Texts(wheel, "", ""));
        var error = await Fails(() => _catalog.SetComponentStatusAsync(_manager.Id, id, wheel.Id, new SetActiveStatusRequest(CatalogStatus.Active)));

        Assert.Equal(ErrorCodes.VehicleIncomplete, error.Code);
    }

    [Fact]
    public async Task Bo_phan_nhom_khong_co_manh_rieng_khong_can_vi_tri_chuc_nang()
    {
        var id = await Mooc();
        await _sut.ExtractStructureAsync(_manager.Id, id);
        // Thân moóc chỉ gom bộ phận con (như Bánh xe gồm 4 bánh — Hoàng 19/12): không có mảnh riêng
        PartOf(id, "than").Nodes = VehicleRules.WriteNodes([]);
        var door = PartOf(id, "cua_trai");
        await _catalog.SetComponentStatusAsync(_manager.Id, id, door.Id, new SetActiveStatusRequest(CatalogStatus.Active));

        var issues = (await _sut.CheckAsync(id)).Issues.Select(i => i.Message).ToList();
        Assert.DoesNotContain(issues, m => m.StartsWith("Thân moóc"));
        Assert.Contains("Cửa trượt trái: chưa có vị trí, chức năng", issues);

        await _catalog.UpdateComponentAsync(_manager.Id, id, door.Id, Texts(door, "Bên trái", "Che hàng"));
        Assert.True((await _sut.CheckAsync(id)).Ready);
    }
}
