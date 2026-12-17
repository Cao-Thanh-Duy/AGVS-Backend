using System.Text.Json;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Catalog.Validators;
using AGVS.BLL.Modules.Client;
using AGVS.BLL.Modules.Vehicles;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests.Vehicles;

// Thêm phương tiện mới bằng dữ liệu (hội đồng 12/12 điểm 2, contract.54).
public partial class VehicleAuthoringServiceTests
{
    private readonly InMemoryStore _store = new InMemoryStore().WithReferenceData();
    private readonly InMemoryModelStorage _storage = new();
    private readonly ContentChangeNotifier _changes = new(TimeProvider.System);
    private readonly VehicleAuthoringService _sut;
    private readonly CatalogService _catalog;
    private readonly User _manager = new() { Username = "manager", FullName = "Lê Văn Quản", Role = UserRole.TrainingManager, PasswordHash = "x" };
    private static readonly Guid CartType = ReferenceData.VehicleTypes.Single(t => t.Code == "CART").Id;

    public VehicleAuthoringServiceTests()
    {
        _store.Users.Add(_manager);
        _sut = VehicleAuthoringSut.Create(_store, _changes, _storage);
        _catalog = new CatalogService(_store, _store, _store, _store, _store, new AuditTrail(_store, TimeProvider.System),
            new UpdateVehicleRequestValidator(), new VehicleComponentInputValidator(), new UpdateScenarioRequestValidator(), TimeProvider.System, _changes);
    }

    private static async Task<AppException> Fails(Func<Task> act) => await Assert.ThrowsAsync<AppException>(act);

    private static JsonElement Json(string json) => JsonSerializer.Deserialize<JsonElement>(json);

    private Task<VehicleModelDto> Upload(Guid vehicleId, GlbBuilder glb) =>
        _sut.UploadModelAsync(_manager.Id, vehicleId, "mooc.glb", new MemoryStream(glb.Build()));

    private async Task<Guid> Draft(string code = "MOOC_HANG", bool withModel = true)
    {
        var id = await _sut.CreateAsync(_manager.Id, new CreateVehicleRequest(code, "Moóc hàng có mái che", CartType));
        if (withModel) await Upload(id, new GlbBuilder("Than", "Cua_L", "Tay_nam", "Banh").Clip("MoCua"));
        return id;
    }

    private async Task<VehicleComponentDto> Part(Guid vehicleId, string name, Guid? parent = null, params string[] nodes) =>
        await _catalog.CreateComponentAsync(_manager.Id, vehicleId,
            new VehicleComponentInput(null, name, "Bên trái", "EXTERIOR", "Che hàng", null, null, null, "", 1, parent, nodes));

    private static ComponentActionInput Open(params StepMotionInput[] motions) =>
        new("Mở cửa", "M-095", null, 1, [new ActionStepInput("Kéo cửa về sau", null, null, new CameraDto([3, 2, 1], [0, 1, 0]), null, null, motions)]);

    private static StepMotionInput Slide(string node = "Cua_L") => new("TRANSLATE", [node], Json("""{"axis":[0,0,-1],"toM":1}"""), 0, 1.5m);

    /// <summary>Phương tiện đang dùng: Cửa trái (con: Tay nắm), Bánh xe; cửa có hoạt động Mở cửa.</summary>
    private async Task<(Guid Vehicle, VehicleComponentDto Door, VehicleComponentDto Handle, ComponentActionDto Action)> Published()
    {
        var id = await Draft();
        var door = await Part(id, "Cửa trượt trái", null, "Cua_L");
        var handle = await Part(id, "Tay nắm", door.Id, "Tay_nam");
        await Part(id, "Bánh xe", null, "Banh");
        var action = await _sut.CreateActionAsync(_manager.Id, id, door.Id, Open(Slide()));
        await _sut.PublishAsync(_manager.Id, id);
        return (id, door, handle, action);
    }

    // ───────────────────────────── vị trí, chức năng để trống lúc soạn (contract.55)

