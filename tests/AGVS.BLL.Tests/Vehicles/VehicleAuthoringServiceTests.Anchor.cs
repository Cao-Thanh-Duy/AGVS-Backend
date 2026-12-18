using AGVS.BLL.Common;
using AGVS.BLL.Modules.Vehicles;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Tests.Vehicles;

// Chấm của bộ phận ở màn Tìm hiểu đặt tay trên Web (Duy 18/12, contract.63).
public partial class VehicleAuthoringServiceTests
{
    [Fact]
    public async Task Dat_cham_bo_phan_gui_cho_Unity_xoa_thi_ve_tu_tinh()
    {
        var (id, door, _, _) = await Published();

        await _sut.SetAnchorAsync(_manager.Id, id, door.Id, new ComponentAnchorRequest([0.1, 0.2, -0.3]));

        Assert.Equal([0.1, 0.2, -0.3], (await _catalog.GetVehicleAsync(id)).Components.Single(c => c.Id == door.Id).Anchor);
        var sent = (await _sut.ListForClientAsync()).Single().Components.Single(c => c.Name == door.Name);
        Assert.True(sent.HasAnchor);
        Assert.Equal([0.1, 0.2, -0.3], sent.Anchor);

        await _sut.SetAnchorAsync(_manager.Id, id, door.Id, new ComponentAnchorRequest(null));

        Assert.Null((await _catalog.GetVehicleAsync(id)).Components.Single(c => c.Id == door.Id).Anchor);
        Assert.False((await _sut.ListForClientAsync()).Single().Components.Single(c => c.Name == door.Name).HasAnchor);
    }

    [Fact]
    public async Task Cham_ngoai_model_hoac_thieu_toa_do_bi_tu_choi()
    {
        var (id, door, _, _) = await Published();

        var outside = await Fails(() => _sut.SetAnchorAsync(_manager.Id, id, door.Id, new ComponentAnchorRequest([50, 0, 0])));
        var shortList = await Fails(() => _sut.SetAnchorAsync(_manager.Id, id, door.Id, new ComponentAnchorRequest([0, 0])));
        var missing = await Fails(() => _sut.SetAnchorAsync(_manager.Id, id, Guid.NewGuid(), new ComponentAnchorRequest(null)));

        Assert.Equal(("anchor", "anchor"), (outside.Details![0].Field, shortList.Details![0].Field));
        Assert.Equal(ErrorCodes.NotFound, missing.Code);
    }

    [Fact]
    public async Task Xe_co_san_dat_cham_theo_hop_bao_model_Unity_va_gui_kem_bo_phan()
    {
        var f16d = _store.Vehicles.Single(v => v.Code == "F16D");
        var wheel = new VehicleComponent
        {
            VehicleId = f16d.Id,
            Code = "BANH_XE",
            Name = "Bánh xe",
            Zone = "EXTERIOR",
            Location = "Hai bên",
            Function = "Chịu tải",
            HighlightKey = "banh_xe",
        };
        _store.Components.Add(wheel);

        await _sut.SetAnchorAsync(_manager.Id, f16d.Id, wheel.Id, new ComponentAnchorRequest([1.16, 0.48, 0.54]));

        Assert.Equal([1.16, 0.48, 0.54], (await _catalog.GetVehicleAsync(f16d.Id)).Components.Single(c => c.Id == wheel.Id).Anchor);
        // F16D dài ~6 m: điểm cách đầu xe 10 m nằm ngoài hộp bao model
        var outside = await Fails(() => _sut.SetAnchorAsync(_manager.Id, f16d.Id, wheel.Id, new ComponentAnchorRequest([0, 1, 10])));
        Assert.Equal("anchor", outside.Details![0].Field);

        await _sut.SetAnchorAsync(_manager.Id, f16d.Id, wheel.Id, new ComponentAnchorRequest(null));
        Assert.Null((await _catalog.GetVehicleAsync(f16d.Id)).Components.Single(c => c.Id == wheel.Id).Anchor);
    }
}
