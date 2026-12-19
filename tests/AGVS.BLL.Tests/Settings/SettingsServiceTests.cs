using AGVS.BLL.Common;
using AGVS.BLL.Modules.Settings;
using AGVS.BLL.Modules.Settings.Dtos;
using AGVS.BLL.Modules.Settings.Validators;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests.Settings;

// Test case Report 5: RS-05 … RS-10 (SRS 3.5.2 – 3.5.4), BR-14, BR-16, BR-33.
public class SettingsServiceTests
{
    private readonly InMemoryStore _store = new InMemoryStore().WithReferenceData();
    private readonly SettingsService _sut;
    private readonly User _manager = new() { Username = "manager", FullName = "Lê Văn Quản", Role = UserRole.TrainingManager, PasswordHash = "x" };

    public SettingsServiceTests()
    {
        _store.Users.Add(_manager);
        _sut = new SettingsService(_store, _store, _store, _store, new AuditTrail(_store, TimeProvider.System),
            new WeatherPresetInputValidator(), new ScoringSettingsValidator(), new SpeedLimitSettingsValidator(), TimeProvider.System);
    }

    private static async Task<AppException> Fails(Func<Task> act) => await Assert.ThrowsAsync<AppException>(act);

    private static WeatherPresetInput Drizzle(string name = "Mưa phùn", int visibility = 1500, decimal friction = 0.85m) =>
        new(name, Weather.Rain, WeatherIntensity.Light, visibility, friction, CatalogStatus.Active);

    // ───────────────────────────── preset thời tiết (3.5.2)

