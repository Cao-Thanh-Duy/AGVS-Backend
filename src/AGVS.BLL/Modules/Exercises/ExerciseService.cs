using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Exercises.Dtos;
using AGVS.BLL.Modules.Results;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;
using AGVS.DAL.Repositories;

using FluentValidation;

using Severity = AGVS.DAL.Entities.Severity;

namespace AGVS.BLL.Modules.Exercises;

/// <summary>
/// Soạn bài nhiều stage (SRS 3.6.1, 3.6.2) và vòng đời Exercise Version (3.6.3, 3.6.4; SDD §6.1): DRAFT → PENDING (Training
/// Manager nộp → READY ngay) → READY / RETURNED; READY ⇄ PUBLISHED; READY hoặc PUBLISHED → RETIRED.
/// </summary>
public interface IExerciseService
{
    Task<ExercisePageDto> ListAsync(Guid actorId, ListExercisesRequest request, CancellationToken ct = default);
    Task<ExerciseDetailDto> GetAsync(Guid actorId, Guid exerciseId, CancellationToken ct = default);
    Task<ExerciseDetailDto> CreateAsync(Guid actorId, ExerciseVersionInput input, CancellationToken ct = default);
    Task<ExerciseVersionDto> SaveDraftAsync(Guid actorId, Guid exerciseId, ExerciseVersionInput input, CancellationToken ct = default);
    Task<ExerciseDetailDto> DuplicateAsync(Guid actorId, Guid exerciseId, DuplicateExerciseRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid actorId, Guid exerciseId, CancellationToken ct = default);
    Task<IReadOnlyList<ExerciseVersionSummaryDto>> ListVersionsAsync(Guid actorId, Guid exerciseId, CancellationToken ct = default);
    Task<ExerciseVersionDto> GetVersionAsync(Guid actorId, Guid versionId, CancellationToken ct = default);
    Task<ExerciseValidationResultDto> ValidateAsync(Guid actorId, Guid versionId, CancellationToken ct = default);
    Task<ExerciseVersionSummaryDto> SubmitAsync(Guid actorId, Guid versionId, SubmitRequest request, CancellationToken ct = default);
    Task<ExerciseVersionSummaryDto> ReviewAsync(Guid actorId, Guid versionId, ReviewDecisionRequest request, CancellationToken ct = default);
    Task<ExerciseVersionSummaryDto> PublishAsync(Guid actorId, Guid versionId, CancellationToken ct = default);
    Task<ExerciseVersionSummaryDto> WithdrawAsync(Guid actorId, Guid versionId, CancellationToken ct = default);
    Task<ExerciseVersionSummaryDto> RetireAsync(Guid actorId, Guid versionId, RetireRequest request, CancellationToken ct = default);
    Task<ExerciseVersionPageDto> ListPendingAsync(Guid actorId, int page, int pageSize, bool newestFirst = false, string? search = null, Guid? vehicleId = null, CancellationToken ct = default);

    /// <summary>
    /// Chỉ seed nội dung định sẵn gọi (không có endpoint): duyệt phiên bản PENDING của bài định sẵn do tài khoản hệ thống soạn,
    /// vì không có Training Manager thứ hai lúc khởi tạo CSDL. Bài soạn trên Portal vẫn cần Training Manager khác duyệt.
    /// </summary>
    Task<ExerciseVersionSummaryDto> ApproveSeedAsync(Guid ownerId, Guid versionId, CancellationToken ct = default);
}

