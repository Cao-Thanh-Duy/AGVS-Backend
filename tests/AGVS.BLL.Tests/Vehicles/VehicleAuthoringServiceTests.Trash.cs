using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Tests.Vehicles;

// Thùng rác xe / thiết bị tự thêm (Duy 17/12, contract.59): chỉ cái đang ngừng dùng mới xoá được, khôi phục thì vẫn ngừng dùng.
public partial class VehicleAuthoringServiceTests
{
    private async Task<Guid> Retired()
    {
        var (id, _, _, _) = await Published();
        await _catalog.SetVehicleStatusAsync(_manager.Id, id, new SetActiveStatusRequest(CatalogStatus.Retired));
        return id;
    }

    [Fact]
    public async Task Xoa_thiet_bi_ngung_dung_vao_thung_rac_roi_khoi_phuc_van_ngung_dung()
    {
        var id = await Retired();

        var trashed = await _catalog.TrashVehicleAsync(_manager.Id, id);
        Assert.NotNull(trashed.DeletedAt);
        Assert.DoesNotContain(await _catalog.ListVehiclesAsync(null), v => v.Id == id);
        Assert.Contains(await _catalog.ListVehiclesAsync(null, trash: true), v => v.Id == id);
        Assert.Empty(await _catalog.ListVehiclesAsync(null, includeDrafts: false, trash: true));
        Assert.Equal(ErrorCodes.NotFound, (await Fails(() => _catalog.GetVehicleAsync(id, includeDrafts: false))).Code);
        Assert.Empty(await _sut.ListForClientAsync());
        // dữ liệu giữ nguyên: bộ phận, hoạt động, model
        var detail = await _catalog.GetVehicleAsync(id);
        Assert.Equal(3, detail.Components.Count);
        Assert.NotNull(detail.CurrentModelId);
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.VehicleTrashed && a.TargetId == id.ToString());

        var restored = await _catalog.RestoreVehicleAsync(_manager.Id, id);
        Assert.Null(restored.DeletedAt);
        Assert.Equal(VehicleStatus.Retired, restored.Status);
        Assert.Contains(await _catalog.ListVehiclesAsync(null), v => v.Id == id && v.Status == VehicleStatus.Retired);
        Assert.Empty(await _catalog.ListVehiclesAsync(null, trash: true));
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.VehicleRestored && a.TargetId == id.ToString());

        // dùng lại sau khi khôi phục như bình thường
        await _catalog.SetVehicleStatusAsync(_manager.Id, id, new SetActiveStatusRequest(CatalogStatus.Active));
        Assert.Single(await _sut.ListForClientAsync());
    }

    [Fact]
    public async Task Chi_xoa_duoc_phuong_tien_tu_them_dang_ngung_dung()
    {
        var (active, _, _, _) = await Published();
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _catalog.TrashVehicleAsync(_manager.Id, active))).Code);

        var draft = await Draft("NHAP");
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _catalog.TrashVehicleAsync(_manager.Id, draft))).Code);

        var builtIn = _store.Vehicles.First(v => v.ModelSource == ModelSource.BuiltIn && !v.Category.IsDrivable());
        await _catalog.SetVehicleStatusAsync(_manager.Id, builtIn.Id, new SetActiveStatusRequest(CatalogStatus.Retired));
        var refused = await Fails(() => _catalog.TrashVehicleAsync(_manager.Id, builtIn.Id));
        Assert.Equal(ErrorCodes.InvalidState, refused.Code);
        Assert.Contains("không xoá được", refused.Message);

        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _catalog.RestoreVehicleAsync(_manager.Id, active))).Code);
    }

    [Fact]
    public async Task Xoa_vinh_vien_chi_tu_thung_rac_xoa_ca_du_lieu_va_file()
    {
        var id = await Retired();
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _sut.PurgeAsync(_manager.Id, id))).Code);
        await _catalog.TrashVehicleAsync(_manager.Id, id);
        var files = _storage.Files.Count;
        Assert.True(files > 0);

        await _sut.PurgeAsync(_manager.Id, id);

        Assert.DoesNotContain(_store.Vehicles, v => v.Id == id);
        Assert.DoesNotContain(_store.Components, c => c.VehicleId == id);
        Assert.True(_storage.Files.Count < files);
        Assert.Empty(await _catalog.ListVehiclesAsync(null, trash: true));
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.VehiclePurged && a.TargetId == id.ToString());
        Assert.Equal(ErrorCodes.NotFound, (await Fails(() => _sut.PurgeAsync(_manager.Id, id))).Code);
    }

    [Fact]
    public async Task Trong_thung_rac_thi_khong_dung_lai_khong_dua_vao_su_dung_khong_xoa_lan_hai()
    {
        var id = await Retired();
        await _catalog.TrashVehicleAsync(_manager.Id, id);

        var reuse = await Fails(() => _catalog.SetVehicleStatusAsync(_manager.Id, id, new SetActiveStatusRequest(CatalogStatus.Active)));
        Assert.Equal(ErrorCodes.InvalidState, reuse.Code);
        Assert.Contains("khôi phục trước", reuse.Message);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _sut.PublishAsync(_manager.Id, id))).Code);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _catalog.TrashVehicleAsync(_manager.Id, id))).Code);
        Assert.Empty(await _sut.ListForClientAsync());
    }
}
