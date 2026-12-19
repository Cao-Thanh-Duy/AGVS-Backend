using System.Globalization;
using System.Text.Json.Nodes;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Client;
using AGVS.BLL.Modules.Exercises;
using AGVS.BLL.Modules.Results;
using AGVS.BLL.Modules.Settings.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;
using AGVS.DAL.Repositories;

using FluentValidation;

namespace AGVS.BLL.Modules.Settings;

/// <summary>Cấu hình mô phỏng W-06 (SRS 3.5.2 – 3.5.4, UC-09, UC-10) và danh mục sự cố cố định.</summary>
public interface ISettingsService
{
    Task<IReadOnlyList<WeatherPresetDto>> ListPresetsAsync(CatalogStatus? status, CancellationToken ct = default);
    Task<WeatherPresetDto> CreatePresetAsync(Guid actorId, WeatherPresetInput input, CancellationToken ct = default);
    Task<WeatherPresetDto> UpdatePresetAsync(Guid actorId, Guid presetId, WeatherPresetInput input, CancellationToken ct = default);

    Task<ScoringSettingsDto> GetScoringAsync(CancellationToken ct = default);
    Task<ScoringSettingsDto> UpdateScoringAsync(Guid actorId, ScoringSettingsDto request, CancellationToken ct = default);

    Task<SpeedLimitSettingsDto> GetSpeedLimitsAsync(CancellationToken ct = default);
    Task<SpeedLimitSettingsDto> UpdateSpeedLimitsAsync(Guid actorId, SpeedLimitSettingsDto request, CancellationToken ct = default);

    Task<IReadOnlyList<FaultDefinitionDto>> ListFaultsAsync(CancellationToken ct = default);
}

