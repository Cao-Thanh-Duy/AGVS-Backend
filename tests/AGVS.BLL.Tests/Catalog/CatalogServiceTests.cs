using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Catalog.Validators;
using AGVS.BLL.Modules.Client;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests.Catalog;

// Test case Report 5: VS-01 … VS-08 (SRS 3.4.1 – 3.4.3), BR-09, BR-10, BR-14, BR-35.
public class CatalogServiceTests
{
    private readonly InMemoryStore _store = new();
    private readonly CatalogService _sut;
    private readonly ContentChangeNotifier _changes = new(TimeProvider.System);
    private readonly User _manager;
    private readonly Scenario _pushback;

    public CatalogServiceTests()
    {
        _manager = new User { Username = "manager", FullName = "Lê Văn Quản", Role = UserRole.TrainingManager, PasswordHash = "x" };
        _store.Users.Add(_manager);

        // Bản sao dữ liệu tham chiếu — không sửa mảng static của ReferenceData
        _store.Vehicles.AddRange(ReferenceData.Vehicles.Select(v => new Vehicle
        {
            Id = v.Id,
            Code = v.Code,
            Name = v.Name,
            Category = v.Category,
            Manufacturer = v.Manufacturer,
            ModelAssetKey = v.ModelAssetKey,
        }));
        _store.Syllabi.AddRange(ReferenceData.Syllabi.Select(s => new Syllabus
        {
            Id = s.Id,
            Code = s.Code,
            Title = s.Title,
            Issue = s.Issue,
            Revision = s.Revision,
            IssueDate = s.IssueDate,
        }));
        _store.Maps.AddRange(ReferenceData.Maps.Select(m => new ApronMap
        {
            Id = m.Id,
            Code = m.Code,
            Name = m.Name,
            Routes = m.Routes,
            Stands = m.Stands,
            StartPoints = m.StartPoints,
            SpeedZones = m.SpeedZones,
        }));
        _store.Scenarios.AddRange(ReferenceData.Scenarios.Select(s => new Scenario
        {
            Id = s.Id,
            Code = s.Code,
            Name = s.Name,
            VehicleId = s.VehicleId,
            MapId = s.MapId,
            SyllabusId = s.SyllabusId,
            ExerciseGroup = s.ExerciseGroup,
            Description = s.Description,
            ManualSection = s.ManualSection,
            FaultOptions = s.FaultOptions,
            UpdatedAt = s.UpdatedAt,
        }));

        _pushback = _store.Scenarios.Single(s => s.Code == "S07-F16D-PushbackA320");
        var objective = new ScenarioObjective { Id = Guid.CreateVersion7(), ScenarioId = _pushback.Id, ObjectiveOrder = 1, ObjectiveType = "PUSHBACK", Parameters = """{"routeCode":"PB-01"}""" };
        objective.Steps.Add(new ScenarioStep { Id = Guid.CreateVersion7(), StepOrder = 1, Instruction = "Bật đèn xoay", CheckKey = "BEACON_ON" });
        objective.Steps.Add(new ScenarioStep { Id = Guid.CreateVersion7(), StepOrder = 2, Instruction = "Chờ lệnh đẩy", CheckKey = "WAIT_CLEARANCE" });
        _pushback.Objectives.Add(objective);

        _sut = new CatalogService(_store, _store, _store, _store, _store, new AuditTrail(_store, TimeProvider.System),
            new UpdateVehicleRequestValidator(), new VehicleComponentInputValidator(), new UpdateScenarioRequestValidator(), TimeProvider.System, _changes);
    }

    private static async Task<AppException> Fails(Func<Task> act) => await Assert.ThrowsAsync<AppException>(act);

    private static VehicleComponentInput Component(string key = "Part_banh_xe") =>
        new("F16D-009", "Bánh xe & lốp", "Bốn góc xe", "EXTERIOR", "Đỡ xe, truyền lực kéo", null, "Kiểm tra áp suất", null, key, 9);

