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

    /// <summary>Một stage của bài luyện tập: kịch bản, thời tiết lúc vào, đổi thời tiết (giây), sự cố (theo trigger mặc định của kịch bản).</summary>
    private sealed record PracticeStage(string Scenario, Guid? Weather = null, Guid? ChangeTo = null, int ChangeAtSec = 60, string? Fault = null);

    private sealed record Practice(string Code, string Name, string Objective, TimeOfDay Time, int TimeLimitMin, PracticeStage[] Stages);

    // README "Bước 2 — 10 bài luyện tập" (tham khảo)
    private static readonly Practice[] Practices =
    [
        new("EX01-F4D-LamQuenXe", "Làm quen xe F4D", "Kiểm tra xe, khởi động, chạy tiến lùi và đỗ xe tắt máy F4D trong một ca.", TimeOfDay.Day, 30,
            [new("S01-F4D-KiemTraXe"), new("S02-F4D-KhoiDong"), new("S03-F4D-TienLuiLai"), new("S04-F4D-DungDoTatMay")]),
        new("EX02-F4D-DollyULD", "Kéo dolly có ULD đến xe nâng hàng và quay về", "Nối dolly, kéo trên đường công vụ tới xe nâng ULD, quay về và lùi dolly vào ô.", TimeOfDay.Day, 40,
            [new("S09-F4D-NoiThaoRoMooc"), new("S10-F4D-KeoDuongCongVu"), new("S05-F4D-DollyXeNangULD"), new("S10-F4D-KeoDuongCongVu"),
             new("S08-F4D-LuiDollyVaoO", Fault: "OBSTACLE")]),
        new("EX03-F4D-BangChuyenMua", "Băng chuyền hành lý trong mưa", "Đưa xe hàng tới băng chuyền trong mưa to, xử lý mất phanh khi đang tiếp cận.", TimeOfDay.Day, 12,
            [new("S06-F4D-XeHangBangChuyen", RainHeavy, Fault: "BRAKE_FAILURE")]),
        new("EX04-F4D-GPUDemSuongMu", "Rơ-moóc GPU ban đêm, chuyển sương mù", "Đưa rơ-moóc GPU tới tàu bay ban đêm, sương mù xuống giữa chừng, dừng theo hiệu lệnh.", TimeOfDay.Night, 15,
            [new("S07-F4D-RoMoocGPU", Clear, FogHeavy, 60, "GROUND_CONTROL_STOP")]),
        new("EX05-F4D-CaDemULD", "Ca đêm: từ kiểm tra xe đến xe nâng ULD", "Ca đêm từ kiểm tra xe, khởi động, nối dolly tới lùi tiếp cận xe nâng ULD.", TimeOfDay.Night, 45,
            [new("S01-F4D-KiemTraXe"), new("S02-F4D-KhoiDong"), new("S09-F4D-NoiThaoRoMooc"), new("S10-F4D-KeoDuongCongVu", Fault: "WARNING_LIGHT"),
             new("S05-F4D-DollyXeNangULD")]),
        new("EX01-F16D-LamQuenXe", "Làm quen xe F16D", "Kiểm tra xe và cần kéo, khởi động, chạy tiến lùi và đỗ xe tắt máy F16D.", TimeOfDay.Day, 30,
            [new("S01-F16D-KiemTraXeVaCan"), new("S02-F16D-KhoiDong"), new("S03-F16D-TienLuiCheDoLai"), new("S04-F16D-DungDoTatMay")]),
        new("EX02-F16D-NoiCanTauBay", "Từ bãi đỗ đến khi nối cần với tàu bay", "Từ kiểm tra xe tới lắp cần, chạy kèm cần đến tàu bay trong sương nhẹ và nối cần.", TimeOfDay.Day, 40,
            [new("S01-F16D-KiemTraXeVaCan"), new("S02-F16D-KhoiDong"), new("S09-F16D-LapThaoCan"), new("S05-F16D-ChayKemCan", FogLight),
             new("S06-F16D-TiepCanNoiCan", FogLight, Fault: "TOWBAR_DISCONNECTED")]),
        new("EX03-F16D-PushbackHoanChinh", "Pushback hoàn chỉnh", "Nối cần, đẩy lùi A320 theo PB-01, tháo cần, chạy về và đỗ xe tắt máy.", TimeOfDay.Day, 40,
            [new("S06-F16D-TiepCanNoiCan"), new("S07-F16D-PushbackA320", Fault: "SHEAR_PIN_SHEARED"), new("S09-F16D-LapThaoCan"),
             new("S05-F16D-ChayKemCan"), new("S04-F16D-DungDoTatMay")]),
        new("EX04-F16D-PushbackDem", "Pushback ban đêm", "Nối cần và đẩy lùi A320 ban đêm, xử lý mất liên lạc tai nghe.", TimeOfDay.Night, 20,
            [new("S06-F16D-TiepCanNoiCan"), new("S07-F16D-PushbackA320", Fault: "HEADSET_LOST")]),
        new("EX05-F16D-KeoTienSuongMu", "Kéo tiến tàu bay trong sương mù", "Nối cần và kéo tiến A320 tới vị trí mới trong sương mù dày, xử lý vật cản trên tuyến.", TimeOfDay.Day, 20,
            [new("S06-F16D-TiepCanNoiCan", FogHeavy), new("S08-F16D-KeoTienA320", FogHeavy, Fault: "OBSTACLE")]),
    ];

    public async Task SeedAsync(CancellationToken ct = default)
    {
        var owner = await SystemOwnerAsync(ct);
        var scenarios = new Dictionary<string, ScenarioDto>();
        foreach (var s in await catalog.ListScenariosAsync(new ListScenariosRequest(), ct))
            scenarios[s.Code] = await catalog.GetScenarioAsync(s.Id, ct);

        var created = 0;
        foreach (var sc in scenarios.Values.OrderBy(s => s.Code, StringComparer.Ordinal))
        {
            var input = new ExerciseVersionInput(
                $"Học: {sc.Name} ({sc.VehicleCode})", sc.Description, Procedure(sc), TimeOfDay.Day, 120, MaxSpeed([sc]), 80,
                [Stage(1, sc, Clear, null, 60, null)], null);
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
            var stages = p.Stages.Select((s, i) => Stage(i + 1, resolved[i], s.Weather ?? Clear, s.ChangeTo, s.ChangeAtSec, s.Fault)).ToList();
            var input = new ExerciseVersionInput(p.Name, p.Objective, string.Join("; ", resolved.Select(Procedure).Distinct()), p.Time,
                p.TimeLimitMin, MaxSpeed(resolved), 80, stages, null);
            if (await CreateAsync(owner, p.Code, ExercisePurpose.Practice, input, ct)) created++;
        }
        if (created > 0) logger.LogInformation("Seed nội dung: đã tạo {Count} bài định sẵn (LEARN + PRACTICE)", created);
    }

    /// <summary>Tạo → nộp (Training Manager: READY ngay) → đăng, rồi gắn mã, mục đích, cờ định sẵn. false khi mã đã có.</summary>
    private async Task<bool> CreateAsync(User owner, string code, ExercisePurpose purpose, ExerciseVersionInput input, CancellationToken ct)
    {
        if ((await exercises.CodesWithPrefixAsync(code, ct)).Contains(code, StringComparer.Ordinal)) return false;
        try
        {
            var detail = await exerciseService.CreateAsync(owner.Id, input, ct);
            var versionId = detail.LatestVersion.Id;
            await exerciseService.SubmitAsync(owner.Id, versionId, new SubmitRequest("Bài định sẵn (seed)"), ct);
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

    private static ExerciseStageDto Stage(int number, ScenarioDto sc, Guid weather, Guid? changeTo, int changeAtSec, string? fault)
    {
        var option = fault is null ? null : sc.FaultOptions.FirstOrDefault(o => o.FaultCode == fault);
        var speed = StageSpeed(sc);
        return new ExerciseStageDto(
            number, sc.Id, sc.StartPointCodes.FirstOrDefault(), null, null,
            sc.RouteCodes.FirstOrDefault() ?? "CHECK-COURSE", null,
            [.. sc.Steps.Select(s => s.Order)],
            option is null ? null : new StageFaultDto(option.FaultCode, option.DefaultTrigger),
            weather,
            changeTo is { } preset ? new WeatherChangeDto(preset, new TriggerDto(TriggerKind.TimeSinceStageStart, changeAtSec)) : null,
            Rules(sc, speed),
            [
                new CompletionConditionDto(CompletionType.StepSequence, null, null, null, "Chưa làm đủ các bước theo đúng thứ tự."),
                new CompletionConditionDto(CompletionType.SafetyCondition, null, null, "PARKING_BRAKE_ON", "Chưa dừng hẳn và gài phanh tay khi kết thúc."),
            ]);
    }

    /// <summary>Quy tắc chấm chung của bài định sẵn — mức trừ trong khoảng score_rules (BR-24); va chạm tàu bay / người luôn CRITICAL (BR-16).</summary>
    private static List<EvaluationRuleDto> Rules(ScenarioDto sc, decimal speed)
    {
        var source = Procedure(sc);
        return
        [
            new(RuleKind.Mistake, "COLLISION_CRITICAL", "AIRCRAFT_OR_PERSON_COLLISION", DetectionMethod.Contact, null, null, null, null,
                Severity.Critical, 100, "Va chạm với tàu bay hoặc người — bài kết thúc.", "SRS BR-16"),
            new(RuleKind.Mistake, "COLLISION", "OBSTACLE_COLLISION", DetectionMethod.Contact, null, null, null, null,
                Severity.Major, 20, "Va chạm với vật cản hoặc thiết bị.", source),
            new(RuleKind.Mistake, "OVERSPEED", "SPEED_ABOVE_LIMIT", DetectionMethod.Threshold, speed, 2, null, null,
                Severity.Major, 10, $"Vượt quá giới hạn {speed:0.#} km/h.", source),
            new(RuleKind.Mistake, "STEP_MISSING", "STEP_SKIPPED", DetectionMethod.Step, null, null, null, null,
                Severity.Major, 10, "Bỏ sót bước bắt buộc.", source),
            new(RuleKind.Mistake, "STEP_ORDER", "STEP_OUT_OF_ORDER", DetectionMethod.Step, null, null, null, null,
                Severity.Minor, 5, "Làm sai thứ tự các bước.", source),
        ];
    }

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

    /// <summary>Chủ của bài định sẵn: Training Manager hệ thống, tắt (không đăng nhập được), mật khẩu ngẫu nhiên không ai biết.</summary>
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
