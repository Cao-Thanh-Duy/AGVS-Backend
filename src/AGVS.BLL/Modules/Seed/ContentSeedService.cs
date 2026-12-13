using System.Security.Cryptography;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Catalog;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Exercises;
using AGVS.BLL.Modules.Exercises.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;
using AGVS.DAL.Repositories;

using Microsoft.Extensions.Logging;

namespace AGVS.BLL.Modules.Seed;

/// <summary>
/// Bài định sẵn (BE-02 phần 2b): 19 bài học LEARN (mỗi kịch bản một bài, một stage) và 10 bài luyện tập PRACTICE, PUBLISHED,
/// chỉ đọc (BR-39). Tạo qua <see cref="IExerciseService"/> (tạo → nộp → đăng) để dữ liệu và kiểm tra giống hệt bài soạn trên Web,
/// chủ bài là tài khoản hệ thống <see cref="SystemUsername"/> (không đăng nhập được). Chạy ở mọi môi trường lúc khởi tạo CSDL;
/// bài đã có (theo mã) thì bỏ qua nên chạy lại an toàn.
/// Bước, tuyến, sự cố cho phép lấy từ kịch bản (bước = bài học Unity, bản chốt); chuỗi stage, môi trường, sự cố của bài luyện tập
/// tham khảo <c>docs/exercises/README.md</c> / <c>AGVS_Exercises_10.drawio</c> (chưa chốt — Unity là bản quyết định).
/// </summary>
public sealed class ContentSeedService(
    IUserRepository users,
    IExerciseRepository exercises,
    IExerciseService exerciseService,
    ICatalogService catalog,
    ISettingsRepository settings,
    IUnitOfWork uow,
    IPasswordHasher hasher,
    TimeProvider clock,
    ILogger<ContentSeedService> logger)
{
    public const string SystemUsername = "agvs-system";

    private static readonly Guid Clear = ReferenceData.WeatherPresets[0].Id;
    private static readonly Guid RainLight = ReferenceData.WeatherPresets[1].Id;
    private static readonly Guid RainHeavy = ReferenceData.WeatherPresets[2].Id;
    private static readonly Guid FogLight = ReferenceData.WeatherPresets[3].Id;
    private static readonly Guid FogHeavy = ReferenceData.WeatherPresets[4].Id;

    /// <summary>
    /// Một stage của bài luyện tập: kịch bản, thời tiết lúc vào, đổi thời tiết (giây), sự cố (theo trigger mặc định của kịch bản), nhánh của
    /// kịch bản (GĐ4, contract.35: ghi rõ cho kịch bản nhiều cách làm để Unity và Portal cùng một nhánh, không phải đoán).
    /// </summary>
    private sealed record PracticeStage(string Scenario, Guid? Weather = null, Guid? ChangeTo = null, int ChangeAtSec = 60, string? Fault = null,
        string? Branch = null);

    private sealed record Practice(string Code, string Name, string Objective, TimeOfDay Time, int TimeLimitMin, PracticeStage[] Stages);

    // README "Bước 2 — 10 bài luyện tập" (tham khảo); GĐ6 (Duy 28/11, plan mục 4b): 5 bài chèn kịch bản nối để mọi cặp giai đoạn liền mạch —
    // sự cố / đổi thời tiết gắn theo giai đoạn nên đi theo kịch bản của nó khi chèn thêm giai đoạn
    private static readonly Practice[] Practices =
    [
        new("EX01-F4D-LamQuenXe", "Làm quen xe F4D", "Kiểm tra xe, khởi động, chạy tiến lùi và đỗ xe tắt máy F4D trong một ca.", TimeOfDay.Day, 30,
            // T-02 khởi động trong nhà xưởng không nối được bãi → T-11 khởi động tại bãi
            [new("S01-F4D-KiemTraXe"), new("S11-F4D-KhoiDongTaiBai"), new("S03-F4D-TienLuiLai"), new("S04-F4D-DungDoTatMay")]),
        new("EX02-F4D-DollyULD", "Kéo dolly có ULD đến xe nâng hàng và quay về", "Nối dolly có ULD tại bãi, kéo trên đường công vụ tới xe nâng ULD, rời xe nâng, quay về trả dolly vào ô.", TimeOfDay.Day, 45,
            [new("S12-F4D-NoiDollyRaTapKet", Branch: "có ULD"), new("S10-F4D-KeoDuongCongVu", Branch: "ĐI · có ULD"), new("S05-F4D-DollyXeNangULD", Branch: "TIẾN · có ULD"),
             new("S13-F4D-RoiXeNangVeDiemCho", Branch: "có ULD"), new("S10-F4D-KeoDuongCongVu", Branch: "VỀ"), new("S14-F4D-TraDollyVeBai", Fault: "OBSTACLE")]),
        new("EX03-F4D-BangChuyenMua", "Băng chuyền hành lý trong mưa", "Đưa xe hàng tới băng chuyền trong mưa to, xử lý mất phanh khi đang tiếp cận.", TimeOfDay.Day, 12,
            [new("S06-F4D-XeHangBangChuyen", RainHeavy, Fault: "BRAKE_FAILURE")]),
        new("EX04-F4D-GPUDemSuongMu", "Rơ-moóc GPU ban đêm, chuyển sương mù", "Đưa rơ-moóc GPU tới tàu bay ban đêm, sương mù xuống giữa chừng, dừng theo hiệu lệnh.", TimeOfDay.Night, 15,
            [new("S07-F4D-RoMoocGPU", Clear, FogHeavy, 60, "GROUND_CONTROL_STOP")]),
        new("EX05-F4D-CaDemULD", "Ca đêm: từ kiểm tra xe đến xe nâng ULD", "Ca đêm từ kiểm tra xe, khởi động, nối dolly tới lùi tiếp cận xe nâng ULD.", TimeOfDay.Night, 45,
            [new("S01-F4D-KiemTraXe"), new("S11-F4D-KhoiDongTaiBai"), new("S12-F4D-NoiDollyRaTapKet", Branch: "có ULD"),
             new("S10-F4D-KeoDuongCongVu", Fault: "WARNING_LIGHT", Branch: "ĐI · có ULD"), new("S05-F4D-DollyXeNangULD", Branch: "LÙI · có ULD")]),
        new("EX01-F16D-LamQuenXe", "Làm quen xe F16D", "Kiểm tra xe và cần kéo, khởi động, chạy tiến lùi và đỗ xe tắt máy F16D.", TimeOfDay.Day, 30,
            [new("S01-F16D-KiemTraXeVaCan"), new("S02-F16D-KhoiDong"), new("S03-F16D-TienLuiCheDoLai"), new("S04-F16D-DungDoTatMay")]),
        new("EX02-F16D-NoiCanTauBay", "Từ bãi đỗ đến khi nối cần với tàu bay", "Từ kiểm tra xe tới lắp cần, chạy kèm cần đến tàu bay trong sương nhẹ và nối cần.", TimeOfDay.Day, 45,
            // lắp cần ở bãi (G-10) thay G-09 LẮP; chuyển cần sang móc trước (G-11) trước khi tiếp cận TIẾN
            [new("S01-F16D-KiemTraXeVaCan"), new("S02-F16D-KhoiDong"), new("S10-F16D-LapCanTaiBai"),
             new("S05-F16D-ChayKemCan", FogLight, Branch: "ĐI"), new("S11-F16D-ChuyenCanMocTruoc", FogLight),
             new("S06-F16D-TiepCanNoiCan", FogLight, Fault: "TOWBAR_DISCONNECTED", Branch: "TIẾN vào (để đẩy lùi)")]),
        new("EX03-F16D-PushbackHoanChinh", "Pushback hoàn chỉnh", "Nối cần, đẩy lùi A320 theo PB-01, tháo cần, chạy về và đỗ xe tắt máy.", TimeOfDay.Day, 40,
            [new("S06-F16D-TiepCanNoiCan", Branch: "TIẾN vào (để đẩy lùi)"), new("S07-F16D-PushbackA320", Fault: "SHEAR_PIN_SHEARED"),
             new("S09-F16D-LapThaoCan", Branch: "THÁO"), new("S05-F16D-ChayKemCan", Branch: "VỀ"), new("S12-F16D-CatCanVeBai"), new("S04-F16D-DungDoTatMay")]),
        new("EX04-F16D-PushbackDem", "Pushback ban đêm", "Nối cần và đẩy lùi A320 ban đêm, xử lý mất liên lạc tai nghe.", TimeOfDay.Night, 20,
            [new("S06-F16D-TiepCanNoiCan", Branch: "TIẾN vào (để đẩy lùi)"), new("S07-F16D-PushbackA320", Fault: "HEADSET_LOST")]),
        new("EX05-F16D-KeoTienSuongMu", "Kéo tiến tàu bay trong sương mù", "Nối cần và kéo tiến A320 tới vị trí mới trong sương mù dày, xử lý vật cản trên tuyến.", TimeOfDay.Day, 20,
            [new("S06-F16D-TiepCanNoiCan", FogHeavy, Branch: "LÙI vào (để kéo tiến)"), new("S08-F16D-KeoTienA320", FogHeavy, Fault: "OBSTACLE")]),
    ];

    /// <summary>Chuỗi kịch bản + nhánh của 10 bài luyện tập định sẵn — để test kiểm nhánh hợp lệ và chỗ nào đã liền mạch (GĐ4).</summary>
    public static IReadOnlyList<(string Code, IReadOnlyList<(string Scenario, string? Branch)> Stages)> PracticeChains =>
        [.. Practices.Select(p => (p.Code, (IReadOnlyList<(string, string?)>)[.. p.Stages.Select(s => (s.Scenario, s.Branch))]))];

    public async Task SeedAsync(CancellationToken ct = default)
    {
        var owner = await OwnerAsync(ct);
        // mức độ theo cờ Nguy hiểm của score_rules như lúc lưu (ExerciseService) — trước chỉ va chạm tàu bay / người là Nguy hiểm nên
        // bài định sẵn có loại lỗi Nguy hiểm khác (UNSAFE_OPERATION…) lần khởi động nào cũng lệch và lên phiên bản mới (Duy 10/12)
        _critical = (await settings.ListScoreRulesAsync(ct)).Where(r => r.Critical).Select(r => r.RuleKey).ToHashSet(StringComparer.Ordinal);
        var scenarios = new Dictionary<string, ScenarioDto>();
        foreach (var s in await catalog.ListScenariosAsync(new ListScenariosRequest(), ct))
            scenarios[s.Code] = await catalog.GetScenarioAsync(s.Id, ct);

        var created = 0;
        foreach (var sc in scenarios.Values.OrderBy(s => s.Code, StringComparer.Ordinal))
        {
            var input = new ExerciseVersionInput(
                $"Học: {sc.Name} ({sc.VehicleCode})", sc.Description, Procedure(sc), TimeOfDay.Day, 120, MaxSpeed([sc]), 80,
                [Stage(1, sc, TimeOfDay.Day, Clear, null, 60, null)], null);
            if (await CreateAsync(owner, sc.Code, ExercisePurpose.Learn, input, ct)) created++;
        }
        foreach (var p in Practices)
        {
            var stageScenarios = p.Stages.Select(s => scenarios.GetValueOrDefault(s.Scenario)).ToList();
            if (stageScenarios.Any(s => s is null))
            {
                logger.LogWarning("Seed nội dung: bỏ qua {Code} — thiếu kịch bản", p.Code);
                continue;
            }
            var resolved = stageScenarios.Select(s => s!).ToList();
            var stages = p.Stages.Select((s, i) => Stage(i + 1, resolved[i], p.Time, s.Weather ?? Clear, s.ChangeTo, s.ChangeAtSec, s.Fault) with { Branch = s.Branch })
                .ToList();
            var input = new ExerciseVersionInput(p.Name, p.Objective, string.Join("; ", resolved.Select(Procedure).Distinct()), p.Time,
                p.TimeLimitMin, MaxSpeed(resolved), 80, stages, null);
            if (await CreateAsync(owner, p.Code, ExercisePurpose.Practice, input, ct)) created++;
        }
        if (created > 0) logger.LogInformation("Seed nội dung: đã tạo {Count} bài định sẵn (LEARN + PRACTICE)", created);
        if (_updated > 0) logger.LogInformation("Seed nội dung: {Count} bài định sẵn có phiên bản mới theo quy tắc của kịch bản", _updated);
    }

    private int _updated;
    private IReadOnlySet<string> _critical = ReferenceData.AlwaysCriticalRules.ToHashSet(StringComparer.Ordinal);

    /// <summary>
    /// BE-RULES: bài định sẵn đã có (CSDL tạo trước khi có bảng quy tắc theo kịch bản) mà loại lỗi của stage khác bảng → tạo phiên bản
    /// mới theo bảng rồi đăng (BR-20: phiên bản cũ giữ nguyên cho lượt đã làm, bài giao cũ). Tạm bỏ cờ định sẵn để đi đúng vòng đời
    /// của ExerciseService (BR-39 chặn sửa bài định sẵn), xong gắn lại. Bài khớp bảng thì không làm gì.
    /// </summary>
    private async Task<bool> SyncRulesAsync(User owner, string code, ExerciseVersionInput expected, CancellationToken ct)
    {
        var exercise = (await exercises.ListWithVersionsAsync(ct)).FirstOrDefault(e => e.Code == code && e.IsPredefined && e.OwnerId == owner.Id);
        if (exercise is null) return false;
        var latest = (await exerciseService.GetAsync(owner.Id, exercise.Id, ct)).LatestVersion;
        // so loại lỗi, điểm trừ và mức độ: đổi điểm trừ riêng của kịch bản (BE-PENALTY) hay thang mức độ (BE-SEVERITY) cũng lên phiên bản mới;
        // GĐ4: nhánh của stage cũng so — bài định sẵn tạo trước khi có nhánh lên phiên bản mới có nhánh ghi rõ
        // GĐ6: kịch bản và sự cố của stage cũng so — chèn kịch bản nối (vd. S02 → S11-F4D cùng bộ quy tắc) vẫn lên phiên bản mới
        // Hội đồng 12/12: mức độ lưu theo điểm trừ thật (× hệ số nhóm lỗi) — mức mong đợi tính cùng cách, và hệ số nhóm của phiên bản phải
        // trùng hệ số hiện hành (Training Manager đổi hệ số thì bài định sẵn lên phiên bản mới, như đổi điểm trừ theo kịch bản)
        var weightRows = await settings.ListScoringWeightsAsync(ct);
        var current = WeightMath.Read(WeightMath.Snapshot(weightRows));
        static string Keys(ExerciseStageDto s, Func<EvaluationRuleDto, Severity> severity) =>
            s.ScenarioId + "|" + s.Fault?.FaultCode + "|" + s.Branch + "|" + string.Join(",", s.Rules.Select(r => $"{r.MistakeType}:{r.Penalty}:{severity(r)}").Order(StringComparer.Ordinal));
        Severity Expected(EvaluationRuleDto r) => r.MistakeType is null ? r.Severity
            : SeverityScale.Of(WeightMath.Weighted((short)r.Penalty, WeightMath.Of(current, MistakeGroups.Of(r.MistakeType))), r.Severity == Severity.Critical);
        var latestWeights = latest.GroupWeights is null ? "{}" : System.Text.Json.JsonSerializer.Serialize(latest.GroupWeights);
        // Duy 07/12: thời gian cả bài cũng so — phải đủ tổng thời gian ước tính của các giai đoạn
        if (latest.TimeLimitMin == expected.TimeLimitMin && latest.Stages.Count == expected.Stages.Count
            && WeightMath.Same(latestWeights, WeightMath.Snapshot(weightRows))
            && latest.Stages.OrderBy(s => s.StageNumber).Zip(expected.Stages.OrderBy(s => s.StageNumber))
                .All(p => Keys(p.First, r => r.Severity) == Keys(p.Second, Expected)))
            return false;

        var tracked = await exercises.GetAsync(exercise.Id, ct) ?? throw new InvalidOperationException("Không đọc lại được bài định sẵn");
        tracked.IsPredefined = false;
        try
        {
            var version = await exerciseService.SaveDraftAsync(owner.Id, tracked.Id, expected with { RowVersion = latest.RowVersion }, ct);
            await exerciseService.SubmitAsync(owner.Id, version.Id, new SubmitRequest("Quy tắc chấm, nhánh theo kịch bản (seed)"), ct);
            await exerciseService.ApproveSeedAsync(owner.Id, version.Id, ct);
            await exerciseService.PublishAsync(owner.Id, version.Id, ct);
            return true;
        }
        catch (AppException e)
        {
            logger.LogWarning("Seed nội dung: không cập nhật được quy tắc {Code}: {Error} {Details}", code, e.Message,
                string.Join("; ", e.Details.Select(d => $"{d.Field}: {d.Message}")));
            return false;
        }
        finally
        {
            tracked.IsPredefined = true;
            await uow.SaveChangesAsync(ct);
        }
    }

    /// <summary>Tạo → nộp → duyệt (seed) → đăng, rồi gắn mã, mục đích, cờ định sẵn. false khi mã đã có.</summary>
    private async Task<bool> CreateAsync(User owner, string code, ExercisePurpose purpose, ExerciseVersionInput input, CancellationToken ct)
    {
        if ((await exercises.CodesWithPrefixAsync(code, ct)).Contains(code, StringComparer.Ordinal))
        {
            if (await SyncRulesAsync(owner, code, input, ct)) _updated++;
            return false;
        }
        try
        {
            var detail = await exerciseService.CreateAsync(owner.Id, input, ct);
            var versionId = detail.LatestVersion.Id;
            await exerciseService.SubmitAsync(owner.Id, versionId, new SubmitRequest("Bài định sẵn (seed)"), ct);
            await exerciseService.ApproveSeedAsync(owner.Id, versionId, ct);
            await exerciseService.PublishAsync(owner.Id, versionId, ct);
            var exercise = await exercises.GetAsync(detail.Id, ct) ?? throw new InvalidOperationException("Không đọc lại được bài vừa tạo");
            exercise.Code = code;
            exercise.Purpose = purpose;
            exercise.IsPredefined = true;
            await uow.SaveChangesAsync(ct);
            return true;
        }
        catch (AppException e)
        {
            // một bài lỗi (kịch bản đổi, preset bị ngừng…) không chặn API khởi động
            logger.LogWarning("Seed nội dung: không tạo được {Code}: {Error} {Details}", code, e.Message,
                string.Join("; ", e.Details.Select(d => $"{d.Field}: {d.Message}")));
            return false;
        }
    }

    private ExerciseStageDto Stage(int number, ScenarioDto sc, TimeOfDay time, Guid weather, Guid? changeTo, int changeAtSec, string? fault)
    {
        var option = fault is null ? null : sc.FaultOptions.FirstOrDefault(o => o.FaultCode == fault);
        var speed = StageSpeed(sc);
        var dark = time == TimeOfDay.Night || IsWet(weather) || (changeTo is { } c && IsWet(c));
        return new ExerciseStageDto(
            number, sc.Id, sc.StartPointCodes.FirstOrDefault(), null, null,
            sc.RouteCodes.FirstOrDefault() ?? "CHECK-COURSE", null,
            [.. sc.Steps.Select(s => s.Order)],
            option is null ? null : new StageFaultDto(option.FaultCode, option.DefaultTrigger),
            weather,
            changeTo is { } preset ? new WeatherChangeDto(preset, new TriggerDto(TriggerKind.TimeSinceStageStart, changeAtSec)) : null,
            Rules(sc, speed, dark, option is not null, _critical),
            [
                new CompletionConditionDto(CompletionType.StepSequence, null, null, null, "Chưa làm đủ các bước theo đúng thứ tự."),
                new CompletionConditionDto(CompletionType.SafetyCondition, null, null, "PARKING_BRAKE_ON", "Chưa dừng hẳn và gài phanh tay khi kết thúc."),
            ]);
    }

    /// <summary>
    /// Quy tắc của bài định sẵn theo bảng của kịch bản (BE-RULES): bắt buộc + tuỳ chọn, đèn khi đêm / mưa / sương, xử lý sự cố khi stage
    /// có sự cố — đúng các lỗi bài học Unity ghi; điểm trừ = điểm trừ riêng của kịch bản (BE-PENALTY), không có thì mặc định score_rules (BR-24);
    /// va chạm tàu bay / người CRITICAL (BR-16).
    /// </summary>
    public static List<EvaluationRuleDto> Rules(ScenarioDto sc, decimal speed, bool darkOrWeather, bool hasFault, IReadOnlySet<string>? critical = null)
    {
        critical ??= ReferenceData.AlwaysCriticalRules.ToHashSet(StringComparer.Ordinal);
        var source = Procedure(sc);
        return [.. CatalogService.Applicable(sc.RuleOptions, darkOrWeather, hasFault)
            .Select(o => RuleTemplates.Build(o.RuleKey, o.Penalty ?? DefaultPenalty(o.RuleKey), source, speed, critical.Contains(o.RuleKey)))];
    }

    private static int DefaultPenalty(string key) => ReferenceData.ScoreRules.FirstOrDefault(r => r.RuleKey == key)?.DefaultValue ?? 10;

    private static bool IsWet(Guid preset) => ReferenceData.WeatherPresets.FirstOrDefault(p => p.Id == preset)?.Weather is Weather.Rain or Weather.Fog;

    private static string Procedure(ScenarioDto sc) =>
        $"{sc.SyllabusCode} mục {sc.ManualSection ?? "—"}".Length > 64 ? sc.SyllabusCode : $"{sc.SyllabusCode} mục {sc.ManualSection ?? "—"}";

    /// <summary>Tốc độ tối đa của kịch bản: theo mục tiêu (vd. đẩy lùi 5 km/h), không có thì vùng nhanh nhất của xe (BR-14).</summary>
    private static decimal StageSpeed(ScenarioDto sc)
    {
        var zone = sc.SpeedZones.Count > 0 ? sc.SpeedZones.Max(z => z.LimitKmh) : 5m;
        var objective = sc.Objectives.Select(o => o.MaxSpeedKmh).OfType<decimal>().DefaultIfEmpty(zone).Min();
        return Math.Min(objective, zone);
    }

    /// <summary>
    /// Giới hạn tốc độ của bài = stage nhanh nhất, nhưng không vượt giới hạn vùng nhỏ nhất qua các stage (ExerciseService kiểm);
    /// quá tốc từng stage chấm theo quy tắc OVERSPEED của stage đó.
    /// </summary>
    private static decimal MaxSpeed(IReadOnlyCollection<ScenarioDto> scenarios)
    {
        var zoneCap = scenarios.Select(s => s.SpeedZones.Count > 0 ? s.SpeedZones.Max(z => z.LimitKmh) : 5m).DefaultIfEmpty(5m).Min();
        return Math.Min(scenarios.Select(StageSpeed).DefaultIfEmpty(5m).Max(), zoneCap);
    }

    /// <summary>
    /// Chủ của bài định sẵn: Training Manager nhóm <see cref="DemoTeam.Manager"/> (Duy 28/11: W-07 ghi người soạn là CTDuy) khi
    /// tài khoản đó có và còn dùng — bài định sẵn đang thuộc tài khoản hệ thống thì chuyển sang; không có thì dùng tài khoản hệ thống.
    /// </summary>
    private async Task<User> OwnerAsync(CancellationToken ct)
    {
        var system = await SystemOwnerAsync(ct);
        var manager = await users.GetByUsernameAsync(DemoTeam.Manager, ct);
        if (manager is not { Role: UserRole.TrainingManager, Status: UserStatus.Active }) return system;
        var moved = 0;
        foreach (var e in await exercises.ListWithVersionsAsync(ct))
        {
            if (!e.IsPredefined || e.OwnerId != system.Id) continue;
            var tracked = await exercises.GetAsync(e.Id, ct);
            if (tracked is null) continue;
            tracked.OwnerId = manager.Id;
            tracked.Owner = manager;
            moved++;
        }
        if (moved > 0)
        {
            await uow.SaveChangesAsync(ct);
            logger.LogInformation("Seed nội dung: chuyển {Count} bài định sẵn sang {Owner}", moved, manager.Username);
        }
        return manager;
    }

    /// <summary>Tài khoản hệ thống cho bài định sẵn: Training Manager hệ thống, tắt (không đăng nhập được), mật khẩu ngẫu nhiên không ai biết.</summary>
    private async Task<User> SystemOwnerAsync(CancellationToken ct)
    {
        var user = await users.GetByUsernameAsync(SystemUsername, ct);
        if (user is not null) return user;
        user = new User
        {
            Username = SystemUsername,
            FullName = "Nội dung định sẵn AGVS",
            Role = UserRole.TrainingManager,
            Status = UserStatus.Inactive,
            PasswordHash = hasher.Hash(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))),
            CreatedAt = clock.GetUtcNow(),
        };
        users.Add(user);
        await uow.SaveChangesAsync(ct);
        return user;
    }
}
