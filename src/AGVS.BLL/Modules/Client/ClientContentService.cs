using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Classes;
using AGVS.BLL.Modules.Classes.Dtos;
using AGVS.BLL.Modules.Exercises;
using AGVS.BLL.Modules.Exercises.Dtos;
using AGVS.BLL.Modules.Results;
using AGVS.BLL.Modules.Sessions.Dtos;
using AGVS.BLL.Modules.Settings;
using AGVS.BLL.Modules.Settings.Dtos;
using AGVS.BLL.Modules.Vehicles;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Modules.Client;

// Schema ClientContentPackage, ClientExercise, ClientExerciseDelivery của docs/api/openapi.yaml (Table 8 #6, #7). Chỉ dùng danh sách, không dùng map,
// để Unity (JsonUtility) đọc thẳng.

public sealed record ClientContentPackageDto(
    string ContentVersion, DateTimeOffset GeneratedAt, IReadOnlyList<VehicleDetailDto> Vehicles, IReadOnlyList<VehicleDetailDto> Equipment, IReadOnlyList<ApronMapDto> Maps,
    IReadOnlyList<SyllabusDto> Syllabi, IReadOnlyList<ScenarioDto> Scenarios, IReadOnlyList<WeatherPresetDto> WeatherPresets,
    ScoringSettingsDto Scoring, SpeedLimitSettingsDto SpeedLimits, IReadOnlyList<FaultDefinitionDto> Faults)
{
    /// <summary>contract.54: phương tiện tự thêm trên Portal. Danh sách riêng nên bản Unity chưa biết phần này vẫn chạy như cũ.</summary>
    public IReadOnlyList<ClientCustomVehicleDto> CustomVehicles { get; init; } = [];
}

/// <summary>Package = null nghĩa là bản client đã lưu còn mới (HTTP 304).</summary>
public sealed record ClientContentResult(string ContentVersion, ClientContentPackageDto? Package);

public sealed record ClientExerciseDto(
    Guid ExerciseId, string ExerciseName, Guid? AssignmentId, string? ClassName, DateTimeOffset? DueAt, ExerciseVersionDto Version, EnrollmentInfoDto Enrollment)
{
    /// <summary>Chỉ bài chạy thử (contract.33): vấn đề BR-23 còn thiếu; rỗng = chạy thử được, có thì Unity làm mờ, không cho bắt đầu.</summary>
    public IReadOnlyList<string>? TestRunIssues { get; init; }

    /// <summary>Chỉ bài giao (contract.34): số lượt tối đa (null = không giới hạn); số lượt đã làm là enrollment.attemptCount.</summary>
    public int? MaxAttempts { get; init; }

    /// <summary>Chỉ bài giao (contract.34): cách lấy điểm khi làm nhiều lượt.</summary>
    public ScoringMethod? ScoringMethod { get; init; }

    /// <summary>Chỉ bài giao (contract.34): quá hạn còn cho làm (lượt ghi trễ) không.</summary>
    public bool? AllowLate { get; init; }

    /// <summary>Họ tên người soạn bài (contract.38, Duy 06/12): Unity ghi ở mục Bài chờ duyệt / Bài đang soạn.</summary>
    public string? OwnerName { get; init; }

    /// <summary>Ngày tạo bài (contract.47, Duy 09/12): Unity sắp danh sách bài theo ngày.</summary>
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>Lần sửa / nộp / duyệt gần nhất của bài (contract.47).</summary>
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>Chỉ bài giao (contract.47): lúc lớp giao bài.</summary>
    public DateTimeOffset? AssignedAt { get; init; }

    /// <summary>Chỉ bài giao (contract.53): khoá học của lớp — Unity nhóm Bài được giao theo khoá → lớp.</summary>
    public string? CourseName { get; init; }
}