    [Fact]
    public async Task RS05_Them_preset_va_ghi_audit()
    {
        var created = await _sut.CreatePresetAsync(_manager.Id, Drizzle());

        Assert.Equal(WeatherIntensity.Light, created.Intensity);
        Assert.Equal(6, (await _sut.ListPresetsAsync(CatalogStatus.Active)).Count);
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.PresetSaved);
    }

    [Theory]
    [InlineData(49, 0.85, "visibilityM")]
    [InlineData(10001, 0.85, "visibilityM")]
    [InlineData(1500, 0.29, "surfaceFriction")]
    [InlineData(1500, 1.01, "surfaceFriction")]
    public async Task RS06_Gia_tri_thoi_tiet_ngoai_khoang_400(int visibility, double friction, string field)
    {
        var ex = await Fails(() => _sut.CreatePresetAsync(_manager.Id, Drizzle(visibility: visibility, friction: (decimal)friction)));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == field);
    }

    [Fact]
    public async Task Preset_trung_ten_409_troi_quang_khong_co_cuong_do()
    {
        var duplicate = await Fails(() => _sut.CreatePresetAsync(_manager.Id, Drizzle("mưa TO")));
        Assert.Equal(ErrorCodes.Duplicate, duplicate.Code);

        var clear = await Fails(() => _sut.CreatePresetAsync(_manager.Id, new WeatherPresetInput("Nắng", Weather.Clear, WeatherIntensity.Heavy, 10000, 1m, CatalogStatus.Active)));
        Assert.Contains(clear.Details, d => d.Field == "intensity");
        var fog = await Fails(() => _sut.CreatePresetAsync(_manager.Id, new WeatherPresetInput("Sương", Weather.Fog, null, 500, 0.9m, CatalogStatus.Active)));
        Assert.Contains(fog.Details, d => d.Field == "intensity");
    }

    [Fact]
    public async Task Preset_dung_trong_bai_da_duyet_khong_ngung_dung_duoc_ban_nhap_thi_duoc()
    {
        var heavyRain = _store.Presets.Single(p => p.Name == "Mưa to");
        var retire = Drizzle(heavyRain.Name, 400, 0.55m) with { Weather = Weather.Rain, Intensity = WeatherIntensity.Heavy, Status = CatalogStatus.Retired };

        _store.Stages.Add(ReferenceSeed.Stage(ReferenceData.Scenarios[0].Id, VersionStatus.Published, heavyRain.Id));
        var ex = await Fails(() => _sut.UpdatePresetAsync(_manager.Id, heavyRain.Id, retire));
        Assert.Equal(ErrorCodes.InUse, ex.Code);
        Assert.Equal(AppErrorKind.BusinessRule, ex.Kind);
        Assert.Equal(CatalogStatus.Active, heavyRain.Status);

        _store.Stages.Clear();
        _store.Stages.Add(ReferenceSeed.Stage(ReferenceData.Scenarios[0].Id, VersionStatus.Draft, heavyRain.Id));
        Assert.Equal(CatalogStatus.Retired, (await _sut.UpdatePresetAsync(_manager.Id, heavyRain.Id, retire)).Status);
    }

    // ───────────────────────────── quy tắc chấm (3.5.3)

    [Fact]
    public async Task Doc_quy_tac_cham_tach_nguong_dat_va_thoi_gian()
    {
        var s = await _sut.GetScoringAsync();
        Assert.Equal(24, s.Rules.Count); // 15 loại lỗi + STAGE_OVERTIME (Duy 07/12) + OUT_OF_BOUNDS (Thái An 08/12) + 7 loại Nguy hiểm riêng (Duy 09/12)
        Assert.DoesNotContain(s.Rules, r => r.MistakeType is "PASS_THRESHOLD" or "TIME_LIMIT_MIN" or "OVERSPEED_TOLERANCE_SEC");
        Assert.Equal(new RangeDto(80, 50, 100), s.PassThreshold);
        Assert.Equal(new RangeDto(15, 1, 120), s.TimeLimitMin);
    }

    // Hoàng 19/12 (contract.66): mốc điểm từng bài, điểm TB tổng kết, thời gian xếp riêng
    [Fact]
    public async Task Moc_xep_loai_tong_ket_va_thoi_gian_luu_duoc_sai_thu_tu_bi_tu_choi()
    {
        var s = await _sut.GetScoringAsync();
        Assert.Equal(new LevelSettingsDto(90, 80, 80, 65, 50, 80, 100), s.Levels);
        Assert.DoesNotContain(s.Rules, r => r.MistakeType!.StartsWith("LEVEL_", StringComparison.Ordinal));

        var saved = await _sut.UpdateScoringAsync(_manager.Id, s with { Levels = new LevelSettingsDto(90, 80, 85, 70, 55, 75, 110) });
        Assert.Equal(new LevelSettingsDto(90, 80, 85, 70, 55, 75, 110), saved.Levels);

        var summary = await Fails(() => _sut.UpdateScoringAsync(_manager.Id, s with { Levels = new LevelSettingsDto(90, 80, 60, 70, 50, 80, 100) }));
        Assert.Contains(summary.Details, d => d.Field == "levels.summaryExcellentScore");
        var time = await Fails(() => _sut.UpdateScoringAsync(_manager.Id, s with { Levels = new LevelSettingsDto(90, 80, 80, 65, 50, 120, 100) }));
        Assert.Contains(time.Details, d => d.Field == "levels.fastTimePct");
    }

    [Fact]
    public async Task RS07_Toi_thieu_lon_hon_toi_da_400()
    {
        var s = await _sut.GetScoringAsync();
        var bad = s with { Rules = [new ScoreRuleDto("OVERSPEED", 25, 30, 20, false)] };
        var ex = await Fails(() => _sut.UpdateScoringAsync(_manager.Id, bad));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field.StartsWith("rules[0]", StringComparison.Ordinal));

        var badRange = s with { PassThreshold = new RangeDto(80, 90, 70) };
        Assert.Equal(ErrorCodes.ValidationFailed, (await Fails(() => _sut.UpdateScoringAsync(_manager.Id, badRange))).Code);
        Assert.Equal(0, _store.SaveCount);
    }

    [Fact]
    public async Task Trong_so_nhom_loi_va_giai_doan_luu_duoc_ngoai_khoang_bi_tu_choi_hoi_dong_1212()
    {
        var s = await _sut.GetScoringAsync();
        Assert.Equal(4, s.Groups!.Count);
        Assert.All(s.Groups, g => Assert.Equal(1m, g.Weight));
        Assert.Equal(new RangeDto(1, 1, 5), s.StageWeight);
        Assert.Equal(MistakeGroups.Safety, s.Rules.Single(r => r.MistakeType == "OVERSPEED").Group);
        Assert.Equal(MistakeGroups.Procedure, s.Rules.Single(r => r.MistakeType == "STEP_MISSING").Group);

        var bad = s with { Groups = [s.Groups[0] with { Weight = 2.5m }, s.Groups[1] with { Weight = 1.25m }], StageWeight = new RangeDto(6, 1, 5) };
        var ex = await Fails(() => _sut.UpdateScoringAsync(_manager.Id, bad));
        Assert.Contains(ex.Details, d => d.Field == "groups[0].weight");
        Assert.Contains(ex.Details, d => d.Field == "groups[1].weight");
        Assert.Contains(ex.Details, d => d.Field == "stageWeight");

        var saved = await _sut.UpdateScoringAsync(_manager.Id, s with
        {
            Groups = [.. s.Groups.Select(g => g.Group == MistakeGroups.Safety ? g with { Weight = 1.5m } : g)],
            StageWeight = new RangeDto(2, 1, 3),
        });
        Assert.Equal(1.5m, saved.Groups!.Single(g => g.Group == MistakeGroups.Safety).Weight);
        Assert.Equal(new RangeDto(2, 1, 3), saved.StageWeight);
        Assert.Contains("SAFETY", Assert.Single(_store.Audit, a => a.Action == AuditActions.ScoringRuleChanged).Detail);
    }

    [Fact]
    public async Task RS08_Doi_quy_tac_cham_luu_va_ghi_audit()
    {
        var s = await _sut.GetScoringAsync();
        var saved = await _sut.UpdateScoringAsync(_manager.Id, s with
        {
            Rules = [new ScoreRuleDto("OVERSPEED", 15, 5, 30, false)],
            PassThreshold = new RangeDto(85, 60, 100),
        });

        Assert.Equal(15, saved.Rules.Single(r => r.MistakeType == "OVERSPEED").DefaultPenalty);
        Assert.Equal(85, saved.PassThreshold.Default);
        var audit = Assert.Single(_store.Audit, a => a.Action == AuditActions.ScoringRuleChanged);
        Assert.Contains("OVERSPEED", audit.Detail);
        Assert.Contains("PASS_THRESHOLD", audit.Detail);
    }

    [Fact]
    public async Task RS09_Va_cham_tau_bay_luon_critical_va_loai_loi_la_bi_tu_choi()
    {
        var s = await _sut.GetScoringAsync();
        var notCritical = await Fails(() => _sut.UpdateScoringAsync(_manager.Id, s with { Rules = [new ScoreRuleDto("COLLISION_CRITICAL", 100, 100, 100, false)] }));
        Assert.Contains(notCritical.Details, d => d.Field == "rules[0].critical");

        var unknown = await Fails(() => _sut.UpdateScoringAsync(_manager.Id, s with { Rules = [new ScoreRuleDto("PASS_THRESHOLD", 80, 50, 100, false)] }));
        Assert.Contains(unknown.Details, d => d.Field == "rules[0].mistakeType");
    }

    [Fact]
    public async Task Tich_loi_nguy_hiem_thi_diem_tru_luon_100()
    {
        var s = await _sut.GetScoringAsync();
        var saved = await _sut.UpdateScoringAsync(_manager.Id, s with { Rules = [new ScoreRuleDto("OVERSPEED", 15, 5, 30, true)] });

        var rule = saved.Rules.Single(r => r.MistakeType == "OVERSPEED");
        Assert.True(rule.Critical);
        Assert.Equal((100, 100, 100), (rule.DefaultPenalty, rule.MinPenalty, rule.MaxPenalty));
    }

    // Duy 09/12 (contract.45): loại lỗi Nguy hiểm riêng luôn critical 100 / 100 / 100, không bỏ cờ được
    [Theory]
    [InlineData("TOW_ANGLE_LIMIT")]
    [InlineData("UNSAFE_OPERATION")]
    public async Task Loai_loi_Nguy_hiem_rieng_luon_critical_100(string key)
    {
        var s = await _sut.GetScoringAsync();
        var rule = s.Rules.Single(r => r.MistakeType == key);
        Assert.True(rule.Critical);
        Assert.Equal((100, 100, 100), (rule.DefaultPenalty, rule.MinPenalty, rule.MaxPenalty));
        var ex = await Fails(() => _sut.UpdateScoringAsync(_manager.Id, s with { Rules = [new ScoreRuleDto(key, 10, 5, 30, false)] }));
        Assert.Contains(ex.Details, d => d.Field == "rules[0].critical");
    }

    [Fact]
    public async Task Luu_khong_doi_gi_thi_khong_ghi_audit()
    {
        await _sut.UpdateScoringAsync(_manager.Id, await _sut.GetScoringAsync());
        Assert.Empty(_store.Audit);
    }

    // ───────────────────────────── giới hạn tốc độ (3.5.4)

    [Fact]
    public async Task Doc_gioi_han_toc_do_theo_BR14()
    {
        var s = await _sut.GetSpeedLimitsAsync();
        Assert.Equal(5, s.Limits.Count);
        Assert.Contains(s.Limits, l => l is { VehicleCode: "F4D", ZoneOrState: "SERVICE_ROAD", LimitKmh: 20 } && l.Source.StartsWith("M-095", StringComparison.Ordinal));
        Assert.Equal(2, s.OverspeedToleranceSec);
    }

    [Fact]
    public async Task RS10_Ha_gioi_han_thi_ha_vung_cua_kich_ban_ACTIVE()
    {
        var pushback = _store.Scenarios.Single(s => s.Code == "S07-F16D-PushbackA320");
        pushback.CompletionTolerances = """{"positionM":0.5,"speedZones":[{"zoneCode":"PUSHBACK","limitKmh":5},{"zoneCode":"UNLADEN","limitKmh":20}]}""";
        var current = await _sut.GetSpeedLimitsAsync();
        var limits = current.Limits.Select(l => l.ZoneOrState == "PUSHBACK" ? l with { LimitKmh = 4, Source = "prototype value" } : l)
            .Append(new SpeedLimitDto("F16D", "LADEN", 15, "M-096 §8.6")).ToList();

        var saved = await _sut.UpdateSpeedLimitsAsync(_manager.Id, new SpeedLimitSettingsDto(limits, 3));

        Assert.Equal(6, saved.Limits.Count);
        Assert.Equal(3, saved.OverspeedToleranceSec);
        Assert.Contains("\"limitKmh\":4", pushback.CompletionTolerances);   // hạ theo
        Assert.Contains("\"limitKmh\":20", pushback.CompletionTolerances);  // UNLADEN 20 < 25 giữ nguyên
        var audit = Assert.Single(_store.Audit, a => a.Action == AuditActions.SpeedLimitChanged);
        Assert.Contains("S07-F16D-PushbackA320", audit.Detail);
    }

    [Fact]
    public async Task Gioi_han_ngoai_khoang_thieu_nguon_xe_la_400()
    {
        var bad = new SpeedLimitSettingsDto([new SpeedLimitDto("F16D", "PUSHBACK", 41, "")], 2);
        var ex = await Fails(() => _sut.UpdateSpeedLimitsAsync(_manager.Id, bad));
        Assert.Contains(ex.Details, d => d.Field == "limits[0].limitKmh");
        Assert.Contains(ex.Details, d => d.Field == "limits[0].source");

        var unknown = await Fails(() => _sut.UpdateSpeedLimitsAsync(_manager.Id, new SpeedLimitSettingsDto([new SpeedLimitDto("F99", "PUSHBACK", 5, "x")], 2)));
        Assert.Contains(unknown.Details, d => d.Field == "limits[0].vehicleCode");
    }

    // ───────────────────────────── danh mục sự cố

    [Fact]
    public async Task Danh_muc_su_co_du_7_ma_kem_xe_ap_dung()
    {
        var faults = await _sut.ListFaultsAsync();
        Assert.Equal(ReferenceData.FaultCodes, faults.Select(f => f.Code));
        Assert.All(faults, f => Assert.False(string.IsNullOrWhiteSpace(f.ExpectedReaction)));
        Assert.Equal(["F16D"], faults.Single(f => f.Code == "SHEAR_PIN_SHEARED").VehicleCodes);
    }
}
