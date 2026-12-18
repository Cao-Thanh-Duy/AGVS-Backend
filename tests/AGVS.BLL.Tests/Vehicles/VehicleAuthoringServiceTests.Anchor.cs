using AGVS.BLL.Common;
using AGVS.BLL.Modules.Vehicles;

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
}