    private UpdateScenarioRequest Edit(
        IReadOnlyList<SpeedZoneDto>? zones = null, IReadOnlyList<ScenarioFaultOptionDto>? faults = null, string? rowVersion = null) =>
        new("Đẩy lùi A320 theo PB-01", [new ScenarioStepEdit(2, "Chờ \"brakes released, OK for pushback\"", "M-096 8.5")],
            zones ?? [new SpeedZoneDto("PUSHBACK", 4)], new CompletionTolerancesDto(0.5m, 10m),
            faults ?? [new ScenarioFaultOptionDto("SHEAR_PIN_SHEARED", new TriggerDto(TriggerKind.StepReached, StepOrder: 2), 5)],
            rowVersion ?? "0");

    private void ApprovedExerciseUses(Scenario scenario, string? faultCode = null, VersionStatus status = VersionStatus.Ready) =>
        _store.Stages.Add(new ExerciseStage
        {
            ScenarioId = scenario.Id,
            RouteCode = "PB-01",
            FaultCode = faultCode,
            Version = new ExerciseVersion { ExerciseId = Guid.CreateVersion7(), LearningObjective = "x", ReferenceProcedure = "x", Status = status },
        });

    // ───────────────────────────── xe (3.4.1)

    [Fact]
    public async Task VS01_Sua_thong_tin_xe_luu_thong_so_va_ghi_audit()
    {
        var detail = await _sut.UpdateVehicleAsync(_manager.Id, ReferenceData.F16dId, new UpdateVehicleRequest(
            " BLISS-FOX F16D (VJC) ", "BLISS-FOX", [new SpecificationItemDto("Áp suất lốp", "8,27 bar (120 psi)", "2.3.2.6")], "Chỉ dùng towbar", "0"));

        Assert.Equal("BLISS-FOX F16D (VJC)", detail.Name);
        Assert.Equal("F16D", detail.Code); // mã chỉ đọc
        Assert.Equal("VJC-VJAA-M-096", detail.SyllabusCode);
        var spec = Assert.Single(detail.Specifications);
        Assert.Equal("8,27 bar (120 psi)", spec.Value); // giữ nguyên như nhập (đơn vị là một phần giá trị)
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.VehicleSaved && a.TargetId == ReferenceData.F16dId.ToString());
        Assert.Equal(1, _store.SaveCount);
    }

    [Fact]
    public async Task Sua_xe_thieu_ten_400_va_rowVersion_cu_409()
    {
        var invalid = await Fails(() => _sut.UpdateVehicleAsync(_manager.Id, ReferenceData.F16dId, new UpdateVehicleRequest("", null, [], null, "0")));
        Assert.Equal(ErrorCodes.ValidationFailed, invalid.Code);
        Assert.Contains(invalid.Details, d => d.Field == "name");

        var stale = await Fails(() => _sut.UpdateVehicleAsync(_manager.Id, ReferenceData.F16dId, new UpdateVehicleRequest("F16D", null, [], null, "999")));
        Assert.Equal(ErrorCodes.ConcurrentEdit, stale.Code);
    }

    [Fact]
    public async Task VS02_Khong_ngung_dung_duoc_xe_dang_dung_cuoi_cung()
    {
        var first = await _sut.SetVehicleStatusAsync(_manager.Id, ReferenceData.F4dId, new SetActiveStatusRequest(CatalogStatus.Retired));
        Assert.Equal(VehicleStatus.Retired, first.Status);

        var ex = await Fails(() => _sut.SetVehicleStatusAsync(_manager.Id, ReferenceData.F16dId, new SetActiveStatusRequest(CatalogStatus.Retired)));
        Assert.Equal(ErrorCodes.LastActiveVehicle, ex.Code);
        Assert.Equal(AppErrorKind.BusinessRule, ex.Kind);
        Assert.Equal(VehicleStatus.Active, _store.Vehicles.Single(v => v.Id == ReferenceData.F16dId).Status);

        // Dùng lại F4D thì F16D ngừng dùng được
        await _sut.SetVehicleStatusAsync(_manager.Id, ReferenceData.F4dId, new SetActiveStatusRequest(CatalogStatus.Active));
        var retired = await _sut.SetVehicleStatusAsync(_manager.Id, ReferenceData.F16dId, new SetActiveStatusRequest(CatalogStatus.Retired));
        Assert.Equal(VehicleStatus.Retired, retired.Status);
    }

    [Fact]
    public async Task Loc_xe_theo_trang_thai()
    {
        await _sut.SetVehicleStatusAsync(_manager.Id, ReferenceData.F4dId, new SetActiveStatusRequest(CatalogStatus.Retired));
        var active = await _sut.ListVehiclesAsync(VehicleStatus.Active);
        Assert.Equal("F16D", Assert.Single(active, v => v.Category.IsDrivable()).Code);
        Assert.DoesNotContain(active, v => v.Code == "F4D");
        Assert.Equal(5, (await _sut.ListVehiclesAsync(null)).Count);
    }

    [Fact]
    public async Task Thiet_bi_keo_day_ngung_dung_duoc_va_khong_tinh_la_xe_dang_dung_cuoi()
    {
        // Ngừng dùng cả 3 thiết bị: không bị chặn dù chỉ còn 2 xe lái được
        foreach (var id in new[] { ReferenceData.TowbarAeroId, ReferenceData.TowbarHydroId, ReferenceData.DollyId })
            Assert.Equal(VehicleStatus.Retired, (await _sut.SetVehicleStatusAsync(_manager.Id, id, new SetActiveStatusRequest(CatalogStatus.Retired))).Status);

        // Thiết bị đang dùng không cứu xe lái được cuối cùng khỏi MSG-27
        await _sut.SetVehicleStatusAsync(_manager.Id, ReferenceData.DollyId, new SetActiveStatusRequest(CatalogStatus.Active));
        await _sut.SetVehicleStatusAsync(_manager.Id, ReferenceData.F4dId, new SetActiveStatusRequest(CatalogStatus.Retired));
        var ex = await Fails(() => _sut.SetVehicleStatusAsync(_manager.Id, ReferenceData.F16dId, new SetActiveStatusRequest(CatalogStatus.Retired)));
        Assert.Equal(ErrorCodes.LastActiveVehicle, ex.Code);
    }

    // ───────────────────────────── bộ phận (3.4.2)

    [Fact]
    public async Task VS03_Them_sua_xoa_bo_phan()
    {
        var created = await _sut.CreateComponentAsync(_manager.Id, ReferenceData.F16dId, Component());
        Assert.Equal("Part_banh_xe", created.HighlightKey);
        Assert.Single((await _sut.GetVehicleAsync(ReferenceData.F16dId)).Components);

        var updated = await _sut.UpdateComponentAsync(_manager.Id, ReferenceData.F16dId, created.Id,
            Component("Part_khac") with { Name = "Lốp xe", Code = "X-1", Zone = "CABIN", DisplayOrder = 99, SafetyNote = "Không đứng gần" });
        Assert.Equal("Lốp xe", updated.Name);
        Assert.Equal("Không đứng gần", updated.SafetyNote);
        // Duy 28/11: mã, khu vực, highlight key, thứ tự gắn với mô hình Unity — sửa bộ phận không đổi các trường này
        Assert.Equal(("Part_banh_xe", "F16D-009", "EXTERIOR", 9), (updated.HighlightKey, updated.Code, updated.Zone, updated.DisplayOrder));

        await _sut.DeleteComponentAsync(_manager.Id, ReferenceData.F16dId, created.Id);
        Assert.Empty(_store.Components);
        Assert.Equal(3, _store.Audit.Count(a => a.Action == AuditActions.VehicleSaved));
    }

    [Fact]
    public async Task Ngung_dung_va_dung_lai_bo_phan_ghi_audit()
    {
        var created = await _sut.CreateComponentAsync(_manager.Id, ReferenceData.F16dId, Component());

        var retired = await _sut.SetComponentStatusAsync(_manager.Id, ReferenceData.F16dId, created.Id, new SetActiveStatusRequest(CatalogStatus.Retired));
        Assert.Equal(CatalogStatus.Retired, retired.Status);
        Assert.Equal(CatalogStatus.Retired, Assert.Single((await _sut.GetVehicleAsync(ReferenceData.F16dId)).Components).Status);

        // đặt lại đúng trạng thái đang có thì không ghi audit thêm
        await _sut.SetComponentStatusAsync(_manager.Id, ReferenceData.F16dId, created.Id, new SetActiveStatusRequest(CatalogStatus.Retired));
        var active = await _sut.SetComponentStatusAsync(_manager.Id, ReferenceData.F16dId, created.Id, new SetActiveStatusRequest(CatalogStatus.Active));
        Assert.Equal(CatalogStatus.Active, active.Status);
        Assert.Equal(3, _store.Audit.Count(a => a.Action == AuditActions.VehicleSaved));

        var missing = await Fails(() => _sut.SetComponentStatusAsync(_manager.Id, ReferenceData.F4dId, created.Id, new SetActiveStatusRequest(CatalogStatus.Retired)));
        Assert.Equal(ErrorCodes.NotFound, missing.Code);
    }

    [Fact]
    public async Task VS04_Highlight_key_trung_trong_xe_409_khac_xe_thi_duoc()
    {
        var first = await _sut.CreateComponentAsync(_manager.Id, ReferenceData.F16dId, Component());

        var ex = await Fails(() => _sut.CreateComponentAsync(_manager.Id, ReferenceData.F16dId, Component()));
        Assert.Equal(ErrorCodes.Duplicate, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "highlightKey");

        // Sửa chính nó giữ key cũ không bị coi là trùng
        await _sut.UpdateComponentAsync(_manager.Id, ReferenceData.F16dId, first.Id, Component());
        // Xe khác dùng cùng key được
        await _sut.CreateComponentAsync(_manager.Id, ReferenceData.F4dId, Component());
        Assert.Equal(2, _store.Components.Count);
    }

    [Fact]
    public async Task Bo_phan_sai_khu_vuc_400_va_khong_thuoc_xe_404()
    {
        var invalid = await Fails(() => _sut.CreateComponentAsync(_manager.Id, ReferenceData.F16dId, Component() with { Zone = "ROOF" }));
        Assert.Equal(ErrorCodes.ValidationFailed, invalid.Code);

        var created = await _sut.CreateComponentAsync(_manager.Id, ReferenceData.F16dId, Component());
        var missing = await Fails(() => _sut.DeleteComponentAsync(_manager.Id, ReferenceData.F4dId, created.Id));
        Assert.Equal(ErrorCodes.NotFound, missing.Code);
    }

    // ───────────────────────────── kịch bản (3.4.3)

    [Fact]
    public async Task Danh_sach_kich_ban_loc_theo_xe_va_nhom()
    {
        Assert.Equal(31, (await _sut.ListScenariosAsync(new ListScenariosRequest())).Count);
        var f16dPushback = await _sut.ListScenariosAsync(new ListScenariosRequest(ReferenceData.F16dId, ExerciseGroup.Pushback));
        Assert.All(f16dPushback, s => Assert.Equal("F16D", s.VehicleCode));
        Assert.Contains(f16dPushback, s => s.Code == "S07-F16D-PushbackA320");
    }

    [Fact]
    public async Task Chi_tiet_kich_ban_tra_buoc_vung_toc_do_su_co_theo_hop_dong()
    {
        var s = await _sut.GetScenarioAsync(_pushback.Id);

        Assert.Equal("VJC-VJAA-M-096", s.SyllabusCode);
        Assert.Equal(["PB-01"], s.RouteCodes);
        Assert.Equal([1, 2], s.Steps.Select(x => x.Order));
        // Giới hạn mặc định của F16D theo BR-14
        Assert.Equal(5, s.SpeedZones.Single(z => z.ZoneCode == "PUSHBACK").LimitKmh);
        Assert.Equal(25, s.SpeedZones.Single(z => z.ZoneCode == "UNLADEN").LimitKmh);
        var shear = s.FaultOptions.Single(f => f.FaultCode == "SHEAR_PIN_SHEARED");
        Assert.Equal(TriggerKind.StepReached, shear.DefaultTrigger.Kind);
        Assert.Equal(2, shear.DefaultTrigger.StepOrder);
        Assert.Null(s.ApronTraffic); // chưa seed thực thể tham gia
    }

    [Fact]
    public async Task VS05_Sua_kich_ban_luu_buoc_vung_toc_do_dung_sai_su_co()
    {
        var s = await _sut.UpdateScenarioAsync(_manager.Id, _pushback.Id, Edit());

        Assert.Equal("Đẩy lùi A320 theo PB-01", s.Description);
        var step2 = s.Steps.Single(x => x.Order == 2);
        Assert.Equal("Chờ \"brakes released, OK for pushback\"", step2.Instruction);
        Assert.Equal("WAIT_CLEARANCE", step2.CheckKey); // checkKey chỉ đọc
        Assert.Equal("Bật đèn xoay", s.Steps.Single(x => x.Order == 1).Instruction); // bước không gửi giữ nguyên
        Assert.Equal(4, s.SpeedZones.Single(z => z.ZoneCode == "PUSHBACK").LimitKmh);
        Assert.Equal(0.5m, s.CompletionTolerances.PositionM);
        Assert.Equal("SHEAR_PIN_SHEARED", Assert.Single(s.FaultOptions).FaultCode);
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.ScenarioSaved);
        // fault_options lưu dạng seed/Unity
        Assert.Contains("\"code\":\"SHEAR_PIN_SHEARED\"", _pushback.FaultOptions);
        Assert.Contains("\"type\":\"STEP\"", _pushback.FaultOptions);
    }

    [Fact]
    public async Task VS06_Vung_toc_do_vuot_gioi_han_he_thong_400()
    {
        var ex = await Fails(() => _sut.UpdateScenarioAsync(_manager.Id, _pushback.Id, Edit([new SpeedZoneDto("PUSHBACK", 6)])));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "speedZones[0].limitKmh");

        // Vùng của xe khác (F4D) không dùng được cho kịch bản F16D
        var wrongZone = await Fails(() => _sut.UpdateScenarioAsync(_manager.Id, _pushback.Id, Edit([new SpeedZoneDto("SERVICE_ROAD", 10)])));
        Assert.Contains(wrongZone.Details, d => d.Field == "speedZones[0].zoneCode");
        Assert.Equal(0, _store.SaveCount);
    }

    [Fact]
    public async Task Su_co_ngoai_danh_muc_400_trung_409_dang_dung_khong_bo_duoc_422()
    {
        var unknown = await Fails(() => _sut.UpdateScenarioAsync(_manager.Id, _pushback.Id,
            Edit(faults: [new ScenarioFaultOptionDto("METEOR", new TriggerDto(TriggerKind.TimeSinceStageStart, 30))])));
        Assert.Equal(ErrorCodes.ValidationFailed, unknown.Code);

        var twice = new ScenarioFaultOptionDto("OBSTACLE", new TriggerDto(TriggerKind.TimeSinceStageStart, 30));
        var duplicate = await Fails(() => _sut.UpdateScenarioAsync(_manager.Id, _pushback.Id, Edit(faults: [twice, twice])));
        Assert.Equal(ErrorCodes.Duplicate, duplicate.Code);

        ApprovedExerciseUses(_pushback, "HEADSET_LOST", VersionStatus.Published);
        var inUse = await Fails(() => _sut.UpdateScenarioAsync(_manager.Id, _pushback.Id, Edit()));
        Assert.Equal(ErrorCodes.InUse, inUse.Code);
        Assert.Contains(inUse.Details, d => d.Message == "HEADSET_LOST");
    }

    [Fact]
    public async Task Sua_kich_ban_buoc_khong_ton_tai_400_rowVersion_cu_409()
    {
        var badStep = Edit() with { Steps = [new ScenarioStepEdit(9, "x", null)] };
        var ex = await Fails(() => _sut.UpdateScenarioAsync(_manager.Id, _pushback.Id, badStep));
        Assert.Contains(ex.Details, d => d.Field == "steps[0].order");

        var stale = await Fails(() => _sut.UpdateScenarioAsync(_manager.Id, _pushback.Id, Edit(rowVersion: "7")));
        Assert.Equal(ErrorCodes.ConcurrentEdit, stale.Code);
    }

    [Fact]
    public async Task VS07_Kich_ban_dung_trong_bai_da_duyet_khong_ngung_dung_duoc()
    {
        ApprovedExerciseUses(_pushback);

        var ex = await Fails(() => _sut.SetScenarioStatusAsync(_manager.Id, _pushback.Id, new SetActiveStatusRequest(CatalogStatus.Retired)));
        Assert.Equal(ErrorCodes.InUse, ex.Code);
        Assert.Equal(AppErrorKind.BusinessRule, ex.Kind);
        Assert.Equal(CatalogStatus.Active, _pushback.Status);
    }

    [Fact]
    public async Task Kich_ban_chi_dung_trong_ban_nhap_thi_ngung_dung_va_dung_lai_duoc()
    {
        ApprovedExerciseUses(_pushback, status: VersionStatus.Draft);

        var retired = await _sut.SetScenarioStatusAsync(_manager.Id, _pushback.Id, new SetActiveStatusRequest(CatalogStatus.Retired));
        Assert.Equal(CatalogStatus.Retired, retired.Status);
        var active = await _sut.SetScenarioStatusAsync(_manager.Id, _pushback.Id, new SetActiveStatusRequest(CatalogStatus.Active));
        Assert.Equal(CatalogStatus.Active, active.Status);
        Assert.Equal(2, _store.Audit.Count(a => a.Action == AuditActions.ScenarioSaved));
    }

    [Fact]
    public void VS08_Khong_co_thao_tac_them_kich_ban_hay_sua_thuc_the_tham_gia()
    {
        // BR-09, BR-35: service không có Create kịch bản; request sửa không có field apronTraffic
        Assert.DoesNotContain(typeof(ICatalogService).GetMethods(), m => m.Name.StartsWith("CreateScenario", StringComparison.Ordinal));
        Assert.DoesNotContain(typeof(UpdateScenarioRequest).GetProperties(), p => p.Name == "ApronTraffic");
        Assert.DoesNotContain(typeof(UpdateVehicleRequest).GetProperties(), p => p.Name is "Code" or "Category" or "ModelAssetKey");
    }

    [Fact]
    public async Task Ban_do_tra_vung_toc_do_kem_xe()
    {
        var map = Assert.Single(await _sut.ListMapsAsync());
        Assert.Contains(map.SpeedZones, z => z.VehicleCode == "F4D" && z.ZoneCode == "SERVICE_ROAD" && z.LimitKmh == 20);
        Assert.Contains(map.Routes, r => r.Code == "PB-01");
        Assert.Contains("STAND-20", map.Stands);
        Assert.Equal(2, (await _sut.ListSyllabiAsync()).Count);
    }

    // BE-PENALTY: điểm trừ riêng theo kịch bản
    private void WithRuleOptions()
    {
        _pushback.RuleOptions = ReferenceData.Scenarios.Single(s => s.Code == _pushback.Code).RuleOptions;
        _store.ScoreRules.AddRange(ReferenceData.ScoreRules.Select(r => new ScoreRule
        {
            Id = r.Id,
            RuleKey = r.RuleKey,
            DefaultValue = r.DefaultValue,
            MinValue = r.MinValue,
            MaxValue = r.MaxValue,
            Critical = r.Critical,
        }));
    }

    [Fact]
    public async Task Duy_1012_Quy_tac_bai_dinh_san_co_muc_do_nhu_luc_luu_nen_seed_khong_len_phien_ban_moi_moi_lan_khoi_dong()
    {
        // trước: mẫu chỉ coi COLLISION_CRITICAL là Nguy hiểm, ExerciseService lưu theo cờ critical của score_rules → mỗi lần khởi động
        // seed thấy lệch mức độ (vd. UNSAFE_OPERATION Serious ≠ Critical) và tạo phiên bản mới cho bài định sẵn
        WithRuleOptions();
        var sc = await _sut.GetScenarioAsync(_pushback.Id);
        var critical = ReferenceData.ScoreRules.ToDictionary(r => r.RuleKey, r => r.Critical);

        var rules = AGVS.BLL.Modules.Seed.ContentSeedService.Rules(sc, 5, true, true);

        Assert.Contains(rules, r => r.MistakeType != "COLLISION_CRITICAL" && critical[r.MistakeType!]);
        Assert.All(rules, r => Assert.Equal(AGVS.BLL.Modules.Exercises.SeverityScale.Of(r.Penalty, critical[r.MistakeType!]), r.Severity));
    }

    [Fact]
    public async Task Diem_tru_rieng_cua_kich_ban_luu_duoc_va_bai_dinh_san_dung_diem_do_BE_PENALTY()
    {
        WithRuleOptions();
        var saved = await _sut.UpdateRulePenaltiesAsync(_manager.Id, _pushback.Id, new UpdateRulePenaltiesRequest(
            [new("OVERSPEED", 20), new("TOW_ANGLE", 10), new("OFF_ROUTE", null)], "0"));

        Assert.Equal(20, saved.RuleOptions.Single(o => o.RuleKey == "OVERSPEED").Penalty);
        // bằng mặc định hệ thống (TOW_ANGLE 10) thì không lưu riêng
        Assert.Null(saved.RuleOptions.Single(o => o.RuleKey == "TOW_ANGLE").Penalty);
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.ScenarioSaved && a.Detail!.Contains("OVERSPEED"));

        var rules = AGVS.BLL.Modules.Seed.ContentSeedService.Rules(saved, 5, false, false);
        Assert.Equal(20, rules.Single(r => r.MistakeType == "OVERSPEED").Penalty);
        Assert.Equal(10, rules.Single(r => r.MistakeType == "STOP_POSITION").Penalty);

        // danh sách rỗng: mọi loại lỗi về mặc định
        var reset = await _sut.UpdateRulePenaltiesAsync(_manager.Id, _pushback.Id, new UpdateRulePenaltiesRequest([], "0"));
        Assert.All(reset.RuleOptions, o => Assert.Null(o.Penalty));
    }

    [Fact]
    public async Task Diem_tru_ngoai_khoang_hoac_loai_loi_ngoai_kich_ban_400_rowVersion_cu_409()
    {
        WithRuleOptions();
        var e = await Fails(() => _sut.UpdateRulePenaltiesAsync(_manager.Id, _pushback.Id, new UpdateRulePenaltiesRequest(
            [new("OVERSPEED", 31), new("DEFECT_NOT_REPORTED", 20), new("COLLISION_CRITICAL", 50)], "0")));
        Assert.Equal(ErrorCodes.ValidationFailed, e.Code);
        Assert.Contains(e.Details, d => d.Field == "penalties[0].penalty");
        Assert.Contains(e.Details, d => d.Field == "penalties[1].ruleKey");
        Assert.Contains(e.Details, d => d.Field == "penalties[2].penalty");
        Assert.DoesNotContain("penalty", _pushback.RuleOptions);

        var stale = await Fails(() => _sut.UpdateRulePenaltiesAsync(_manager.Id, _pushback.Id, new UpdateRulePenaltiesRequest([], "99")));
        Assert.Equal(ErrorCodes.ConcurrentEdit, stale.Code);
    }

    // Duy 09/12 (contract.46): chữ bảng Tổng quan sửa trên Portal, Unity hiện theo
    [Fact]
    public async Task Sua_chu_Tong_quan_luu_va_tra_ve_null_thi_giu_nguyen()
    {
        var overview = new VehicleOverviewDto(" Xe kéo đẩy tàu bay. ", "Đỗ ở bãi GSE-1.", "", null, "Không đứng trước xe.");
        var saved = await _sut.UpdateVehicleAsync(_manager.Id, ReferenceData.F16dId,
            new UpdateVehicleRequest("F16D", null, [], null, "0", overview));
        Assert.Equal(new VehicleOverviewDto("Xe kéo đẩy tàu bay.", "Đỗ ở bãi GSE-1.", null, null, "Không đứng trước xe."), saved.Overview);

        // client cũ không gửi overview: giữ nguyên chữ đã lưu
        var kept = await _sut.UpdateVehicleAsync(_manager.Id, ReferenceData.F16dId, new UpdateVehicleRequest("F16D", null, [], null, saved.RowVersion));
        Assert.Equal(saved.Overview, kept.Overview);

        var tooLong = await Fails(() => _sut.UpdateVehicleAsync(_manager.Id, ReferenceData.F16dId,
            new UpdateVehicleRequest("F16D", null, [], null, kept.RowVersion, overview with { Summary = new string('x', 1001) })));
        Assert.Contains(tooLong.Details, d => d.Field == "overview.summary");
    }

    // Duy 09/12: lưu xong mới báo Unity đang mở (SSE); lưu lỗi thì không báo
    [Fact]
    public async Task Luu_xe_thanh_cong_moi_bao_Unity_tai_lai()
    {
        using var listener = _changes.Subscribe();
        await Fails(() => _sut.UpdateVehicleAsync(_manager.Id, ReferenceData.F16dId, new UpdateVehicleRequest("F16D", null, [], null, "999")));
        Assert.False(listener.Reader.TryRead(out _));

        await _sut.UpdateVehicleAsync(_manager.Id, ReferenceData.F16dId, new UpdateVehicleRequest("F16D đổi tên", null, [], null, "0"));
        Assert.True(listener.Reader.TryRead(out var change));
        Assert.Equal("catalog", change!.Scope);
    }
}
