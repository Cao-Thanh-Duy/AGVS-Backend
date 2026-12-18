using System.Text.Json;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Vehicles;

namespace AGVS.BLL.Tests.Vehicles;

// "Lấy cấu trúc từ model" và hoạt động STATE (quy ước clip trạng thái, Duy 16/12).
public partial class VehicleAuthoringServiceTests
{
    private async Task<Guid> Mooc()
    {
        var id = await Draft(withModel: false);
        await Upload(id, GlbPartsTests.Mooc());
        return id;
    }

    [Fact]
    public async Task Lay_cau_truc_tao_bo_phan_cay_hoat_dong_nhap_lay_lan_hai_khong_nhan_doi()
    {
        var id = await Mooc();

        var first = await _sut.ExtractStructureAsync(_manager.Id, id);

        Assert.Equal(new ExtractStructureResult(4, 0, 3, []), first with { MissingParts = [] });
        Assert.Empty(first.MissingParts);
        var parts = _store.Components.Where(c => c.VehicleId == id).ToDictionary(c => c.Code!);
        Assert.Equal(parts["than"].Id, parts["cua_trai"].ParentId);
        Assert.Equal("cua_trai", parts["cua_trai"].HighlightKey);
        var actions = await _sut.ListActionsAsync(id);
        Assert.Equal(["Mở và đóng cửa trượt trái", "Quay bánh trước", "Bật đèn hậu"], actions.Select(a => a.Title));
        // Một clip một hoạt động: mở hết rồi đóng lại
        Assert.Equal(["Mở cửa trượt trái", "Đóng cửa trượt trái"], actions[0].Steps.Select(s => s.Caption));
        Assert.Equal(100, actions[0].Steps[0].Motions.Single().Params.GetProperty("target").GetDouble());
        var close = Assert.Single(actions[0].Steps[1].Motions);
        Assert.Equal(("STATE", 1.2m), (close.TypeCode, close.DurationSec));
        Assert.Equal("cua_trai", close.Params.GetProperty("clip").GetString());
        Assert.Equal(0, close.Params.GetProperty("target").GetDouble());

        parts["cua_trai"].Location = "Bên trái thân moóc";
        var second = await _sut.ExtractStructureAsync(_manager.Id, id);

        Assert.Equal((0, 4, 0), (second.Created, second.Updated, second.ActionsCreated));
        Assert.Equal(4, _store.Components.Count(c => c.VehicleId == id));
        Assert.Equal(3, (await _sut.ListActionsAsync(id)).Count);
        Assert.Equal("Bên trái thân moóc", parts["cua_trai"].Location);
    }

    [Fact]
    public async Task Lay_lai_cau_truc_thay_cap_mo_dong_nhap_cu_bang_mot_hoat_dong()
    {
        var id = await Mooc();
        await _sut.ExtractStructureAsync(_manager.Id, id);
        var door = _store.Components.Single(c => c.VehicleId == id && c.Code == "cua_trai");
        // Dữ liệu bản trước: hai hoạt động một bước "Mở …" / "Đóng …"
        foreach (var a in door.Actions.ToList()) await _sut.DeleteActionAsync(_manager.Id, id, a.Id);
        door.Actions.Clear();
        foreach (var (title, target) in new[] { ("Mở cửa trượt trái", 100), ("Đóng cửa trượt trái", 0) })
            await _sut.CreateActionAsync(_manager.Id, id, door.Id, new ComponentActionInput(title, null, "Hoạt động nháp lấy từ model, xem lại trước khi đưa vào sử dụng", 1,
                [new ActionStepInput(title, null, null, null, null, null, [new StepMotionInput("STATE", null, Json($$"""{"component":"cua_trai","target":{{target}}}"""), 0, 0)])]));

        var again = await _sut.ExtractStructureAsync(_manager.Id, id);

        Assert.Equal(1, again.ActionsCreated);
        var doorActions = (await _sut.ListActionsAsync(id)).Where(a => a.ComponentId == door.Id).ToList();
        Assert.Equal("Mở và đóng cửa trượt trái", Assert.Single(doorActions).Title);
    }

    [Fact]
    public async Task Doi_model_bao_bo_phan_khong_con_trong_model()
    {
        var id = await Mooc();
        await _sut.ExtractStructureAsync(_manager.Id, id);

        var next = await Upload(id, GlbPartsTests.Mooc(withDoor: false));

        Assert.Equal(["cua_trai"], next.MissingParts);
        Assert.Equal(["than", "banh_truoc", "den_hau"], next.Parts.Select(p => p.Code));
        Assert.Empty((await _sut.ListModelsAsync(id)).Single(m => m.Version == 1).MissingParts);
    }

    [Fact]
    public async Task Model_khong_co_bo_phan_P_thi_khong_lay_duoc_cau_truc()
    {
        var id = await Draft();

        var error = await Fails(() => _sut.ExtractStructureAsync(_manager.Id, id));

        Assert.Equal(ErrorCodes.InvalidState, error.Code);
    }

    [Fact]
    public async Task File_sai_quy_uoc_bo_phan_khong_tai_len_duoc()
    {
        var id = await Draft(withModel: false);
        var bad = new GlbBuilder();
        bad.Part("cua", "door");

        var error = await Fails(() => Upload(id, bad));

        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        Assert.Contains(error.Details!, d => d.Message.Contains("cần clip"));
    }

    [Fact]
    public async Task STATE_chi_nhan_bo_phan_co_clip_to_sang_nhan_chu_khong_con_chon_duoc()
    {
        var id = await Mooc();
        await _sut.ExtractStructureAsync(_manager.Id, id);
        var wheel = _store.Components.Single(c => c.VehicleId == id && c.Code == "banh_truoc");
        var input = new ComponentActionInput("Thử", null, null, 9,
            [new ActionStepInput("Thử", null, null, null, null, null, [new StepMotionInput("STATE", null, Json("""{"component":"banh_truoc","target":50}"""), 0, 1)])]);

        var error = await Fails(() => _sut.CreateActionAsync(_manager.Id, id, wheel.Id, input));

        Assert.Equal("steps[0].motions[0].params.component", error.Details!.Single().Field);
        var types = await _sut.ListActionTypesAsync();
        Assert.True(types.Single(t => t.Code == "STATE").Selectable);
        Assert.False(types.Single(t => t.Code == "HIGHLIGHT").Selectable);
        Assert.False(types.Single(t => t.Code == "LABEL").Selectable);
    }

    [Fact]
    public async Task STATE_luu_lai_nguyen_ban_doc_ve_co_clip_khong_bi_bao_loi()
    {
        var id = await Mooc();
        await _sut.ExtractStructureAsync(_manager.Id, id);
        var open = (await _sut.ListActionsAsync(id))[0];
        var motion = open.Steps[0].Motions.Single();
        var input = new ComponentActionInput(open.Title, null, null, open.DisplayOrder,
            [new ActionStepInput("Mở", null, null, null, null, null, [new StepMotionInput("STATE", null, motion.Params, 0, 1)])], open.RowVersion);

        var saved = await _sut.UpdateActionAsync(_manager.Id, id, open.Id, input);

        Assert.Equal("cua_trai", saved.Steps.Single().Motions.Single().Params.GetProperty("clip").GetString());
    }
}