    private Task<VehicleComponentDto> BarePart(Guid vehicleId, string name, string node) =>
        _catalog.CreateComponentAsync(_manager.Id, vehicleId, new VehicleComponentInput(null, name, "", "EXTERIOR", "", null, null, null, "", 1, null, [node]));

    [Fact]
    public async Task Ban_nhap_them_bo_phan_chi_can_ten_dua_vao_su_dung_thi_phai_du_chu()
    {
        var id = await Draft();
        var part = await BarePart(id, "Cửa trượt trái", "Cua_L");

        var issue = Assert.Single((await _sut.CheckAsync(id)).Issues);
        Assert.Equal($"components.{part.Id}", issue.Field);
        Assert.Equal("Cửa trượt trái: chưa có vị trí, chức năng", issue.Message);
        Assert.Equal(ErrorCodes.VehicleIncomplete, (await Fails(() => _sut.PublishAsync(_manager.Id, id))).Code);

        await _catalog.UpdateComponentAsync(_manager.Id, id, part.Id,
            new VehicleComponentInput(null, "Cửa trượt trái", "Hông trái", "EXTERIOR", "Che hàng", null, null, null, "", 1));
        Assert.True((await _sut.CheckAsync(id)).Ready);
    }

    [Fact]
    public async Task Dang_dung_thi_bo_phan_khong_duoc_thieu_vi_tri_chuc_nang()
    {
        var (id, door, _, _) = await Published();
        var add = await Fails(() => BarePart(id, "Thân", "Than"));
        Assert.Equal(ErrorCodes.ValidationFailed, add.Code);
        Assert.Equal(["location", "function"], add.Details!.Select(d => d.Field));
        var edit = await Fails(() => _catalog.UpdateComponentAsync(_manager.Id, id, door.Id,
            new VehicleComponentInput(null, "Cửa trượt trái", "Hông trái", "EXTERIOR", " ", null, null, null, "", 1)));
        Assert.Equal("function", Assert.Single(edit.Details!).Field);
    }

    // ───────────────────────────── vòng đời

    [Fact]
    public async Task Ban_nhap_khong_gui_cho_Unity_va_chi_nguoi_soan_thay()
    {
        var id = await Draft();
        await Part(id, "Cửa trượt trái", null, "Cua_L");

        Assert.Empty(await _sut.ListForClientAsync());
        Assert.DoesNotContain(await _catalog.ListVehiclesAsync(null, includeDrafts: false), v => v.Id == id);
        Assert.Contains(await _catalog.ListVehiclesAsync(null), v => v.Id == id && v.Status == VehicleStatus.Draft && !v.Drivable);
        Assert.Equal(ErrorCodes.NotFound, (await Fails(() => _catalog.GetVehicleAsync(id, includeDrafts: false))).Code);
        var model = Assert.Single(await _sut.ListModelsAsync(id));
        Assert.Null(await _sut.GetFileAsync(id, model.Id, thumbnail: false, canEdit: false));
        Assert.NotNull(await _sut.GetFileAsync(id, model.Id, thumbnail: false, canEdit: true));
    }

    [Fact]
    public async Task Dua_vao_su_dung_bao_du_phan_con_thieu()
    {
        var id = await Draft(withModel: false);
        Assert.Equal(["model", "components"], (await _sut.CheckAsync(id)).Issues.Select(i => i.Field));

        await Upload(id, new GlbBuilder("Than", "Cua_L"));
        var door = await Part(id, "Cửa trượt trái");
        var ex = await Fails(() => _sut.PublishAsync(_manager.Id, id));
        Assert.Equal((ErrorCodes.VehicleIncomplete, AppErrorKind.BusinessRule), (ex.Code, ex.Kind));
        Assert.Contains("chưa gán mảnh 3D", Assert.Single(ex.Details).Message);

        // Cha chỉ để gom nhóm không cần mảnh riêng khi con đã có
        await Part(id, "Tay nắm", door.Id, "Cua_L");
        await _sut.PublishAsync(_manager.Id, id);
        Assert.Equal(VehicleStatus.Active, (await _catalog.GetVehicleAsync(id)).Status);
    }