public sealed class ExerciseService(
    IExerciseRepository exercises,
    ICatalogRepository catalog,
    ISettingsRepository settings,
    IUserRepository users,
    IUnitOfWork uow,
    IAuditTrail audit,
    IValidator<ExerciseVersionInput> inputValidator,
    TimeProvider clock) : IExerciseService
{
    /// <summary>Va chạm tàu bay / người: luôn CRITICAL và không tắt được (BR-16).</summary>
    public const string CriticalCollisionKey = "COLLISION_CRITICAL";
    private const string CustomCodePrefix = "EX-";
    private const int CodeAttempts = 5;
    private static readonly string[] SettingKeys = ["PASS_THRESHOLD", "TIME_LIMIT_MIN", "OVERSPEED_TOLERANCE_SEC", .. ProficiencyRules.Keys];

    // jsonb của stage (trigger, điều kiện hoàn thành) lưu cùng dạng hợp đồng để Unity đọc thẳng
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper) },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    // ───────────────────────────── đọc

    public async Task<ExercisePageDto> ListAsync(Guid actorId, ListExercisesRequest request, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        // Duy 27/11: bài dùng kịch bản theo bản giáo trình không còn mới nhất (đã có bản mới cùng mã) → nhãn "Theo giáo trình cũ"
        var syllabi = await catalog.ListSyllabiAsync(ct);
        var latest = syllabi.GroupBy(s => s.Code).Select(g => g.MaxBy(s => (s.Issue.PadLeft(4, '0'), s.Revision.PadLeft(4, '0')))!.Id).ToHashSet();
        var rows = (await exercises.ListWithVersionsAsync(ct))
            .Where(e => CanView(actor, e))
            .Select(e => (Exercise: e, Version: VisibleLatest(actor, e)))
            .Where(x => x.Version is not null)
            .Select(x => ToExerciseSummary(x.Exercise, x.Version!) with
            {
                OutdatedSyllabus = x.Version!.Stages.Any(s => s.Scenario is not null && !latest.Contains(s.Scenario.SyllabusId)),
            })
            .ToList();

        IEnumerable<ExerciseSummaryDto> q = rows;
        if (!string.IsNullOrWhiteSpace(request.Q))
            q = q.Where(e => e.Name.Contains(request.Q.Trim(), StringComparison.OrdinalIgnoreCase) || e.Code.Contains(request.Q.Trim(), StringComparison.OrdinalIgnoreCase));
        if (request.VehicleId is { } vehicleId)
        {
            var code = (await catalog.ListVehiclesAsync(null, ct)).FirstOrDefault(v => v.Id == vehicleId)?.Code;
            q = q.Where(e => e.VehicleCode == code);
        }
        if (request.Status is { } status) q = q.Where(e => e.Status == status);
        if (request.Mine == true) q = q.Where(e => e.OwnerUsername == actor.Username);
        if (request.Predefined is { } predefined) q = q.Where(e => e.IsPredefined == predefined);
        if (request.Purpose is { } purpose) q = q.Where(e => e.Purpose == purpose);

        var desc = request.Sort?.StartsWith('-') ?? true;
        var field = (request.Sort ?? "-updatedAt").TrimStart('-').ToLowerInvariant();
        List<ExerciseSummaryDto> list;
        if (field == "code")
        {
            // mã bài theo thứ tự Unity (bài học S0n → định sẵn EXnn → tự soạn EX-nnnn, F4D trước F16D, theo số) — Duy 01/12
            var ordered = desc ? q.OrderByDescending(e => e.Code, ExerciseCodeOrder.Comparer) : q.OrderBy(e => e.Code, ExerciseCodeOrder.Comparer);
            list = ordered.ThenBy(e => e.Id).ToList();
        }
        else
        {
            Func<ExerciseSummaryDto, object> key = field switch
            {
                "name" => e => e.Name,
                _ => e => e.UpdatedAt,
            };
            list = (desc ? q.OrderByDescending(key) : q.OrderBy(key)).ThenBy(e => e.Id).ToList();
        }
        var page = Math.Max(1, request.Page);
        var size = Math.Clamp(request.PageSize, 1, 100);
        return new ExercisePageDto([.. list.Skip((page - 1) * size).Take(size)], list.Count, page, size);
    }

    public async Task<ExerciseDetailDto> GetAsync(Guid actorId, Guid exerciseId, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var exercise = await LoadExercise(exerciseId, ct);
        if (!CanView(actor, exercise)) throw Forbidden("Bạn chỉ xem được bài của mình và bài đã duyệt");
        return ToDetail(actor, exercise);
    }

    public async Task<IReadOnlyList<ExerciseVersionSummaryDto>> ListVersionsAsync(Guid actorId, Guid exerciseId, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var exercise = await LoadExercise(exerciseId, ct);
        if (!CanView(actor, exercise)) throw Forbidden("Bạn chỉ xem được bài của mình và bài đã duyệt");
        return [.. exercise.Versions.Where(v => CanViewVersion(actor, v))
            .OrderByDescending(v => v.VersionNumber).Select(v => ToSummary(exercise, v))];
    }

    public async Task<ExerciseVersionDto> GetVersionAsync(Guid actorId, Guid versionId, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var version = await LoadVersion(versionId, ct);
        EnsureCanViewVersion(actor, version);
        return ToVersionDto(version);
    }

    public async Task<ExerciseVersionPageDto> ListPendingAsync(Guid actorId, int page, int pageSize, bool newestFirst = false, string? search = null, Guid? vehicleId = null, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        // Duy 06/12: không tự duyệt bài mình — hàng chờ chỉ có bài của tác giả khác
        var (items, total) = await exercises.ListPendingAsync(page, pageSize, actorId, newestFirst, search, vehicleId, ct);
        return new ExerciseVersionPageDto([.. items.Select(v => ToSummary(v.Exercise, v))], total, page, pageSize);
    }

    // ───────────────────────────── soạn bài (3.6.1, 3.6.2)

    public async Task<ExerciseDetailDto> CreateAsync(Guid actorId, ExerciseVersionInput input, CancellationToken ct = default)
    {
        await inputValidator.EnsureValidAsync(input, ct);
        var actor = await LoadActor(actorId, ct);
        var name = input.Name.Trim();
        await EnsureNameFree(name, null, ct);
        var now = clock.GetUtcNow();

        var exercise = new Exercise
        {
            Id = Guid.CreateVersion7(),
            OwnerId = actor.Id,
            Owner = actor,
            Code = await NextCode(ct),
            Name = name,
            Purpose = ExercisePurpose.Custom,
            CreatedAt = now,
            UpdatedAt = now,
        };
        var version = NewVersion(exercise, 1, now);
        await Apply(version, input, ct);
        exercise.Versions.Add(version);
        exercises.Add(exercise);
        audit.Record(actor, AuditActions.ExerciseSaved, "EXERCISE", exercise.Id.ToString(), new { exercise.Code, exercise.Name, version.VersionNumber });
        await SaveNew(exercise, ct);
        return ToDetail(actor, exercise);
    }

    public async Task<ExerciseVersionDto> SaveDraftAsync(Guid actorId, Guid exerciseId, ExerciseVersionInput input, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var exercise = await LoadExercise(exerciseId, ct);
        EnsureCanEdit(actor, exercise);
        await inputValidator.EnsureValidAsync(input, ct);
        var name = input.Name.Trim();
        await EnsureNameFree(name, exercise.Id, ct);

        var latest = Latest(exercise);
        var now = clock.GetUtcNow();
        ExerciseVersion target;
        switch (latest.Status)
        {
            case VersionStatus.Pending:
                // BR-19: bản PENDING không sửa được tới khi có quyết định
                throw InvalidState("Phiên bản đang chờ duyệt, không sửa được");
            case VersionStatus.Draft:
                if (string.IsNullOrWhiteSpace(input.RowVersion))
                    throw new AppException(ErrorCodes.ValidationFailed, "Thiếu rowVersion") { Details = [new ErrorDetail("rowVersion", "Bắt buộc khi lưu đè bản nháp")] };
                if (!string.Equals(RowVersionOf(latest), input.RowVersion.Trim(), StringComparison.Ordinal)) throw Concurrent();
                exercises.RemoveStages(latest);
                target = latest;
                await Apply(target, input, ct);
                foreach (var stage in target.Stages) exercises.Add(stage);
                break;
            default:
                // BR-20: sửa bài RETURNED / READY / PUBLISHED tạo phiên bản DRAFT kế tiếp (MSG-53); bản đã duyệt giữ nguyên
                target = NewVersion(exercise, (short)(exercise.Versions.Max(v => v.VersionNumber) + 1), now);
                await Apply(target, input, ct);
                exercise.Versions.Add(target);
                exercises.Add(target);
                break;
        }
        exercise.Name = name;
        exercise.UpdatedAt = now;
        audit.Record(actor, AuditActions.ExerciseSaved, "EXERCISE", exercise.Id.ToString(), new { exercise.Code, exercise.Name, target.VersionNumber });
        await Save(ct);
        return ToVersionDto(target);
    }

    /// <summary>
    /// Duy 28/11: tác giả xoá được bài nháp của chính mình (mọi phiên bản DRAFT hoặc RETURNED). Duy 09/12: thêm bài Sẵn sàng giao
    /// (READY) của chính mình khi chưa giao lớp nào và chưa có học viên học / luyện — chưa có kết quả học viên để giữ. Lượt chạy thử
    /// của bài xoá theo. Bài đang chờ duyệt, đã đăng, ngừng dùng hoặc đã giao lớp thì không xoá (dùng Ngừng dùng, giữ lịch sử).
    /// </summary>
    public async Task DeleteAsync(Guid actorId, Guid exerciseId, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var exercise = await LoadExercise(exerciseId, ct);
        if (exercise.IsPredefined) throw Forbidden("Bài định sẵn không xoá được (BR-39)");
        if (exercise.OwnerId != actor.Id) throw Forbidden("Chỉ tác giả xoá được bài của mình");
        if (exercise.Versions.Any(v => v.Status is not (VersionStatus.Draft or VersionStatus.Returned or VersionStatus.Ready)))
            throw InvalidState("Chỉ xoá được bài nháp, bị trả lại hoặc sẵn sàng giao; bài đang chờ duyệt, đã đăng hay ngừng dùng thì không xoá được");
        if (exercise.Versions.Any(v => v.Status == VersionStatus.Ready)
            && await exercises.InUseAsync([.. exercise.Versions.Select(v => v.Id)], ct))
            throw InvalidState("Bài đã giao cho lớp hoặc có học viên làm nên không xoá được; hãy dùng Ngừng dùng để giữ kết quả học viên");
        audit.Record(actor, AuditActions.ExerciseDeleted, "EXERCISE", exercise.Id.ToString(), new { exercise.Code, exercise.Name });
        await exercises.RemoveAsync(exercise, ct);
        await Save(ct);
    }

    public async Task<ExerciseDetailDto> DuplicateAsync(Guid actorId, Guid exerciseId, DuplicateExerciseRequest request, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var source = await LoadExercise(exerciseId, ct);
        if (!CanView(actor, source)) throw Forbidden("Bạn chỉ xem được bài của mình và bài đã duyệt");
        var approved = CurrentApproved(source) ?? throw InvalidState("Chỉ nhân bản được bài READY hoặc PUBLISHED");
        var name = (request.Name ?? "").Trim();
        if (name.Length is < 3 or > 120)
            throw new AppException(ErrorCodes.ValidationFailed, "Tên bài từ 3 đến 120 ký tự") { Details = [new ErrorDetail("name", "Tên bài từ 3 đến 120 ký tự")] };
        await EnsureNameFree(name, null, ct);
        var now = clock.GetUtcNow();

        var copy = new Exercise
        {
            Id = Guid.CreateVersion7(),
            OwnerId = actor.Id,
            Owner = actor,
            Code = await NextCode(ct),
            Name = name,
            Purpose = ExercisePurpose.Custom,
            CreatedAt = now,
            UpdatedAt = now,
        };
        var version = NewVersion(copy, 1, now);
        version.LearningObjective = approved.LearningObjective;
        version.ReferenceProcedure = approved.ReferenceProcedure;
        version.TimeOfDay = approved.TimeOfDay;
        version.TimeLimitMin = approved.TimeLimitMin;
        version.SpeedLimitKmh = approved.SpeedLimitKmh;
        version.PassThreshold = approved.PassThreshold;
        version.GroupWeights = approved.GroupWeights;
        foreach (var s in approved.Stages.OrderBy(s => s.StageNumber))
        {
            var stage = new ExerciseStage
            {
                Id = Guid.CreateVersion7(),
                VersionId = version.Id,
                Version = version,
                StageNumber = s.StageNumber,
                ScenarioId = s.ScenarioId,
                Scenario = s.Scenario,
                StartWeatherPresetId = s.StartWeatherPresetId,
                ChangeWeatherPresetId = s.ChangeWeatherPresetId,
                StartPointCode = s.StartPointCode,
                StartCondition = s.StartCondition,
                RouteCode = s.RouteCode,
                EndPointCode = s.EndPointCode,
                RequiredStepOrders = [.. s.RequiredStepOrders],
                FaultCode = s.FaultCode,
                FaultTrigger = s.FaultTrigger,
                WeatherChangeTrigger = s.WeatherChangeTrigger,
                CompletionConditions = s.CompletionConditions,
                Branch = s.Branch,
                Weight = s.Weight,
            };
            foreach (var r in s.Rules.OrderBy(r => r.RuleOrder))
                stage.Rules.Add(new EvaluationRule
                {
                    Id = Guid.CreateVersion7(),
                    StageId = stage.Id,
                    ScoreRuleId = r.ScoreRuleId,
                    ScoreRule = r.ScoreRule,
                    RuleOrder = r.RuleOrder,
                    Kind = r.Kind,
                    TriggerEvent = r.TriggerEvent,
                    DetectionMethod = r.DetectionMethod,
                    Parameters = r.Parameters,
                    Severity = r.Severity,
                    Penalty = r.Penalty,
                    FeedbackMessage = r.FeedbackMessage,
                    Source = r.Source,
                });
            version.Stages.Add(stage);
        }
        copy.Versions.Add(version);
        exercises.Add(copy);
        audit.Record(actor, AuditActions.ExerciseSaved, "EXERCISE", copy.Id.ToString(), new { copy.Code, copy.Name, DuplicatedFrom = source.Code });
        await SaveNew(copy, ct);
        return ToDetail(actor, copy);
    }

    // ───────────────────────────── vòng đời (3.6.3, 3.6.4)

    public async Task<ExerciseValidationResultDto> ValidateAsync(Guid actorId, Guid versionId, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var version = await LoadVersion(versionId, ct);
        EnsureCanViewVersion(actor, version);
        var problems = Completeness(version);
        return new ExerciseValidationResultDto(problems.Count == 0, problems, Continuity(version));
    }

    public async Task<ExerciseVersionSummaryDto> SubmitAsync(Guid actorId, Guid versionId, SubmitRequest request, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var version = await LoadVersion(versionId, ct);
        var exercise = version.Exercise;
        // BR-19: chỉ tác giả nộp (Duy 06/12: Training Manager không nộp hộ bài người khác)
        if (exercise.OwnerId != actor.Id) throw Forbidden("Chỉ tác giả nộp được bài");
        if (version.Status != VersionStatus.Draft) throw InvalidState("Chỉ nộp được phiên bản DRAFT");

        var problems = Completeness(version);
        if (problems.Count > 0)
            throw new AppException(ErrorCodes.ExerciseIncomplete, "Bài chưa đủ nội dung để nộp", AppErrorKind.BusinessRule) { Details = problems };

        var now = clock.GetUtcNow();
        version.SubmittedAt = now;
        // Duy 06/12: bài của Training Manager cũng chờ một Training Manager khác duyệt (trước: nộp là READY ngay)
        version.Status = VersionStatus.Pending;
        exercise.UpdatedAt = now;
        audit.Record(actor, AuditActions.ExerciseSubmitted, "EXERCISE_VERSION", version.Id.ToString(),
            new { exercise.Code, version.VersionNumber, Status = version.Status.ToString(), Note = request.Note?.Trim() });
        await Save(ct);
        return ToSummary(exercise, version);
    }

    public async Task<ExerciseVersionSummaryDto> ReviewAsync(Guid actorId, Guid versionId, ReviewDecisionRequest request, CancellationToken ct = default)
    {
        var (actor, version) = await LoadForReview(actorId, versionId, ct);
        if (version.Status != VersionStatus.Pending) throw InvalidState("Chỉ duyệt được phiên bản đang chờ duyệt"); // mỗi phiên bản quyết định một lần
        if (version.Exercise.OwnerId == actor.Id) throw Forbidden("Bạn không duyệt được bài do mình soạn — cần một Training Manager khác duyệt");
        var reason = request.Reason?.Trim();
        if (request.Decision == ReviewDecision.Return && (reason is null || reason.Length < 10))
            throw new AppException(ErrorCodes.ValidationFailed, "Lý do trả lại tối thiểu 10 ký tự")
            {
                Details = [new ErrorDetail("reason", "Lý do trả lại tối thiểu 10 ký tự")], // MSG-51
            };

        var now = clock.GetUtcNow();
        if (request.Decision == ReviewDecision.Approve)
            Approve(version, actor, now);
        else
        {
            version.Status = VersionStatus.Returned;
            version.ReviewedById = actor.Id;
            version.ReviewedBy = actor;
            version.ReviewedAt = now;
            version.ReturnReason = reason;
        }
        version.Exercise.UpdatedAt = now;
        // BR-34: ghi người duyệt, thời gian, lý do (thông báo tác giả: W-02/W-07 đọc trạng thái)
        audit.Record(actor, AuditActions.ExerciseReviewed, "EXERCISE_VERSION", version.Id.ToString(),
            new { version.Exercise.Code, version.VersionNumber, Decision = request.Decision.ToString(), Reason = reason });
        await Save(ct);
        return ToSummary(version.Exercise, version);
    }

    public async Task<ExerciseVersionSummaryDto> ApproveSeedAsync(Guid ownerId, Guid versionId, CancellationToken ct = default)
    {
        var (owner, version) = await LoadForReview(ownerId, versionId, ct);
        if (version.Status != VersionStatus.Pending) throw InvalidState("Chỉ duyệt được phiên bản đang chờ duyệt");
        EnsureOwner(owner, version.Exercise);
        var now = clock.GetUtcNow();
        Approve(version, owner, now);
        version.Exercise.UpdatedAt = now;
        audit.Record(owner, AuditActions.ExerciseReviewed, "EXERCISE_VERSION", version.Id.ToString(),
            new { version.Exercise.Code, version.VersionNumber, Decision = "Approve", Reason = "Bài định sẵn (seed)" });
        await Save(ct);
        return ToSummary(version.Exercise, version);
    }

    public async Task<ExerciseVersionSummaryDto> PublishAsync(Guid actorId, Guid versionId, CancellationToken ct = default) =>
        await Transition(actorId, versionId, VersionStatus.Ready, VersionStatus.Published, AuditActions.ExercisePublished, "Chỉ publish được bài READY", ct);

    public async Task<ExerciseVersionSummaryDto> WithdrawAsync(Guid actorId, Guid versionId, CancellationToken ct = default) =>
        await Transition(actorId, versionId, VersionStatus.Published, VersionStatus.Ready, AuditActions.ExerciseWithdrawn, "Chỉ rút được bài PUBLISHED", ct);

    public async Task<ExerciseVersionSummaryDto> RetireAsync(Guid actorId, Guid versionId, RetireRequest request, CancellationToken ct = default)
    {
        var (actor, version) = await LoadForReview(actorId, versionId, ct);
        EnsureOwner(actor, version.Exercise);
        if (!IsApproved(version.Status)) throw InvalidState("Chỉ ngừng dùng được bài READY hoặc PUBLISHED");
        var now = clock.GetUtcNow();
        version.Status = VersionStatus.Retired;
        version.RetiredAt = now;
        version.RetiredById = actor.Id;

        // MSG-61: Portal đã hỏi xác nhận; đóng các bài giao đang mở của phiên bản này
        var open = await exercises.ListOpenClassExercisesAsync(version.Id, ct);
        foreach (var assignment in open) assignment.Status = ClassExerciseStatus.Closed;

        var exercise = version.Exercise;
        if (exercise.CurrentVersionId == version.Id) exercise.CurrentVersionId = null;
        exercise.UpdatedAt = now;
        audit.Record(actor, AuditActions.ExerciseRetired, "EXERCISE_VERSION", version.Id.ToString(),
            new { exercise.Code, version.VersionNumber, Reason = request.Reason?.Trim(), ClosedAssignments = open.Count });
        await Save(ct);
        return ToSummary(exercise, version);
    }

    private async Task<ExerciseVersionSummaryDto> Transition(Guid actorId, Guid versionId, VersionStatus from, VersionStatus to, string action, string message, CancellationToken ct)
    {
        var (actor, version) = await LoadForReview(actorId, versionId, ct);
        EnsureOwner(actor, version.Exercise); // Duy 06/12: chỉ người tạo bài đăng / rút bài
        if (version.Status != from) throw InvalidState(message);
        var exercise = version.Exercise;
        var withdrawn = new List<short>();
        if (to == VersionStatus.Published)
        {
            // QA-M3: chỉ publish bản hiện hành (bản duyệt sau cùng); bản cũ còn READY chỉ để chạy tiếp bài giao cũ
            if (exercise.CurrentVersionId != version.Id) throw InvalidState("Chỉ publish được phiên bản hiện hành của bài");
            // mỗi bài chỉ một bản cho luyện tập: bản PUBLISHED cũ rút về READY (bài giao cũ vẫn giữ phiên bản của nó)
            foreach (var old in exercise.Versions.Where(v => v.Id != version.Id && v.Status == VersionStatus.Published))
            {
                old.Status = VersionStatus.Ready;
                withdrawn.Add(old.VersionNumber);
            }
        }
        version.Status = to;
        exercise.UpdatedAt = clock.GetUtcNow();
        audit.Record(actor, action, "EXERCISE_VERSION", version.Id.ToString(), new { exercise.Code, version.VersionNumber, WithdrawnVersions = withdrawn });
        await Save(ct);
        return ToSummary(version.Exercise, version);
    }

    private static void Approve(ExerciseVersion version, User reviewer, DateTimeOffset now)
    {
        version.Status = VersionStatus.Ready;
        version.ReviewedById = reviewer.Id;
        version.ReviewedBy = reviewer;
        version.ReviewedAt = now;
        version.ReturnReason = null;
        // BR-20: bản vừa duyệt là bản hiện hành cho giao bài mới; bài giao cũ giữ phiên bản của nó
        version.Exercise.CurrentVersionId = version.Id;
        version.Exercise.Status = ExerciseStatus.Active;
    }

    /// <summary>BR-23 (MSG-49): mục tiêu, quy trình, điều kiện bắt đầu, ≥ 1 bước bắt buộc, ≥ 1 quy tắc (có va chạm tàu bay — BR-16), ≥ 1 điều kiện hoàn thành.</summary>
    public static List<ErrorDetail> Completeness(ExerciseVersion v)
    {
        var problems = new List<ErrorDetail>();
        if (string.IsNullOrWhiteSpace(v.LearningObjective)) problems.Add(new("learningObjective", "Thiếu mục tiêu học tập"));
        // quy trình tham chiếu không còn bắt buộc: tham chiếu giáo trình của bài suy từ kịch bản các giai đoạn (Duy 27/11)
        if (v.Stages.Count == 0) problems.Add(new("stages", "Bài cần ít nhất một stage"));
        foreach (var (s, i) in v.Stages.OrderBy(s => s.StageNumber).Select((s, i) => (s, i)))
        {
            if (string.IsNullOrWhiteSpace(s.StartPointCode)) problems.Add(new($"stages[{i}].startPointCode", "Thiếu điều kiện bắt đầu (điểm xuất phát)"));
            if (s.RequiredStepOrders.Length == 0) problems.Add(new($"stages[{i}].requiredStepOrders", "Cần ít nhất một bước bắt buộc"));
            if (s.Rules.Count == 0) problems.Add(new($"stages[{i}].rules", "Cần ít nhất một quy tắc chấm"));
            else if (!s.Rules.Any(r => r.ScoreRule?.RuleKey == CriticalCollisionKey))
                problems.Add(new($"stages[{i}].rules", "Thiếu quy tắc va chạm tàu bay / người (BR-16)"));
            // BE-RULES: đủ quy tắc bắt buộc của kịch bản
            var present = s.Rules.Select(r => r.ScoreRule?.RuleKey).OfType<string>().ToHashSet(StringComparer.Ordinal);
            foreach (var key in CatalogService.ReadRuleOptions(s.Scenario?.RuleOptions)
                         .Where(o => o.Requirement == RuleRequirement.Required && o.RuleKey != CriticalCollisionKey && !present.Contains(o.RuleKey))
                         .Select(o => o.RuleKey))
                problems.Add(new($"stages[{i}].rules", $"Thiếu quy tắc bắt buộc {key} của kịch bản {s.Scenario!.Code}"));
            if (s.CompletionConditions is "[]" or "" or null) problems.Add(new($"stages[{i}].completionConditions", "Cần ít nhất một điều kiện hoàn thành"));
        }
        return problems;
    }

    /// <summary>
    /// Vấn đề của BR-23 dạng câu cho người soạn đọc (Unity Bài nháp, Duy 28/11): "stages[1].rules" → "Giai đoạn 2: …".
    /// Rỗng = đủ điều kiện nộp và chạy thử.
    /// </summary>
    public static IReadOnlyList<string> CompletenessMessages(ExerciseVersion v) =>
        [.. Completeness(v).Select(p => System.Text.RegularExpressions.Regex.Match(p.Field, @"^stages\[(\d+)\]") is { Success: true } m
            ? $"Giai đoạn {int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) + 1}: {p.Message}"
            : p.Message)];

    // ───────────────────────────── dựng phiên bản từ input

    private ExerciseVersion NewVersion(Exercise exercise, short number, DateTimeOffset now) => new()
    {
        Id = Guid.CreateVersion7(),
        ExerciseId = exercise.Id,
        Exercise = exercise,
        VersionNumber = number,
        LearningObjective = "",
        ReferenceProcedure = "",
        Status = VersionStatus.Draft,
        CreatedAt = now,
    };

    /// <summary>Kiểm tra theo kịch bản, preset, score_rules rồi ghi nội dung + stage mới vào phiên bản.</summary>
    private async Task Apply(ExerciseVersion version, ExerciseVersionInput input, CancellationToken ct)
    {
        var errors = new List<ErrorDetail>();
        var scoreRules = (await settings.ListScoreRulesAsync(ct)).ToDictionary(r => r.RuleKey);
        // Trọng số do Training Manager chỉnh (hội đồng 12/12): hệ số nhóm chụp vào phiên bản, trọng số giai đoạn trong khoảng cho phép
        var weightRows = await settings.ListScoringWeightsAsync(ct);
        var stageWeight = weightRows.FirstOrDefault(w => w.Key == MistakeGroups.Stage);
        var groupWeights = WeightMath.Read(WeightMath.Snapshot(weightRows));
        var stages = input.Stages.OrderBy(s => s.StageNumber).ToList();
        var scenarios = new List<Scenario?>();
        foreach (var (s, i) in stages.Select((s, i) => (s, i)))
        {
            var scenario = await catalog.GetScenarioAsync(s.ScenarioId, ct);
            scenarios.Add(scenario);
            if (scenario is null) { errors.Add(new($"stages[{i}].scenarioId", "Không tìm thấy kịch bản")); continue; }
            if (scenario.Status != CatalogStatus.Active) errors.Add(new($"stages[{i}].scenarioId", $"Kịch bản {scenario.Code} đã ngừng dùng"));

            // BR-10: tối đa một sự cố, chọn trong fault_options của kịch bản stage
            if (s.Fault is not null && !scenario.FaultOptions.Contains($"\"{s.Fault.FaultCode}\"", StringComparison.Ordinal))
                errors.Add(new($"stages[{i}].fault.faultCode", $"Kịch bản {scenario.Code} không cho chèn sự cố {s.Fault.FaultCode}"));
            // Tuyến và điểm xuất phát phải là của kịch bản (lấy từ mục tiêu, như W-06 hiện); kịch bản chưa khai báo thì không kiểm
            var objectiveParams = ObjectiveParams(scenario);
            var routes = Codes(objectiveParams, "routeCode");
            if (routes.Count > 0 && !routes.Contains(s.RouteCode.Trim()))
                errors.Add(new($"stages[{i}].routeCode", $"Kịch bản {scenario.Code} không có tuyến {s.RouteCode} (có: {string.Join(", ", routes)})"));
            var starts = Codes(objectiveParams, "startPointCode");
            if (starts.Count > 0 && Blank(s.StartPointCode) is { } startPoint && !starts.Contains(startPoint))
                errors.Add(new($"stages[{i}].startPointCode", $"Kịch bản {scenario.Code} không có điểm xuất phát {startPoint} (có: {string.Join(", ", starts)})"));
            // GĐ2: nhánh (TIẾN / LÙI, ĐI / VỀ, LẮP / THÁO…) phải là nhánh của kịch bản; để trống = Unity chọn theo giai đoạn trước
            var branches = StageContinuity.Branches(StageContinuity.Read(scenario.StateVariants));
            if (Blank(s.Branch) is { } branch && !branches.Contains(branch))
                errors.Add(new($"stages[{i}].branch", branches.Count == 0
                    ? $"Kịch bản {scenario.Code} chỉ có một cách làm, không chọn nhánh"
                    : $"Kịch bản {scenario.Code} không có nhánh {branch} (có: {string.Join(", ", branches)})"));
            var steps = scenario.Objectives.SelectMany(o => o.Steps).Select(x => (int)x.StepOrder).ToHashSet();
            foreach (var order in s.RequiredStepOrders.Where(o => !steps.Contains(o)))
                errors.Add(new($"stages[{i}].requiredStepOrders", $"Kịch bản {scenario.Code} không có bước {order}"));
            var start = await CheckPreset(s.StartWeatherPresetId, $"stages[{i}].startWeatherPresetId", errors, ct);
            var change = s.WeatherChange is null ? null : await CheckPreset(s.WeatherChange.PresetId, $"stages[{i}].weatherChange.presetId", errors, ct);
            // BE-RULES: chỉ gắn loại lỗi mà bài học Unity của kịch bản thật sự ghi (rule_options); quy tắc theo điều kiện cần stage có điều kiện đó
            var dark = input.TimeOfDay == TimeOfDay.Night || start?.Weather is Weather.Rain or Weather.Fog || change?.Weather is Weather.Rain or Weather.Fog;
            var allowed = AllowedRuleKeys(scenario, dark, s.Fault is not null);
            foreach (var (r, j) in s.Rules.Select((r, j) => (r, j)))
            {
                if (r.Kind != RuleKind.Mistake) continue;
                if (r.MistakeType is null || SettingKeys.Contains(r.MistakeType) || !scoreRules.ContainsKey(r.MistakeType))
                    errors.Add(new($"stages[{i}].rules[{j}].mistakeType", $"Không có loại lỗi {r.MistakeType}"));
                else if (!allowed.Contains(r.MistakeType))
                    errors.Add(new($"stages[{i}].rules[{j}].mistakeType", RuleNotAllowed(scenario, r.MistakeType)));
            }
        }
        if (errors.Count > 0) throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ") { Details = errors };

        // BR-37 (MSG-71): mọi stage cùng một xe
        if (scenarios.Select(s => s!.VehicleId).Distinct().Count() > 1)
            throw new AppException(ErrorCodes.StagesVehicleMismatch, "Các stage phải dùng kịch bản của cùng một xe", AppErrorKind.BusinessRule)
            {
                Details = [.. scenarios.Select((s, i) => new ErrorDetail($"stages[{i}].scenarioId", s!.Vehicle.Code))],
            };

        // Duy 27/11: mỗi bộ kịch bản theo một bản giáo trình — một bài không trộn kịch bản của hai bản giáo trình khác nhau
        if (scenarios.Select(s => s!.SyllabusId).Distinct().Count() > 1)
            throw new AppException(ErrorCodes.ValidationFailed, "Các giai đoạn phải dùng kịch bản theo cùng một bản giáo trình")
            {
                Details = [new ErrorDetail("stages", "Các giai đoạn phải dùng kịch bản theo cùng một bản giáo trình")],
            };

        // BR-24 (MSG-54, MSG-64): giá trị trong khoảng của score_rules và giới hạn tốc độ
        var range = new List<ErrorDetail>();
        void InRange(string key, int value, string field)
        {
            var r = scoreRules[key];
            if (value < r.MinValue || value > r.MaxValue) range.Add(new(field, $"Phải từ {r.MinValue} đến {r.MaxValue}"));
        }
        InRange("TIME_LIMIT_MIN", input.TimeLimitMin, "timeLimitMin");
        // Duy 07/12: thời gian cả bài không nhỏ hơn tổng thời gian ước tính của các giai đoạn (mỗi giai đoạn = thời gian của kịch bản)
        var estimated = EstimatedMinutes(scenarios!);
        if (input.TimeLimitMin < estimated)
            range.Add(new("timeLimitMin", $"Không nhỏ hơn tổng thời gian ước tính các giai đoạn ({estimated} phút)"));
        InRange("PASS_THRESHOLD", input.PassThreshold, "passThreshold");
        if (SpeedCap(scenarios!) is { } limit && input.SpeedLimitKmh > limit)
            range.Add(new("speedLimitKmh", $"Không vượt giới hạn của kịch bản ({limit.ToString("0.#", CultureInfo.InvariantCulture)} km/h)"));
        foreach (var (s, i) in stages.Select((s, i) => (s, i)))
        {
            foreach (var (r, j) in s.Rules.Select((r, j) => (r, j)).Where(x => x.r.Kind == RuleKind.Mistake))
            {
                InRange(r.MistakeType!, r.Penalty, $"stages[{i}].rules[{j}].penalty");
            }
            if (s.Weight is { } w && stageWeight is not null && (w < stageWeight.MinValue || w > stageWeight.MaxValue))
                range.Add(new($"stages[{i}].weight", $"Trọng số giai đoạn phải từ {WeightMath.Format(stageWeight.MinValue)} đến {WeightMath.Format(stageWeight.MaxValue)}"));
        }
        if (range.Count > 0)
            throw new AppException(ErrorCodes.OutOfRange, "Giá trị ngoài khoảng cho phép", AppErrorKind.BusinessRule) { Details = range };

        version.LearningObjective = input.LearningObjective.Trim();
        version.ReferenceProcedure = (input.ReferenceProcedure ?? "").Trim();
        version.TimeOfDay = input.TimeOfDay;
        version.TimeLimitMin = (short)input.TimeLimitMin;
        version.SpeedLimitKmh = input.SpeedLimitKmh;
        version.PassThreshold = (short)input.PassThreshold;
        version.GroupWeights = WeightMath.Snapshot(weightRows);
        version.Stages.Clear();
        foreach (var (s, i) in stages.Select((s, i) => (s, i)))
        {
            var stage = new ExerciseStage
            {
                Id = Guid.CreateVersion7(),
                VersionId = version.Id,
                Version = version,
                StageNumber = (short)s.StageNumber,
                ScenarioId = s.ScenarioId,
                Scenario = scenarios[i]!,
                StartWeatherPresetId = s.StartWeatherPresetId,
                ChangeWeatherPresetId = s.WeatherChange?.PresetId,
                StartPointCode = Blank(s.StartPointCode),
                StartCondition = JsonSerializer.Serialize(new { s.EngineRunningAtStart, s.AttachedAtStart }, Json),
                RouteCode = s.RouteCode.Trim(),
                EndPointCode = Blank(s.EndPointCode),
                RequiredStepOrders = [.. s.RequiredStepOrders.Order().Select(o => (short)o)],
                FaultCode = s.Fault?.FaultCode,
                FaultTrigger = s.Fault is null ? null : JsonSerializer.Serialize(s.Fault.Trigger, Json),
                WeatherChangeTrigger = s.WeatherChange is null ? null : JsonSerializer.Serialize(s.WeatherChange.Trigger, Json),
                CompletionConditions = JsonSerializer.Serialize(s.CompletionConditions, Json),
                Branch = Blank(s.Branch),
                Weight = (short)(s.Weight ?? (int)Math.Round(stageWeight?.Value ?? 1m, MidpointRounding.AwayFromZero)),
            };
            foreach (var (r, j) in s.Rules.Select((r, j) => (r, j)))
            {
                var scoreRule = r.Kind == RuleKind.Mistake ? scoreRules[r.MistakeType!] : null;
                stage.Rules.Add(new EvaluationRule
                {
                    Id = Guid.CreateVersion7(),
                    StageId = stage.Id,
                    ScoreRuleId = scoreRule?.Id,
                    ScoreRule = scoreRule,
                    RuleOrder = (short)(j + 1),
                    Kind = r.Kind,
                    TriggerEvent = r.TriggerEvent.Trim(),
                    DetectionMethod = JsonNamingPolicy.SnakeCaseUpper.ConvertName(r.DetectionMethod.ToString()),
                    Parameters = JsonSerializer.Serialize(new { r.ThresholdValue, r.DurationSec, r.ZoneCode, r.StepOrder }, Json),
                    // mức độ suy từ điểm trừ thật (đã nhân hệ số nhóm), không lấy mức client gửi (Duy 25/11); va chạm tàu bay / người luôn Nguy hiểm (BR-16)
                    Severity = scoreRule is null ? r.Severity
                        : SeverityScale.Of(WeightMath.Weighted((short)r.Penalty, WeightMath.Of(groupWeights, scoreRule.GroupKey)), scoreRule.Critical),
                    Penalty = (short)r.Penalty,
                    FeedbackMessage = r.FeedbackMessage.Trim(),
                    Source = r.Source.Trim(),
                });
            }
            version.Stages.Add(stage);
        }
    }

    private async Task<WeatherPreset?> CheckPreset(Guid presetId, string field, List<ErrorDetail> errors, CancellationToken ct)
    {
        var preset = await settings.GetPresetAsync(presetId, ct);
        if (preset is null) errors.Add(new(field, "Không tìm thấy preset thời tiết"));
        else if (preset.Status != CatalogStatus.Active) errors.Add(new(field, $"Preset {preset.Name} đã ngừng dùng"));
        return preset;
    }

    /// <summary>Loại lỗi gắn được vào stage của kịch bản: bắt buộc + tuỳ chọn, theo điều kiện khi stage có điều kiện đó; TIME_LIMIT của cả bài và STAGE_OVERTIME luôn được.</summary>
    public static HashSet<string> AllowedRuleKeys(Scenario scenario, bool darkOrWeather, bool hasFault)
    {
        var keys = new HashSet<string>(StringComparer.Ordinal) { ReferenceData.TimeLimitRule, ReferenceData.ScenarioOvertimeRule };
        foreach (var o in CatalogService.ReadRuleOptions(scenario.RuleOptions))
            if (o.Requirement != RuleRequirement.Conditional
                || (o.Condition == RuleCondition.NightOrWeather && darkOrWeather)
                || (o.Condition == RuleCondition.Fault && hasFault))
                keys.Add(o.RuleKey);
        return keys;
    }

    private static string RuleNotAllowed(Scenario scenario, string key)
    {
        var option = CatalogService.ReadRuleOptions(scenario.RuleOptions).FirstOrDefault(o => o.RuleKey == key);
        return option?.Condition switch
        {
            RuleCondition.NightOrWeather => $"Quy tắc {key} chỉ dùng khi stage ban đêm, mưa hoặc sương mù",
            RuleCondition.Fault => $"Quy tắc {key} chỉ dùng khi stage có sự cố",
            _ => $"Kịch bản {scenario.Code} không chấm lỗi {key} (bài học trong mô phỏng không phát hiện lỗi này)",
        };
    }

    /// <summary>
    /// Giới hạn tốc độ tối đa của bài (QA-M1): mỗi stage không nhanh hơn mục tiêu của kịch bản (vd. đẩy lùi 5 km/h) và vùng
    /// nhanh nhất của xe; bài = stage nhanh nhất nhưng không vượt vùng nhanh nhất nhỏ nhất qua các stage. Cùng công thức
    /// với bài định sẵn (ContentSeedService.MaxSpeed) để đồng bộ bài định sẵn không bị từ chối.
    /// </summary>
    /// <summary>Tổng thời gian ước tính (phút) của các giai đoạn: mỗi giai đoạn = thời gian ước tính của kịch bản (Duy 07/12).</summary>
    public static int EstimatedMinutes(IEnumerable<Scenario> scenarios) => scenarios.Sum(s => (int)s.EstimatedMinutes);

    private static decimal? SpeedCap(IReadOnlyCollection<Scenario> scenarios)
    {
        var zones = scenarios.Select(MaxZoneLimit).OfType<decimal>().ToList();
        if (zones.Count == 0) return null;
        var zoneCap = zones.Min();
        var stageCaps = scenarios.Select(s =>
        {
            var zone = MaxZoneLimit(s) ?? zoneCap;
            var objective = ObjectiveParams(s).Select(p => Dec(p, "maxSpeedKmh")).OfType<decimal>().DefaultIfEmpty(zone).Min();
            return Math.Min(objective, zone);
        });
        return Math.Min(stageCaps.Max(), zoneCap);
    }

    private static List<JsonObject> ObjectiveParams(Scenario s) =>
        [.. s.Objectives.OrderBy(o => o.ObjectiveOrder)
            .Select(o => string.IsNullOrWhiteSpace(o.Parameters) ? null : JsonNode.Parse(o.Parameters) as JsonObject).OfType<JsonObject>()];

    private static List<string> Codes(IEnumerable<JsonObject> objectiveParams, string name) =>
        [.. objectiveParams.Select(p => p[name] is JsonValue v && v.TryGetValue<string>(out var c) ? c : null)
            .Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c!).Distinct(StringComparer.Ordinal)];

    /// <summary>Giới hạn cao nhất của kịch bản: vùng tốc độ hệ thống của xe, hạ theo vùng riêng của kịch bản (SRS 3.4.3, 3.5.4).</summary>
    private static decimal? MaxZoneLimit(Scenario s)
    {
        if (s.Map is null || s.Vehicle is null) return null;
        var system = (JsonNode.Parse(string.IsNullOrWhiteSpace(s.Map.SpeedZones) ? "[]" : s.Map.SpeedZones) as JsonArray ?? [])
            .OfType<JsonObject>().Where(z => z["vehicle"]?.GetValue<string>() == s.Vehicle.Code)
            .ToDictionary(z => z["zone"]?.GetValue<string>() ?? "", z => z["limitKmh"]?.GetValue<decimal>() ?? 0);
        if (system.Count == 0) return null;
        if (!string.IsNullOrWhiteSpace(s.CompletionTolerances) && JsonNode.Parse(s.CompletionTolerances)?["speedZones"] is JsonArray own)
            foreach (var z in own.OfType<JsonObject>())
            {
                var code = z["zoneCode"]?.GetValue<string>() ?? "";
                if (system.TryGetValue(code, out var max)) system[code] = Math.Min(max, z["limitKmh"]?.GetValue<decimal>() ?? max);
            }
        return system.Values.Max();
    }

    // ───────────────────────────── quyền (BR-12, BR-39)

    public static bool IsApproved(VersionStatus s) => s is VersionStatus.Ready or VersionStatus.Published;

    private static bool IsOwner(User actor, Exercise e) => e.OwnerId == actor.Id;

    /// <summary>
    /// Duy 06/12 — người tạo thấy mọi phiên bản bài của mình. Training Manager thấy phiên bản đã nộp của mọi người (chờ duyệt, sẵn sàng
    /// giao, đã đăng, bị trả lại, ngừng dùng), không thấy bản nháp của người khác. Instructor thấy bài người khác đã đăng (PUBLISHED,
    /// gồm bài định sẵn) — Duy 28/11. Chỉ người tạo đăng bài nên người đăng chính là người soạn.
    /// </summary>
    private static bool CanViewVersion(User actor, ExerciseVersion v) =>
        IsOwner(actor, v.Exercise)
        || (actor.Role == UserRole.TrainingManager ? v.Status != VersionStatus.Draft : v.Status is VersionStatus.Published or VersionStatus.Retired);

    private static bool CanView(User actor, Exercise e) =>
        IsOwner(actor, e) || e.Versions.Any(v => actor.Role == UserRole.TrainingManager ? v.Status != VersionStatus.Draft : v.Status == VersionStatus.Published);

    /// <summary>Chỉ người tạo sửa, nộp, đăng, rút, ngừng dùng bài (Duy 06/12: Training Manager không sửa bài người khác).</summary>
    private static void EnsureOwner(User actor, Exercise e)
    {
        if (!IsOwner(actor, e)) throw Forbidden("Bạn chỉ sửa được bài do mình soạn (BR-12)");
    }

    private static void EnsureCanEdit(User actor, Exercise e)
    {
        if (e.IsPredefined) throw Forbidden("Bài định sẵn chỉ đọc — hãy nhân bản (BR-39)");
        EnsureOwner(actor, e);
    }

    private static void EnsureCanViewVersion(User actor, ExerciseVersion v)
    {
        if (!CanViewVersion(actor, v)) throw Forbidden("Bạn chỉ xem được bài của mình và bài đã nộp / đã đăng");
    }

    private static ExerciseVersion Latest(Exercise e) => e.Versions.OrderByDescending(v => v.VersionNumber).First();

    /// <summary>
    /// Phiên bản READY/PUBLISHED hiện hành cho giao bài mới (BR-20, BR-26) = bản duyệt sau cùng. Không lùi về bản duyệt cũ
    /// hơn (QA-M3): ngừng dùng bản hiện hành thì bài không còn bản để giao cho tới khi bản mới được duyệt.
    /// </summary>
    public static ExerciseVersion? CurrentApproved(Exercise e) =>
        e.Versions.FirstOrDefault(v => v.Id == e.CurrentVersionId && IsApproved(v.Status));

    /// <summary>Người không sửa được bài chỉ thấy phiên bản đã duyệt, không thấy bản nháp mới hơn.</summary>
    private static ExerciseVersion? VisibleLatest(User actor, Exercise e) =>
        e.Versions.Count == 0 ? null
        : IsOwner(actor, e) ? Latest(e)
        : actor.Role == UserRole.TrainingManager ? e.Versions.Where(v => v.Status != VersionStatus.Draft).MaxBy(v => v.VersionNumber)
        : e.Versions.Where(v => v.Status == VersionStatus.Published).MaxBy(v => v.VersionNumber);

    // ───────────────────────────── ánh xạ

    private static ExerciseSummaryDto ToExerciseSummary(Exercise e, ExerciseVersion v) =>
        new(e.Id, e.Code, e.Name, VehicleCode(v), e.Purpose, e.IsPredefined, e.Owner.Username, v.Status,
            CurrentApproved(e)?.Id, v.Stages.Count, e.UpdatedAt)
        {
            OwnerName = e.Owner.FullName,
            // contract.50 (Duy 10/12): W-07 ghi số phiên bản đang hiện và bản đã duyệt hiện hành
            VersionNumber = v.VersionNumber,
            CurrentApprovedVersionNumber = CurrentApproved(e)?.VersionNumber,
            // bản đang soạn: số vấn đề BR-23 còn thiếu (Web: Đang soạn / Sẵn sàng chạy thử)
            DraftIssueCount = v.Status is VersionStatus.Draft or VersionStatus.Returned ? Completeness(v).Count : null,
        };

    private ExerciseDetailDto ToDetail(User actor, Exercise e)
    {
        var latest = VisibleLatest(actor, e)!;
        var current = CurrentApproved(e);
        return new ExerciseDetailDto(e.Id, e.Code, e.Name, VehicleCode(latest), e.Purpose, e.IsPredefined, e.Owner.Username, latest.Status,
            current?.Id, latest.Stages.Count, e.UpdatedAt, current is null ? null : ToVersionDto(current), ToVersionDto(latest));
    }

    private static string VehicleCode(ExerciseVersion v) =>
        v.Stages.OrderBy(s => s.StageNumber).FirstOrDefault()?.Scenario?.Vehicle?.Code ?? "";

    private static ExerciseVersionSummaryDto ToSummary(Exercise e, ExerciseVersion v) =>
        new(v.Id, e.Id, e.Name, v.VersionNumber, v.Status, e.Owner.Username, v.SubmittedAt, v.ReviewedBy?.Username, v.ReviewedAt,
            v.ReturnReason, v.RetiredAt);

    /// <summary>Phiên bản đầy đủ (giai đoạn, quy tắc, điều kiện hoàn thành) — dùng chung với gói bài cho Unity (BE-09).</summary>
    public static ExerciseVersionDto ToVersionDto(ExerciseVersion v)
    {
        var e = v.Exercise;
        return new ExerciseVersionDto(v.Id, e.Id, e.Name, v.VersionNumber, v.Status, e.Owner.Username, v.SubmittedAt, v.ReviewedBy?.Username,
            v.ReviewedAt, v.ReturnReason, v.RetiredAt, e.Name, v.LearningObjective, v.ReferenceProcedure, v.TimeOfDay, v.TimeLimitMin,
            v.SpeedLimitKmh, v.PassThreshold, [.. v.Stages.OrderBy(s => s.StageNumber).Select(s => ToDto(s, WeightMath.Read(v.GroupWeights)))],
            RowVersionOf(v), Continuity(v))
        { AuthorName = e.Owner?.FullName, GroupWeights = WeightMath.Read(v.GroupWeights) };
    }

    /// <summary>Cảnh báo liền mạch giữa các giai đoạn (GĐ2) — kịch bản chưa nạp hoặc chưa có bảng trạng thái thì bỏ qua cặp đó.</summary>
    public static IReadOnlyList<StageContinuityDto> Continuity(ExerciseVersion v) =>
        StageContinuity.Check([.. v.Stages.Select(s => new StageContinuity.Stage(s.StageNumber, s.Branch,
            StageContinuity.Read(s.Scenario?.StateVariants)))]);

    private static ExerciseStageDto ToDto(ExerciseStage s, IReadOnlyDictionary<string, decimal> groupWeights)
    {
        var start = Parse(s.StartCondition);
        return new ExerciseStageDto(s.StageNumber, s.ScenarioId, s.StartPointCode,
            start?["engineRunningAtStart"]?.GetValue<bool>(),
            start?["attachedAtStart"] is JsonValue a && Enum.TryParse<AttachedAtStart>(a.GetValue<string>().Replace("_", "", StringComparison.Ordinal), true, out var att) ? att : null,
            s.RouteCode, s.EndPointCode, [.. s.RequiredStepOrders.Select(o => (int)o)],
            s.FaultCode is null ? null : new StageFaultDto(s.FaultCode, Read<TriggerDto>(s.FaultTrigger) ?? new TriggerDto(TriggerKind.TimeSinceStageStart)),
            s.StartWeatherPresetId,
            s.ChangeWeatherPresetId is { } p ? new WeatherChangeDto(p, Read<TriggerDto>(s.WeatherChangeTrigger) ?? new TriggerDto(TriggerKind.TimeSinceStageStart)) : null,
            [.. s.Rules.OrderBy(r => r.RuleOrder).Select(r => ToDto(r, groupWeights))],
            Read<List<CompletionConditionDto>>(s.CompletionConditions) ?? [], s.Branch, s.Weight);
    }

    private static EvaluationRuleDto ToDto(EvaluationRule r, IReadOnlyDictionary<string, decimal> groupWeights)
    {
        var p = Parse(r.Parameters);
        return new EvaluationRuleDto(r.Kind, r.ScoreRule?.RuleKey, r.TriggerEvent,
            Enum.TryParse<DetectionMethod>(r.DetectionMethod.Replace("_", "", StringComparison.Ordinal), true, out var m) ? m : DetectionMethod.Threshold,
            Dec(p, "thresholdValue"), Dec(p, "durationSec"), p?["zoneCode"]?.GetValue<string>(), (int?)Dec(p, "stepOrder"),
            r.Severity, r.Penalty, r.FeedbackMessage, r.Source)
        {
            Group = r.ScoreRule?.GroupKey,
            // điểm trừ thật Backend chấm (× hệ số nhóm của phiên bản); Unity dùng số này cho điểm tạm
            WeightedPenalty = r.ScoreRule is null ? r.Penalty : WeightMath.Weighted(r.Penalty, WeightMath.Of(groupWeights, r.ScoreRule.GroupKey)),
        };
    }

    private static JsonObject? Parse(string? json) => string.IsNullOrWhiteSpace(json) ? null : JsonNode.Parse(json) as JsonObject;

    private static T? Read<T>(string? json) where T : class =>
        string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<T>(json, Json);

    private static decimal? Dec(JsonObject? o, string name) => o?[name] is JsonValue v && v.TryGetValue<decimal>(out var d) ? d : null;

    // ───────────────────────────── tiện ích

    private async Task<string> NextCode(CancellationToken ct)
    {
        var max = (await exercises.CodesWithPrefixAsync(CustomCodePrefix, ct))
            .Select(c => int.TryParse(c.AsSpan(CustomCodePrefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : 0)
            .DefaultIfEmpty(0).Max();
        return $"{CustomCodePrefix}{max + 1:D4}";
    }

    private async Task EnsureNameFree(string name, Guid? exceptId, CancellationToken ct)
    {
        // MSG-08: tên bài duy nhất
        if (await exercises.NameInUseAsync(name, exceptId, ct))
            throw new AppException(ErrorCodes.Duplicate, $"Bài {name} đã tồn tại", AppErrorKind.Conflict) { Details = [new ErrorDetail("name", $"{name} đã tồn tại")] };
    }

    private async Task<(User, ExerciseVersion)> LoadForReview(Guid actorId, Guid versionId, CancellationToken ct)
    {
        var actor = await LoadActor(actorId, ct);
        // EXERCISE_REVIEW: chỉ Training Manager duyệt, publish, withdraw, retire
        if (actor.Role != UserRole.TrainingManager) throw Forbidden("Chỉ Training Manager được duyệt bài");
        return (actor, await LoadVersion(versionId, ct));
    }

    private async Task<User> LoadActor(Guid id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Phiên đăng nhập không hợp lệ", AppErrorKind.Unauthorized);

    private async Task<Exercise> LoadExercise(Guid id, CancellationToken ct) =>
        await exercises.GetAsync(id, ct) ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy bài tập", AppErrorKind.NotFound);

    private async Task<ExerciseVersion> LoadVersion(Guid id, CancellationToken ct) =>
        await exercises.GetVersionAsync(id, ct) ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy phiên bản", AppErrorKind.NotFound);

    /// <summary>
    /// Lưu bài mới. Mã EX-xxxx = lớn nhất + 1 nên hai người tạo cùng lúc có thể ra cùng mã; khoá duy nhất
    /// <c>exercises.code</c> chặn bản sau → lấy mã mới rồi lưu lại (giao dịch trước đã huỷ, thực thể vẫn ở trạng thái thêm mới).
    /// </summary>
    private async Task SaveNew(Exercise exercise, CancellationToken ct)
    {
        for (var attempt = 1; attempt < CodeAttempts; attempt++)
        {
            try
            {
                await uow.SaveChangesAsync(ct);
                return;
            }
            catch (UniqueViolationException)
            {
                // chờ lệch nhau một chút để các yêu cầu cùng lúc không lại cùng lấy một mã
                await Task.Delay(Random.Shared.Next(5, 40) * attempt, ct);
                exercise.Code = await NextCode(ct);
            }
        }
        await Save(ct);
    }

    private async Task Save(CancellationToken ct)
    {
        try
        {
            await uow.SaveChangesAsync(ct);
        }
        catch (ConcurrencyConflictException)
        {
            throw Concurrent();
        }
        catch (UniqueViolationException)
        {
            throw new AppException(ErrorCodes.Duplicate, "Dữ liệu vừa được người khác ghi trước, tải lại rồi thử lại", AppErrorKind.Conflict);
        }
    }

    private static string RowVersionOf(ExerciseVersion v) => v.RowVersion.ToString(CultureInfo.InvariantCulture);

    private static AppException Concurrent() =>
        new(ErrorCodes.ConcurrentEdit, "Bài đã bị người khác sửa, tải lại rồi thử lại", AppErrorKind.Conflict);

    private static AppException InvalidState(string message) => new(ErrorCodes.InvalidState, message, AppErrorKind.BusinessRule);

    private static AppException Forbidden(string message) => new(ErrorCodes.Forbidden, message, AppErrorKind.Forbidden);

    private static string? Blank(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