public sealed record ClientExerciseDeliveryDto(
    IReadOnlyList<ClientExerciseDto> Learn, IReadOnlyList<ClientExerciseDto> Predefined, IReadOnlyList<ClientExerciseDto> Assigned,
    IReadOnlyList<ClientExerciseDto> Demo, IReadOnlyList<ClientExerciseDto> TestRun)
{
    /// <summary>Chỉ Training Manager (Duy 04/12): bài đang chờ duyệt (PENDING) của mọi tác giả, chạy thử TEST_RUN trước khi duyệt.</summary>
    public IReadOnlyList<ClientExerciseDto> Review { get; init; } = [];
}

/// <summary>Gói nội dung đồng bộ cho Simulation Client khi khởi động (SRS 3.12.1, 3.1.3; BR-11, BR-30).</summary>
public interface IClientContentService
{
    /// <summary>Gói nội dung; <paramref name="ifNoneMatch"/> khớp mã phiên bản hiện tại thì không trả gói (304).</summary>
    Task<ClientContentResult> GetContentAsync(string? ifNoneMatch, CancellationToken ct = default);
    Task<ClientExerciseDeliveryDto> GetExercisesAsync(Guid userId, CancellationToken ct = default);
}

public sealed class ClientContentService(
    ICatalogService catalog,
    IVehicleAuthoringService authoring,
    ISettingsService settings,
    IExerciseRepository exercises,
    ISessionRepository sessions,
    IAssignmentService assignments,
    IUserRepository users,
    TimeProvider clock) : IClientContentService
{
    private static readonly JsonSerializerOptions HashJson = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    // ───────────────────────────── gói nội dung (Table 8 #6)

    public async Task<ClientContentResult> GetContentAsync(string? ifNoneMatch, CancellationToken ct = default)
    {
        // Học viên chỉ thấy xe ACTIVE và kịch bản ACTIVE của xe ACTIVE (SRS 3.4.1, 3.4.3). Thiết bị kéo đẩy (Towbar, Dolly) đi riêng ở
        // equipment để vehicles giữ đúng hợp đồng cũ (chỉ xe lái được). Duy 28/11: Unity phủ chữ bộ phận / thông số Portal sửa lên danh mục
        // có sẵn trong bản build (khớp theo highlight key), nên gói có cả bộ phận RETIRED kèm status để Unity ẩn đi.
        var vehicles = new List<VehicleDetailDto>();
        var equipment = new List<VehicleDetailDto>();
        foreach (var v in (await catalog.ListVehiclesAsync(VehicleStatus.Active, ct)).Where(v => v.ModelSource == ModelSource.BuiltIn).OrderBy(v => v.Code, StringComparer.Ordinal))
            (v.Category.IsDrivable() ? vehicles : equipment).Add(await catalog.GetVehicleAsync(v.Id, ct));
        var custom = await authoring.ListForClientAsync(ct);
        var vehicleIds = vehicles.Select(v => v.Id).ToHashSet();

        var scenarios = new List<ScenarioDto>();
        foreach (var s in await catalog.ListScenariosAsync(new ListScenariosRequest(Status: CatalogStatus.Active), ct))
            if (vehicleIds.Contains(s.VehicleId)) scenarios.Add(await catalog.GetScenarioAsync(s.Id, ct));

        var maps = await catalog.ListMapsAsync(ct);
        var syllabi = await catalog.ListSyllabiAsync(ct);
        var presets = await settings.ListPresetsAsync(CatalogStatus.Active, ct);
        var scoring = await settings.GetScoringAsync(ct);
        var speed = await settings.GetSpeedLimitsAsync(ct);
        var faults = await settings.ListFaultsAsync(ct);

        // Mã phiên bản = hash nội dung (không gồm thời điểm tạo): chỉ đổi khi dữ liệu đổi nên client chỉ tải lại khi cần
        var json = JsonSerializer.SerializeToUtf8Bytes(new object[] { vehicles, equipment, maps, syllabi, scenarios, presets, scoring, speed, faults, custom }, HashJson);
        var version = "c-" + Convert.ToHexStringLower(SHA256.HashData(json))[..16];
        if (Matches(ifNoneMatch, version)) return new ClientContentResult(version, null);

        return new ClientContentResult(version, new ClientContentPackageDto(
            version, clock.GetUtcNow(), vehicles, equipment, maps, syllabi, scenarios, presets, scoring, speed, faults)
        {
            CustomVehicles = custom,
        });
    }

    /// <summary>If-None-Match có thể là mã trần (Unity lưu contentVersion), ETag có ngoặc kép, ETag yếu W/"…" hoặc danh sách; "*" khớp mọi bản.</summary>
    private static bool Matches(string? header, string version)
    {
        if (string.IsNullOrWhiteSpace(header)) return false;
        return header.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Any(tag =>
        {
            if (tag == "*") return true;
            if (tag.StartsWith("W/", StringComparison.OrdinalIgnoreCase)) tag = tag[2..];
            return string.Equals(tag.Trim('"'), version, StringComparison.Ordinal);
        });
    }

    // ───────────────────────────── bài của người dùng (Table 8 #7)

    public async Task<ClientExerciseDeliveryDto> GetExercisesAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw new AppException(ErrorCodes.AuthRequired, "Phiên đăng nhập không hợp lệ", AppErrorKind.Unauthorized);

        // Bài chỉ giao cho client khi mọi kịch bản của nó còn trong gói nội dung (xe và kịch bản ACTIVE)
        var activeVehicles = (await catalog.ListVehiclesAsync(VehicleStatus.Active, ct)).Select(v => v.Id).ToHashSet();
        var scenarioIds = (await catalog.ListScenariosAsync(new ListScenariosRequest(Status: CatalogStatus.Active), ct))
            .Where(s => activeVehicles.Contains(s.VehicleId)).Select(s => s.Id).ToHashSet();
        var all = (await exercises.ListForClientAsync(ct)).Where(e => e.Status == ExerciseStatus.Active && e.Versions.Count > 0).ToList();
        var enrollments = (await sessions.ListEnrollmentsAsync(userId, ct)).ToDictionary(e => (e.VersionId, e.EnrollmentType));

        bool Visible(ExerciseVersion v) => v.Stages.Count > 0 && v.Stages.All(s => scenarioIds.Contains(s.ScenarioId));
        EnrollmentInfoDto Info(ExerciseVersion v, EnrollmentType type) =>
            enrollments.TryGetValue((v.Id, type), out var e)
                ? new EnrollmentInfoDto(e.Id, e.EnrollmentType, e.Status, e.AttemptCount, e.BestScore, e.PassedAt, e.Late, e.LastAttemptAt)
                : new EnrollmentInfoDto(null, type, EnrollmentStatus.NotStarted, 0, null, null, false, null);
        ClientExerciseDto Make(Exercise ex, ExerciseVersion v, EnrollmentType type, TraineeAssignmentDto? assignment = null) =>
            new(ex.Id, ex.Name, assignment?.AssignmentId, assignment?.ClassName, assignment?.DueAt, ExerciseService.ToVersionDto(v),
                assignment?.Attempts is { } s ? AssignedInfo(v, s) : Info(v, type))
            { OwnerName = ex.Owner?.FullName, CreatedAt = ex.CreatedAt, UpdatedAt = ex.UpdatedAt, AssignedAt = assignment?.AssignedAt, CourseName = assignment?.CourseName };
        // Bài giao: số liệu chỉ tính lượt từ lúc giao (enrollment ASSIGNED dùng chung giữa các lớp)
        EnrollmentInfoDto AssignedInfo(ExerciseVersion v, AttemptStats s)
        {
            var e = enrollments.GetValueOrDefault((v.Id, EnrollmentType.Assigned));
            return new(e?.Id, EnrollmentType.Assigned, s.Status, s.Count, s.BestScore, s.Status == EnrollmentStatus.Passed ? e?.PassedAt : null, s.Late, s.LastAttemptAt);
        }
        static ExerciseVersion? LatestPublished(Exercise e) =>
            e.Versions.Where(v => v.Status == VersionStatus.Published).MaxBy(v => v.VersionNumber);
        static IReadOnlyList<ClientExerciseDto> Sorted(IEnumerable<ClientExerciseDto> list) =>
            [.. list.OrderBy(e => e.ExerciseName, StringComparer.OrdinalIgnoreCase).ThenBy(e => e.Version.VersionNumber)];

        // 19 bài học (mỗi kịch bản một bài) cho mọi vai trò
        var learn = Sorted(all.Where(e => e.Purpose == ExercisePurpose.Learn).Select(e => (e, v: LatestPublished(e)))
            .Where(x => x.v is not null && Visible(x.v)).Select(x => Make(x.e, x.v!, EnrollmentType.Learn)));

        IReadOnlyList<ClientExerciseDto> predefined = [], assigned = [], demo = [], testRun = [], review = [];
        if (user.Role == UserRole.Trainee)
        {
            // Thư viện luyện tập: bài định sẵn + bài PUBLISHED của giảng viên, không cần vào lớp (UC-49)
            predefined = Sorted(all.Where(e => e.Purpose != ExercisePurpose.Learn).Select(e => (e, v: LatestPublished(e)))
                .Where(x => x.v is not null && Visible(x.v)).Select(x => Make(x.e, x.v!, EnrollmentType.Practice)));

            // Bài giao còn mở của các lớp mình là thành viên, đúng phiên bản đã giao (BR-11, BR-26)
            var versions = all.SelectMany(e => e.Versions.Select(v => (Exercise: e, Version: v))).ToDictionary(x => x.Version.Id);
            assigned = Sorted((await assignments.ListForTraineeAsync(userId, ct))
                .Where(a => versions.TryGetValue(a.ExerciseVersionId, out var x) && Visible(x.Version))
                .Select(a => Make(versions[a.ExerciseVersionId].Exercise, versions[a.ExerciseVersionId].Version, EnrollmentType.Assigned, a)
                    with
                { MaxAttempts = a.MaxAttempts, ScoringMethod = a.ScoringMethod, AllowLate = a.AllowLate }));
        }
        else if (user.Role is UserRole.Instructor or UserRole.TrainingManager)
        {
            // Trình diễn bài READY hoặc PUBLISHED, chạy thử bản của chính mình (BR-30).
            // Duy 06/12: giảng viên chỉ thấy bài của mình và bài đã đăng; Training Manager thấy mọi bài đã duyệt
            demo = Sorted(all.Where(e => e.Purpose != ExercisePurpose.Learn).Select(e => (e, v: ExerciseService.CurrentApproved(e)))
                .Where(x => x.v is not null && Visible(x.v)
                    && (user.Role == UserRole.TrainingManager || x.e.OwnerId == userId || x.v.Status == VersionStatus.Published)).Select(x => Make(x.e, x.v!, EnrollmentType.Demo)));
            testRun = Sorted(all.Where(e => e.OwnerId == userId && e.Purpose != ExercisePurpose.Learn)
                .Select(e => (e, v: e.Versions.MaxBy(v => v.VersionNumber)!))
                .Where(x => x.v.Status is VersionStatus.Draft or VersionStatus.Returned or VersionStatus.Ready && Visible(x.v))
                .Select(x => Make(x.e, x.v, EnrollmentType.TestRun) with { TestRunIssues = ExerciseService.CompletenessMessages(x.v) }));
            // Duy 04/12: Training Manager chạy thử bài đang chờ duyệt trước khi quyết định (BR-30 cho phép mọi trạng thái trừ RETIRED);
            // Duy 06/12: trừ bài của chính mình — bài mình soạn phải chờ Training Manager khác duyệt
            if (user.Role == UserRole.TrainingManager)
                review = Sorted(all.Where(e => e.Purpose != ExercisePurpose.Learn && e.OwnerId != userId)
                    .Select(e => (e, v: e.Versions.MaxBy(v => v.VersionNumber)!))
                    .Where(x => x.v.Status == VersionStatus.Pending && Visible(x.v))
                    .Select(x => Make(x.e, x.v, EnrollmentType.TestRun) with { TestRunIssues = ExerciseService.CompletenessMessages(x.v) }));
        }
        return new ClientExerciseDeliveryDto(learn, predefined, assigned, demo, testRun) { Review = review };
    }
}