    [Fact]
    public async Task Dua_vao_su_dung_thi_bao_Unity_con_soan_nhap_thi_khong()
    {
        using var listener = _changes.Subscribe();
        var (id, _, _, _) = await Published();
        Assert.True(listener.Reader.TryRead(out _));
        var vehicle = Assert.Single(await _sut.ListForClientAsync());
        Assert.Equal((id, "Moóc hàng", VehicleGroup.Equipment), (vehicle.Id, vehicle.TypeName, vehicle.Group));
    }

    [Fact]
    public async Task Goi_cho_Unity_cha_truoc_con_tham_so_co_kieu()
    {
        var (_, door, handle, _) = await Published();
        var vehicle = Assert.Single(await _sut.ListForClientAsync());

        Assert.Equal([door.HighlightKey, handle.HighlightKey], vehicle.Components.SkipWhile(c => c.Name == "Bánh xe").Take(2).Select(c => c.Key));
        Assert.Equal(door.HighlightKey, vehicle.Components.Single(c => c.Name == "Tay nắm").ParentKey);
        var motion = Assert.Single(vehicle.Components.Single(c => c.Name == "Cửa trượt trái").Actions[0].Steps[0].Motions);
        Assert.Equal([0, 0, -1], motion.Params.Single(p => p.Key == "axis").Vector);
        Assert.Equal(1, motion.Params.Single(p => p.Key == "toM").Number);
        Assert.Equal("SMOOTH", motion.Params.Single(p => p.Key == "ease").Text); // giá trị mặc định được điền sẵn
        Assert.True(motion.Params.Single(p => p.Key == "arrow").Flag);
    }

    [Fact]
    public async Task Ngung_dung_cha_thi_con_cung_an()
    {
        var (id, door, _, _) = await Published();
        await _catalog.SetComponentStatusAsync(_manager.Id, id, door.Id, new SetActiveStatusRequest(CatalogStatus.Retired));
        Assert.Equal("Bánh xe", Assert.Single(Assert.Single(await _sut.ListForClientAsync()).Components).Name);
    }