public sealed class SettingsService(
    ISettingsRepository settings,
    ICatalogRepository catalog,
    IUserRepository users,
    IUnitOfWork uow,
    IAuditTrail audit,
    IValidator<WeatherPresetInput> presetValidator,
    IValidator<ScoringSettingsDto> scoringValidator,
    IValidator<SpeedLimitSettingsDto> speedValidator,
    TimeProvider clock,
    IContentChangeNotifier? changes = null) : ISettingsService
{
    // Ba dòng score_rules không phải loại lỗi (thay cho system_settings, Agent-Rules 01 §8)
    public const string PassThresholdKey = "PASS_THRESHOLD";
    public const string TimeLimitKey = "TIME_LIMIT_MIN";
    public const string OverspeedToleranceKey = "OVERSPEED_TOLERANCE_SEC";
    /// <summary>Va chạm tàu bay / người — luôn CRITICAL (BR-16).</summary>
    public const string CriticalCollisionKey = "COLLISION_CRITICAL";
    // Lỗi Nguy hiểm đánh rớt bài nên điểm trừ cố định 100 (Duy 09/12)
    public const int CriticalPenalty = 100;
    private static readonly string[] SettingKeys = [PassThresholdKey, TimeLimitKey, OverspeedToleranceKey, .. ProficiencyRules.Keys];

    /// <summary>Tên và phản ứng mong đợi của danh mục sự cố cố định (ReferenceData.FaultCodes).</summary>
    private static readonly Dictionary<string, (string Name, string Reaction)> Faults = new()
    {
        ["BRAKE_FAILURE"] = ("Mất phanh", "Nhả ga, dùng phanh tay / phanh khẩn cấp, dừng xe an toàn và báo cáo"),
        ["OBSTACLE"] = ("Vật cản trên tuyến", "Giảm tốc, dừng trước vật cản, chờ dọn đường"),
        ["WARNING_LIGHT"] = ("Đèn cảnh báo trên bảng đồng hồ", "Dừng xe, tắt máy, báo kỹ thuật, không tiếp tục vận hành"),
        ["GROUND_CONTROL_STOP"] = ("Lệnh dừng của điều phối mặt đất", "Dừng ngay, cài phanh tay, chờ lệnh tiếp"),
        ["TOWBAR_DISCONNECTED"] = ("Cần kéo tuột khỏi xe", "Dừng khẩn cấp, cài phanh tay, báo headset operator"),
        ["SHEAR_PIN_SHEARED"] = ("Gãy chốt an toàn towbar", "Dừng khẩn cấp, gài phanh tay, báo headset operator"),
        ["HEADSET_LOST"] = ("Mất liên lạc headset", "Dừng đẩy, cài phanh tay, chờ khôi phục liên lạc hoặc tín hiệu tay"),
    };

    // ───────────────────────────── preset thời tiết (3.5.2)

    public async Task<IReadOnlyList<WeatherPresetDto>> ListPresetsAsync(CatalogStatus? status, CancellationToken ct = default) =>
        [.. (await settings.ListPresetsAsync(status, ct)).Select(ToDto)];

    public async Task<WeatherPresetDto> CreatePresetAsync(Guid actorId, WeatherPresetInput input, CancellationToken ct = default)
    {
        await presetValidator.EnsureValidAsync(input, ct);
        var actor = await LoadActor(actorId, ct);
        var name = input.Name.Trim();
        await EnsureNameFree(name, null, ct);
        var preset = new WeatherPreset { Id = Guid.CreateVersion7(), Name = name };
        Apply(preset, input);
        settings.Add(preset);
        audit.Record(actor, AuditActions.PresetSaved, "WEATHER_PRESET", preset.Id.ToString(), new { preset.Name });
        await uow.SaveChangesAsync(ct);
        changes?.Publish("settings"); // Duy 09/12: thời tiết, quy tắc chấm, tốc độ nằm trong /client/content
        return ToDto(preset);
    }

    public async Task<WeatherPresetDto> UpdatePresetAsync(Guid actorId, Guid presetId, WeatherPresetInput input, CancellationToken ct = default)
    {
        await presetValidator.EnsureValidAsync(input, ct);
        var actor = await LoadActor(actorId, ct);
        var preset = await settings.GetPresetAsync(presetId, ct) ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy preset", AppErrorKind.NotFound);
        await EnsureNameFree(input.Name.Trim(), preset.Id, ct);

        // BR-33, MSG-65: preset dùng trong bài READY/PUBLISHED không ngừng dùng được
        if (preset.Status == CatalogStatus.Active && input.Status == CatalogStatus.Retired)
        {
            var count = await settings.CountApprovedVersionsUsingPresetAsync(preset.Id, ct);
            if (count > 0)
                throw new AppException(ErrorCodes.InUse, $"Preset đang dùng trong {count} phiên bản bài đã duyệt", AppErrorKind.BusinessRule)
                {
                    Details = [new ErrorDetail("count", count.ToString(CultureInfo.InvariantCulture))],
                };
        }
        Apply(preset, input);
        audit.Record(actor, AuditActions.PresetSaved, "WEATHER_PRESET", preset.Id.ToString(), new { preset.Name, Status = preset.Status.ToString() });
        await uow.SaveChangesAsync(ct);
        changes?.Publish("settings"); // Duy 09/12: thời tiết, quy tắc chấm, tốc độ nằm trong /client/content
        return ToDto(preset);
    }

    // ───────────────────────────── quy tắc chấm (3.5.3)

    public async Task<ScoringSettingsDto> GetScoringAsync(CancellationToken ct = default) =>
        ToScoring(await settings.ListScoreRulesAsync(ct), await settings.ListScoringWeightsAsync(ct));

    public async Task<ScoringSettingsDto> UpdateScoringAsync(Guid actorId, ScoringSettingsDto request, CancellationToken ct = default)
    {
        await scoringValidator.EnsureValidAsync(request, ct);
        var actor = await LoadActor(actorId, ct);
        var rules = (await settings.ListScoreRulesAsync(ct)).ToDictionary(r => r.RuleKey);

        var errors = new List<ErrorDetail>();
        foreach (var (rule, i) in request.Rules.Select((r, i) => (r, i)))
        {
            if (SettingKeys.Contains(rule.MistakeType) || !rules.ContainsKey(rule.MistakeType))
                errors.Add(new ErrorDetail($"rules[{i}].mistakeType", $"Không có loại lỗi {rule.MistakeType}"));
            else if (ReferenceData.AlwaysCriticalRules.Contains(rule.MistakeType) && !rule.Critical)
                errors.Add(new ErrorDetail($"rules[{i}].critical", rule.MistakeType == CriticalCollisionKey
                    ? "Va chạm tàu bay hoặc người luôn là lỗi nghiêm trọng (BR-16)"
                    : "Loại lỗi này luôn là lỗi Nguy hiểm"));
        }
        // Hội đồng 12/12: hệ số nhóm lỗi trong khoảng của nhóm, bước 0,1; trọng số giai đoạn là số nguyên 1 – 10, min ≤ mặc định ≤ max
        var weights = (await settings.ListScoringWeightsAsync(ct)).ToDictionary(w => w.Key);
        foreach (var (g, i) in (request.Groups ?? []).Select((g, i) => (g, i)))
        {
            if (g.Group == MistakeGroups.Stage || !weights.TryGetValue(g.Group, out var row))
                errors.Add(new ErrorDetail($"groups[{i}].group", $"Không có nhóm lỗi {g.Group}"));
            else if (g.Weight < row.MinValue || g.Weight > row.MaxValue || decimal.Round(g.Weight, 1) != g.Weight)
                errors.Add(new ErrorDetail($"groups[{i}].weight", $"Hệ số phải từ {WeightMath.Format(row.MinValue)} đến {WeightMath.Format(row.MaxValue)}, bước 0,1"));
        }
        if (request.StageWeight is { } sw && (sw.Min < 1 || sw.Max > 10 || sw.Min > sw.Default || sw.Default > sw.Max))
            errors.Add(new ErrorDetail("stageWeight", "Trọng số giai đoạn: 1 ≤ tối thiểu ≤ mặc định ≤ tối đa ≤ 10"));
        if (request.Levels is { } lv)
        {
            if (lv.GoodScore is < 0 or > 100 || lv.ExcellentScore is < 0 or > 100 || lv.ExcellentScore < lv.GoodScore)
                errors.Add(new ErrorDetail("levels.excellentScore", "Điểm xếp loại từng bài từ 0 đến 100, mức Giỏi không thấp hơn mức Khá"));
            if (lv.SummaryAverageScore < 0 || lv.SummaryExcellentScore > 100 || lv.SummaryGoodScore > lv.SummaryExcellentScore || lv.SummaryAverageScore > lv.SummaryGoodScore)
                errors.Add(new ErrorDetail("levels.summaryExcellentScore", "Điểm xếp loại tổng kết: 0 ≤ Trung bình ≤ Khá ≤ Giỏi ≤ 100"));
            if (lv.FastTimePct < 10 || lv.OnTimePct > 300 || lv.FastTimePct > lv.OnTimePct)
                errors.Add(new ErrorDetail("levels.fastTimePct", "Thời gian xếp loại: 10% ≤ Nhanh ≤ Đúng giờ ≤ 300%"));
        }
        if (errors.Count > 0)
            throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ") { Details = errors };

        var now = clock.GetUtcNow();
        var changed = new List<string>();
        void Set(ScoreRule r, int def, int min, int max, bool critical)
        {
            if (r.DefaultValue == def && r.MinValue == min && r.MaxValue == max && r.Critical == critical) return;
            (r.DefaultValue, r.MinValue, r.MaxValue, r.Critical, r.UpdatedAt) = ((short)def, (short)min, (short)max, critical, now);
            changed.Add(r.RuleKey);
        }
        // Duy 09/12: lỗi Nguy hiểm đánh rớt bài nên điểm trừ luôn 100 / 100 / 100 (Portal tự đổi khi tích, ở đây giữ cho mọi lời gọi API)
        foreach (var rule in request.Rules)
        {
            if (rule.Critical) Set(rules[rule.MistakeType], CriticalPenalty, CriticalPenalty, CriticalPenalty, true);
            else Set(rules[rule.MistakeType], rule.DefaultPenalty, rule.MinPenalty, rule.MaxPenalty, false);
        }
        Set(rules[PassThresholdKey], request.PassThreshold.Default, request.PassThreshold.Min, request.PassThreshold.Max, false);
        Set(rules[TimeLimitKey], request.TimeLimitMin.Default, request.TimeLimitMin.Min, request.TimeLimitMin.Max, false);
        if (request.Levels is { } levels)
            foreach (var (key, value) in new[]
            {
                (ProficiencyRules.ExcellentScoreKey, levels.ExcellentScore), (ProficiencyRules.GoodScoreKey, levels.GoodScore),
                (ProficiencyRules.SummaryExcellentKey, levels.SummaryExcellentScore), (ProficiencyRules.SummaryGoodKey, levels.SummaryGoodScore),
                (ProficiencyRules.SummaryAverageKey, levels.SummaryAverageScore),
                (ProficiencyRules.FastTimeKey, levels.FastTimePct), (ProficiencyRules.OnTimeKey, levels.OnTimePct),
            })
                Set(rules[key], value, rules[key].MinValue, rules[key].MaxValue, false);
        foreach (var g in request.Groups ?? [])
        {
            var row = weights[g.Group];
            if (row.Value == g.Weight) continue;
            (row.Value, row.UpdatedAt) = (g.Weight, now);
            changed.Add(g.Group);
        }
        if (request.StageWeight is { } stage && weights.TryGetValue(MistakeGroups.Stage, out var stageRow)
            && (stageRow.Value != stage.Default || stageRow.MinValue != stage.Min || stageRow.MaxValue != stage.Max))
        {
            (stageRow.Value, stageRow.MinValue, stageRow.MaxValue, stageRow.UpdatedAt) = (stage.Default, stage.Min, stage.Max, now);
            changed.Add(MistakeGroups.Stage);
        }

        if (changed.Count > 0)
        {
            // Áp dụng cho phiên bản bài tạo sau thời điểm lưu; bản đã duyệt và phiên đã ghi giữ nguyên (BR-18, BR-20)
            audit.Record(actor, AuditActions.ScoringRuleChanged, "SCORE_RULE", null, new { Rules = changed });
            await uow.SaveChangesAsync(ct);
            changes?.Publish("settings"); // Duy 09/12: thời tiết, quy tắc chấm, tốc độ nằm trong /client/content
        }
        return ToScoring(rules.Values, weights.Values);
    }

    // ───────────────────────────── giới hạn tốc độ (3.5.4)

    public async Task<SpeedLimitSettingsDto> GetSpeedLimitsAsync(CancellationToken ct = default)
    {
        var map = (await settings.ListMapsForUpdateAsync(ct)).FirstOrDefault();
        var tolerance = (await settings.ListScoreRulesAsync(ct)).FirstOrDefault(r => r.RuleKey == OverspeedToleranceKey)?.DefaultValue ?? 2;
        return new SpeedLimitSettingsDto(map is null ? [] : ReadLimits(map.SpeedZones), tolerance);
    }

    public async Task<SpeedLimitSettingsDto> UpdateSpeedLimitsAsync(Guid actorId, SpeedLimitSettingsDto request, CancellationToken ct = default)
    {
        await speedValidator.EnsureValidAsync(request, ct);
        var actor = await LoadActor(actorId, ct);
        var vehicles = await settings.VehicleCodesAsync(ct);
        var unknown = request.Limits.Select((l, i) => (l, i)).Where(x => !vehicles.Contains(x.l.VehicleCode)).ToList();
        if (unknown.Count > 0)
            throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ")
            {
                Details = [.. unknown.Select(x => new ErrorDetail($"limits[{x.i}].vehicleCode", $"Không có xe {x.l.VehicleCode}"))],
            };

        // Lưu thành speed_zones của các bản đồ (một bản đồ trong Release 1.0)
        var zonesJson = new JsonArray([.. request.Limits.Select(l => (JsonNode)new JsonObject
        {
            ["vehicle"] = l.VehicleCode,
            ["zone"] = l.ZoneOrState,
            ["limitKmh"] = l.LimitKmh,
            ["source"] = l.Source.Trim(),
        })]).ToJsonString();
        foreach (var map in await settings.ListMapsForUpdateAsync(ct)) map.SpeedZones = zonesJson;

        var tolerance = (await settings.ListScoreRulesAsync(ct)).Single(r => r.RuleKey == OverspeedToleranceKey);
        if (tolerance.DefaultValue != request.OverspeedToleranceSec)
            (tolerance.DefaultValue, tolerance.UpdatedAt) = ((short)request.OverspeedToleranceSec, clock.GetUtcNow());

        // Hạ giới hạn dưới vùng của kịch bản ACTIVE → hạ vùng đó theo (Portal đã hỏi xác nhận MSG-10); bản bài đã duyệt giữ giới hạn riêng (BR-20)
        var lowered = new List<string>();
        foreach (var scenario in await settings.ListActiveScenariosForUpdateAsync(ct))
            if (LowerScenarioZones(scenario, request.Limits.Where(l => l.VehicleCode == scenario.Vehicle.Code).ToDictionary(l => l.ZoneOrState, l => l.LimitKmh)))
            {
                scenario.UpdatedAt = clock.GetUtcNow();
                lowered.Add(scenario.Code);
            }

        audit.Record(actor, AuditActions.SpeedLimitChanged, "SPEED_LIMIT", null, new
        {
            Limits = request.Limits.Select(l => $"{l.VehicleCode} {l.ZoneOrState} {l.LimitKmh.ToString(CultureInfo.InvariantCulture)}"),
            request.OverspeedToleranceSec,
            LoweredScenarios = lowered,
        });
        await uow.SaveChangesAsync(ct);
        changes?.Publish("settings"); // Duy 09/12: thời tiết, quy tắc chấm, tốc độ nằm trong /client/content
        return await GetSpeedLimitsAsync(ct);
    }

    /// <summary>Vùng tốc độ riêng của kịch bản nằm trong completion_tolerances.speedZones (Agent-Rules 01 §8).</summary>
    private static bool LowerScenarioZones(Scenario scenario, Dictionary<string, decimal> system)
    {
        if (string.IsNullOrWhiteSpace(scenario.CompletionTolerances) || JsonNode.Parse(scenario.CompletionTolerances) is not JsonObject tol
            || tol["speedZones"] is not JsonArray zones)
            return false;
        var changed = false;
        foreach (var zone in zones.OfType<JsonObject>().ToList())
        {
            var code = zone["zoneCode"]?.GetValue<string>() ?? "";
            if (!system.TryGetValue(code, out var max))
            {
                zones.Remove(zone); // vùng không còn trong giới hạn hệ thống
                changed = true;
            }
            else if (zone["limitKmh"]?.GetValue<decimal>() > max)
            {
                zone["limitKmh"] = max;
                changed = true;
            }
        }
        if (changed) scenario.CompletionTolerances = tol.ToJsonString();
        return changed;
    }

    // ───────────────────────────── danh mục sự cố (chỉ đọc)

    public async Task<IReadOnlyList<FaultDefinitionDto>> ListFaultsAsync(CancellationToken ct = default)
    {
        // Xe áp dụng = xe có kịch bản cho phép chèn sự cố đó
        var scenarios = await catalog.ListScenariosAsync(null, null, null, ct);
        return [.. ReferenceData.FaultCodes.Select(code => new FaultDefinitionDto(code, Faults[code].Name, Faults[code].Reaction,
            [.. scenarios.Where(s => s.FaultOptions.Contains($"\"{code}\"", StringComparison.Ordinal)).Select(s => s.Vehicle.Code).Distinct().Order()]))];
    }

    // ───────────────────────────── tiện ích

    private static WeatherPresetDto ToDto(WeatherPreset p) =>
        new(p.Id, p.Name, p.Weather, p.Intensity, p.VisibilityM, p.SurfaceFriction, p.Status);

    private static void Apply(WeatherPreset p, WeatherPresetInput input)
    {
        p.Name = input.Name.Trim();
        p.Weather = input.Weather;
        p.Intensity = input.Weather == Weather.Clear ? null : input.Intensity;
        p.VisibilityM = input.VisibilityM;
        p.SurfaceFriction = input.SurfaceFriction;
        p.Status = input.Status;
    }

    private static ScoringSettingsDto ToScoring(IEnumerable<ScoreRule> all, IEnumerable<ScoringWeight> weightRows)
    {
        var weightList = weightRows.OrderBy(w => w.DisplayOrder).ToList();
        var stageRow = weightList.FirstOrDefault(w => w.Key == MistakeGroups.Stage);
        var rules = all.ToList();
        RangeDto Range(string key)
        {
            var r = rules.Single(x => x.RuleKey == key);
            return new RangeDto(r.DefaultValue, r.MinValue, r.MaxValue);
        }
        return new ScoringSettingsDto(
            [.. rules.Where(r => !SettingKeys.Contains(r.RuleKey)).OrderBy(r => r.RuleKey)
                .Select(r => new ScoreRuleDto(r.RuleKey, r.DefaultValue, r.MinValue, r.MaxValue, r.Critical) { Group = r.GroupKey })],
            Range(PassThresholdKey), Range(TimeLimitKey),
            [.. weightList.Where(w => w.Key != MistakeGroups.Stage).Select(w => new MistakeGroupWeightDto(w.Key, w.Label, w.Value, w.MinValue, w.MaxValue))],
            stageRow is null ? null : new RangeDto((int)stageRow.Value, (int)stageRow.MinValue, (int)stageRow.MaxValue),
            ToLevels(ProficiencyRules.From(rules)));

        static LevelSettingsDto ToLevels(ProficiencyRules l) => new(l.ExcellentScore, l.GoodScore, l.SummaryExcellentScore, l.SummaryGoodScore, l.SummaryAverageScore, l.FastTimePct, l.OnTimePct);
    }

    private static List<SpeedLimitDto> ReadLimits(string json) =>
        JsonNode.Parse(string.IsNullOrWhiteSpace(json) ? "[]" : json) is JsonArray a
            ? [.. a.OfType<JsonObject>().Select(z => new SpeedLimitDto(
                z["vehicle"]?.GetValue<string>() ?? "", z["zone"]?.GetValue<string>() ?? "",
                z["limitKmh"]?.GetValue<decimal>() ?? 0, z["source"]?.GetValue<string>() ?? ""))]
            : [];

    private async Task EnsureNameFree(string name, Guid? exceptId, CancellationToken ct)
    {
        // MSG-08: tên preset duy nhất
        if (await settings.PresetNameInUseAsync(name, exceptId, ct))
            throw new AppException(ErrorCodes.Duplicate, $"Preset {name} đã tồn tại", AppErrorKind.Conflict)
            {
                Details = [new ErrorDetail("name", $"{name} đã tồn tại")],
            };
    }

    private async Task<User> LoadActor(Guid id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Phiên đăng nhập không hợp lệ", AppErrorKind.Unauthorized);
}