    [Fact]
    public async Task Ngung_dung_va_dung_lai_khong_dinh_luat_con_it_nhat_mot_xe()
    {
        var (id, _, _, _) = await Published();
        await _catalog.SetVehicleStatusAsync(_manager.Id, id, new SetActiveStatusRequest(CatalogStatus.Retired));
        Assert.Empty(await _sut.ListForClientAsync());
        await _catalog.SetVehicleStatusAsync(_manager.Id, id, new SetActiveStatusRequest(CatalogStatus.Active));
        Assert.Single(await _sut.ListForClientAsync());

        var draft = await Draft("NHAP");
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _catalog.SetVehicleStatusAsync(_manager.Id, draft, new SetActiveStatusRequest(CatalogStatus.Active)))).Code);
    }

    [Fact]
    public async Task Chi_xoa_duoc_ban_nhap_xoa_thi_don_file()
    {
        var (id, _, _, _) = await Published();
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _sut.DeleteAsync(_manager.Id, id))).Code);
        var files = _storage.Files.Count;
        var draft = await Draft("NHAP");
        await _sut.DeleteAsync(_manager.Id, draft);
        Assert.Equal(files, _storage.Files.Count);
        Assert.DoesNotContain(_store.Vehicles, v => v.Id == draft);
    }

    [Fact]
    public async Task Ma_trung_va_loai_la_bi_tu_choi()
    {
        await Draft();
        Assert.Equal(ErrorCodes.Duplicate, (await Fails(() => _sut.CreateAsync(_manager.Id, new CreateVehicleRequest("mooc_hang", "Khác", CartType)))).Code);
        Assert.Equal(ErrorCodes.Duplicate, (await Fails(() => _sut.CreateAsync(_manager.Id, new CreateVehicleRequest("F16D", "Khác", CartType)))).Code);
        Assert.Equal("typeId", Assert.Single((await Fails(() => _sut.CreateAsync(_manager.Id, new CreateVehicleRequest("XE", "Khác", Guid.NewGuid())))).Details).Field);

        var type = await _sut.CreateTypeAsync(_manager.Id, new VehicleTypeInput("cart_gpu", "Moóc GPU", VehicleGroup.Equipment));
        Assert.Equal(("CART_GPU", 7), (type.Code, type.DisplayOrder));
        Assert.Equal(ErrorCodes.Duplicate, (await Fails(() => _sut.CreateTypeAsync(_manager.Id, new VehicleTypeInput("X1", "moóc gpu", VehicleGroup.Equipment)))).Code);
    }

    [Fact]
    public async Task Phuong_tien_co_san_khong_doi_model_khong_them_bo_phan_con()
    {
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => Upload(ReferenceData.F16dId, new GlbBuilder("A")))).Code);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => _sut.DeleteAsync(_manager.Id, ReferenceData.F16dId))).Code);
        Assert.Equal(ErrorCodes.InvalidState, (await Fails(() => Part(ReferenceData.F16dId, "Con", null, "A"))).Code);
        Assert.Equal("highlightKey", Assert.Single((await Fails(() => Part(ReferenceData.F16dId, "Thiếu khoá"))).Details).Field);
    }

    // ───────────────────────────── bộ phận

    [Fact]
    public async Task Manh_phai_co_trong_model_va_chi_thuoc_mot_bo_phan()
    {
        var id = await Draft();
        var door = await Part(id, "Cửa trượt trái", null, "Cua_L");
        Assert.StartsWith("part_", door.HighlightKey);
        Assert.Contains("không có mảnh", Assert.Single((await Fails(() => Part(id, "Lạ", null, "Cua_X"))).Details).Message);
        Assert.Contains("đã gán cho bộ phận Cửa trượt trái", Assert.Single((await Fails(() => Part(id, "Trùng", null, "Cua_L"))).Details).Message);

        // Sửa: đổi mảnh được, khoá giữ nguyên (Unity lưu tiến độ theo khoá)
        var edited = await _catalog.UpdateComponentAsync(_manager.Id, id, door.Id,
            new VehicleComponentInput("C1", "Cửa trái", "Trái", "EXTERIOR", "Che", null, null, null, "khoa_khac", 9, null, ["Cua_L", "Tay_nam"]));
        Assert.Equal((door.HighlightKey, "C1", 2), (edited.HighlightKey, edited.Code, edited.Nodes.Count));
    }

    [Fact]
    public async Task Cay_toi_da_3_cap_khong_vong_tron()
    {
        var id = await Draft();
        var a = await Part(id, "A");
        var b = await Part(id, "B", a.Id);
        var c = await Part(id, "C", b.Id);
        Assert.Contains("3 cấp", Assert.Single((await Fails(() => Part(id, "D", c.Id))).Details).Message);
        Assert.Contains("không thuộc", Assert.Single((await Fails(() => Part(id, "E", Guid.NewGuid()))).Details).Message);

        ComponentTreeRequest Tree(Guid? pa, Guid? pb, Guid? pc) => new([new(a.Id, pa, 1), new(b.Id, pb, 2), new(c.Id, pc, 3)]);
        var loop = await Fails(() => _sut.MoveComponentsAsync(_manager.Id, id, Tree(c.Id, a.Id, b.Id)));
        Assert.Contains("chính nó", loop.Details[0].Message);
        await _sut.MoveComponentsAsync(_manager.Id, id, Tree(null, null, a.Id));
        Assert.Equal(a.Id, (await _catalog.GetVehicleAsync(id)).Components.Single(x => x.Name == "C").ParentId);

        // Danh sách cũ (người khác vừa thêm bộ phận) không được ghi đè
        Assert.Equal(ErrorCodes.ConcurrentEdit, (await Fails(() => _sut.MoveComponentsAsync(_manager.Id, id, new([new(a.Id, null, 1)])))).Code);
        Assert.Equal(ErrorCodes.InUse, (await Fails(() => _catalog.DeleteComponentAsync(_manager.Id, id, a.Id))).Code);
    }

    [Fact]
    public async Task Dang_dung_thi_khong_sua_toi_muc_hoc_vien_khong_mo_duoc()
    {
        var (id, _, handle, _) = await Published();
        Assert.Equal(ErrorCodes.VehicleIncomplete, (await Fails(() => Part(id, "Chưa gán mảnh"))).Code);
        Assert.Equal(ErrorCodes.VehicleIncomplete, (await Fails(() => _catalog.UpdateComponentAsync(_manager.Id, id, handle.Id,
            new VehicleComponentInput(null, "Tay nắm", "Trái", "EXTERIOR", "Cầm", null, null, null, "", 1, null, [])))).Code);
    }

    // ───────────────────────────── hoạt động

    [Fact]
    public async Task Tham_so_kiem_theo_dinh_nghia_cua_kieu_chuyen_dong()
    {
        var id = await Draft();
        var door = await Part(id, "Cửa trượt trái", null, "Cua_L");
        async Task<string> Error(StepMotionInput m) => Assert.Single((await Fails(() => _sut.CreateActionAsync(_manager.Id, id, door.Id, Open(m)))).Details) is var d ? $"{d.Field}: {d.Message}" : "";

        Assert.StartsWith("steps[0].motions[0].params.toM: Nhập tới vị trí", await Error(new("TRANSLATE", ["Cua_L"], Json("""{"axis":[0,0,1]}"""), 0, 1)));
        Assert.Contains("từ -50 đến 50 m", await Error(new("TRANSLATE", ["Cua_L"], Json("""{"axis":[0,0,1],"toM":80}"""), 0, 1)));
        Assert.Contains("không được bằng 0", await Error(new("TRANSLATE", ["Cua_L"], Json("""{"axis":[0,0,0],"toM":1}"""), 0, 1)));
        Assert.Contains("không có tham số này", await Error(new("TRANSLATE", ["Cua_L"], Json("""{"axis":[0,0,1],"toM":1,"toMeter":2}"""), 0, 1)));
        Assert.Contains("không có mảnh", await Error(Slide("Cua_X")));
        Assert.Contains("ít nhất một mảnh", await Error(new("HIGHLIGHT", [], null, 0, 1)));
        Assert.Contains("chọn một giá trị", await Error(new("LIGHT", ["Than"], Json("""{"mode":"DISCO"}"""), 0, 1)));
        Assert.Contains("#RRGGBB", await Error(new("LIGHT", ["Than"], Json("""{"mode":"ON","color":"do"}"""), 0, 1)));
        Assert.Contains("không có animation", await Error(new("CLIP", null, Json("""{"clip":"DongCua"}"""), 0, 1)));
        Assert.Contains("Không có kiểu", await Error(new("BAY", ["Than"], null, 0, 1)));
    }

    [Fact]
    public async Task Animation_co_san_lay_thoi_luong_tu_file_theo_toc_do()
    {
        var id = await Draft();
        var door = await Part(id, "Cửa trượt trái", null, "Cua_L");
        var action = await _sut.CreateActionAsync(_manager.Id, id, door.Id, Open(new StepMotionInput("CLIP", null, Json("""{"clip":"MoCua","speed":2}"""), 0, 99)));
        Assert.Equal(1.25m, action.Steps[0].Motions[0].DurationSec);
    }

    [Fact]
    public async Task Sua_hoat_dong_thay_tron_cac_buoc_va_chan_sua_de()
    {
        var (id, _, _, action) = await Published();
        var edited = await _sut.UpdateActionAsync(_manager.Id, id, action.Id, Open(Slide(), new StepMotionInput("HIGHLIGHT", ["Tay_nam"], null, 0, 1)) with { RowVersion = action.RowVersion });
        Assert.Equal(2, Assert.Single(edited.Steps).Motions.Count);
        Assert.Equal(ErrorCodes.ConcurrentEdit, (await Fails(() => _sut.UpdateActionAsync(_manager.Id, id, action.Id, Open(Slide()) with { RowVersion = action.RowVersion }))).Code);
    }

    // ───────────────────────────── thay model

    [Fact]
    public async Task Thay_model_thieu_manh_dang_dung_thi_phai_gan_lai()
    {
        var (id, _, _, _) = await Published();
        var next = await Upload(id, new GlbBuilder("Than", "Door_L", "Tay_nam", "Banh").Clip("MoCua"));
        Assert.Equal((2, false), (next.Version, next.Current));
        var missing = Assert.Single(next.Missing);
        Assert.Equal("Cua_L", missing.Name);
        Assert.Equal(["Cửa trượt trái", "Cửa trượt trái › Mở cửa"], missing.UsedBy);
        Assert.Equal(1, Assert.Single(await _sut.ListForClientAsync()).Model.Version); // học viên vẫn dùng bản cũ

        Assert.Equal(ErrorCodes.VehicleIncomplete, (await Fails(() => _sut.ActivateModelAsync(_manager.Id, id, next.Id, new ActivateModelRequest()))).Code);
        Assert.Contains("Cửa trượt trái", (await Fails(() => _sut.ActivateModelAsync(_manager.Id, id, next.Id,
            new ActivateModelRequest([new(ReferenceKind.Node, "Cua_L", "Tay_nam")])))).Details[0].Message); // gán lại vào mảnh của bộ phận khác

        var active = await _sut.ActivateModelAsync(_manager.Id, id, next.Id, new ActivateModelRequest([new(ReferenceKind.Node, "Cua_L", "Door_L")]));
        Assert.True(active.Current);
        Assert.Empty(active.Missing);
        var vehicle = Assert.Single(await _sut.ListForClientAsync());
        var door = vehicle.Components.Single(c => c.Name == "Cửa trượt trái");
        Assert.Equal(2, vehicle.Model.Version);
        Assert.Equal(["Door_L"], door.Nodes);
        Assert.Equal(["Door_L"], door.Actions[0].Steps[0].Motions[0].Nodes);

        Assert.Equal(ErrorCodes.InUse, (await Fails(() => _sut.DeleteModelAsync(_manager.Id, id, next.Id))).Code);
    }

    [Fact]
    public async Task File_qua_lon_hoac_hong_khong_luu_gi()
    {
        var sut = VehicleAuthoringSut.Create(_store, null, _storage, new VehicleModelOptions { MaxUploadBytes = 100 });
        var id = await Draft(withModel: false);
        Assert.Contains("quá lớn", (await Fails(() => sut.UploadModelAsync(_manager.Id, id, "a.glb", new MemoryStream(new byte[101])))).Message);
        Assert.Equal("file", Assert.Single((await Fails(() => _sut.UploadModelAsync(_manager.Id, id, "a.glb", new MemoryStream(new byte[50])))).Details).Field);
        Assert.Empty(_storage.Files);
        Assert.Empty(_store.VehicleModels);
    }

    [Fact]
    public async Task Anh_dai_dien_chi_nhan_PNG_JPEG_nho()
    {
        var (id, _, _, _) = await Published();
        var model = Assert.Single(await _sut.ListModelsAsync(id));
        Assert.Equal(ErrorCodes.ValidationFailed, (await Fails(() => _sut.SetThumbnailAsync(_manager.Id, id, model.Id, new MemoryStream("<svg/>"u8.ToArray())))).Code);
        await _sut.SetThumbnailAsync(_manager.Id, id, model.Id, new MemoryStream(GlbBuilder.Png(512, 512)));
        Assert.Equal("image/png", (await _sut.GetFileAsync(id, model.Id, thumbnail: true, canEdit: false))!.ContentType);
        Assert.NotEqual("", Assert.Single(await _sut.ListForClientAsync()).Model.ThumbnailSha256);
        Assert.NotNull((await _catalog.GetVehicleAsync(id)).ThumbnailPath);
    }
}
