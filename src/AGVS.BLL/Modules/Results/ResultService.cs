using System.Text.Json;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Client;
using AGVS.BLL.Modules.Results.Dtos;
using AGVS.BLL.Modules.Sessions.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using FluentValidation;

namespace AGVS.BLL.Modules.Results;

/// <summary>
/// Kết quả học viên (W-12), chi tiết và nhận xét phiên (W-13, S-06), lịch sử của học viên (S-07), học viên đang tập (SRS 3.13.1 – 3.13.3).
/// BR-11: giảng viên chỉ thấy học viên các lớp của mình, Training Manager thấy tất cả; kết quả chỉ tính enrollment ASSIGNED (BR-30, BR-39).
/// </summary>
public interface IResultService
{
    Task<PracticeHistoryDto> GetHistoryAsync(Guid userId, CancellationToken ct = default);
    Task<SessionDetailDto> GetSessionAsync(Guid actorId, Guid sessionId, CancellationToken ct = default);
    Task<SessionTrackDto> GetTrackAsync(Guid actorId, Guid sessionId, int everyNth, CancellationToken ct = default);
    Task<SessionSummaryDto> CommentAsync(Guid actorId, Guid sessionId, CommentSessionRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<InProgressSessionDto>> ListInProgressAsync(Guid actorId, Guid? classId, CancellationToken ct = default);
    Task<TraineeResultPageDto> ListResultsAsync(Guid actorId, ListResultsRequest request, CancellationToken ct = default);
    Task<ResultSummaryDto> GetSummaryAsync(Guid actorId, ResultFilter filter, CancellationToken ct = default);
    /// <summary>Xuất đúng các dòng đã lọc; quá 10.000 dòng → 422 EXPORT_TOO_LARGE (MSG-48); ghi audit RESULTS_EXPORTED.</summary>
    Task<ResultExport> ExportAsync(Guid actorId, ResultExportFormat format, ResultFilter filter, CancellationToken ct = default);
    /// <summary>Tiến độ lớp: học viên × bài giao (contract.51). Giảng viên chỉ lớp mình (403), Training Manager mọi lớp; lớp lạ 404.</summary>
    Task<ClassProgressDto> GetClassProgressAsync(Guid actorId, Guid classId, CancellationToken ct = default);
    /// <summary>Bản tổng kết lớp để in / lưu (contract.56): PDF một bảng học viên + một bảng bài giao, CSV kèm điểm từng bài.</summary>
    Task<ResultExport> ExportClassReportAsync(Guid actorId, Guid classId, ResultExportFormat format, CancellationToken ct = default);
}

public sealed class ResultService(
    IResultRepository results,
    IUserRepository users,
    IClientContentService client,
    ISettingsRepository settings,
    IAuditTrail audit,
    IUnitOfWork uow,
    IValidator<CommentSessionRequest> commentValidator,
    TimeProvider clock) : IResultService
{
    /// <summary>Quá số dòng này thì không xuất, yêu cầu thu hẹp bộ lọc (MSG-48).</summary>
    public const int MaxExportRows = 10_000;
    public const int MaxPageSize = 200;
    /// <summary>Số phiên gần nhất trong lịch sử S-07.</summary>
    public const int HistorySessionLimit = 200;
    /// <summary>Số loại lỗi hay gặp hiện trên mỗi dòng (W-12) và trên ô tóm tắt.</summary>
    public const int RowMistakeCount = 3, SummaryMistakeCount = 5;
    private const int InProgressLimit = 500;

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    // Trường sắp xếp của W-12 (?sort=a,-b); chuỗi so không phân biệt hoa thường
    private static readonly Dictionary<string, Func<TraineeResultDto, object?>> SortKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        ["className"] = r => r.ClassName,
        ["traineeName"] = r => r.TraineeName,
        ["traineeUsername"] = r => r.TraineeUsername,
        ["exerciseName"] = r => r.ExerciseName,
        ["status"] = r => r.Status,
        ["attemptCount"] = r => r.AttemptCount,
        ["bestScore"] = r => r.BestScore,
        ["late"] = r => r.Late,
        ["lastAttemptAt"] = r => r.LastAttemptAt,
    };

    // ───────────────────────────── lịch sử của học viên (S-07, SRS 3.13.1)

    public async Task<PracticeHistoryDto> GetHistoryAsync(Guid userId, CancellationToken ct = default)
    {
        await ActorAsync(userId, ct);
        var enrollments = await results.ListEnrollmentsWithVersionAsync(userId, ct);
        // Bài học = 1 stage = 1 kịch bản; gộp theo kịch bản phòng khi bài học có nhiều phiên bản
        // Đã học = có lượt học hoàn thành (bỏ dở không tính) — Unity dùng để hiện "Đã học" trên thẻ S-09 (Duy 27/11)
        var learned = enrollments.Where(e => e.EnrollmentType == EnrollmentType.Learn && e.Status == EnrollmentStatus.Completed)
            .Select(e => (Enrollment: e, Scenario: FirstStage(e.Version)?.Scenario))
            .Where(x => x.Scenario is not null)
            .GroupBy(x => x.Scenario!.Code, StringComparer.Ordinal)
            .Select(g => new LearnedScenarioDto(g.Key, g.First().Scenario!.Name, g.Sum(x => x.Enrollment.AttemptCount),
                g.Max(x => (int?)x.Enrollment.BestScore), g.Max(x => x.Enrollment.LastAttemptAt)))
            .OrderBy(l => l.ScenarioCode, StringComparer.Ordinal).ToList();

        var delivery = await client.GetExercisesAsync(userId, ct);
        var sessions = await results.ListSessionsAsync([userId], null, endedOnly: false, traineesOnly: false, HistorySessionLimit, ct: ct);
        return new PracticeHistoryDto(learned, [.. delivery.Predefined.Where(e => e.Enrollment.AttemptCount > 0)], delivery.Assigned,
            await WithClassAsync(userId, sessions, ct));
    }

    /// <summary>
    /// Lịch sử ghi rõ lượt bài giao thuộc lớp, khoá nào (Duy 22/12): theo bài giao gắn ở phiên nên rời lớp vẫn còn; phiên cũ chưa gắn thì
    /// theo cùng quy tắc với chi tiết phiên (<see cref="AssignmentOf"/>).
    /// </summary>
    private async Task<IReadOnlyList<SessionSummaryDto>> WithClassAsync(Guid userId, List<TrainingSession> sessions, CancellationToken ct)
    {
        var assigned = new Dictionary<Guid, List<ClassExercise>>();
        var list = new List<SessionSummaryDto>(sessions.Count);
        foreach (var s in sessions)
        {
            ClassExercise? assignment = null;
            if (s.Mode == EnrollmentType.Assigned)
            {
                var versionId = s.Enrollment.VersionId;
                if (s.ClassExercise is null && !assigned.ContainsKey(versionId))
                    assigned[versionId] = await results.ListTraineeAssignmentsAsync(userId, versionId, ct);
                assignment = AssignmentOf(s, assigned.GetValueOrDefault(versionId) ?? []);
            }
            list.Add(ToSummary(s) with { ClassName = assignment?.Class.Name, CourseName = assignment?.Class.Course?.Name });
        }
        return list;
    }

    /// <summary>
    /// Bài giao của một phiên ASSIGNED: bài giao gắn ở phiên (còn cả khi học viên đã rời lớp); phiên cũ chưa gắn thì bài giao gần nhất trước
    /// lúc bắt đầu phiên (enrollment dùng chung giữa các lớp — Duy 28/11).
    /// </summary>
    private static ClassExercise? AssignmentOf(TrainingSession session, List<ClassExercise> assigned) =>
        session.ClassExercise ?? assigned.LastOrDefault(a => a.CreatedAt <= session.StartedAt) ?? assigned.FirstOrDefault();

    // ───────────────────────────── chi tiết, đường đi, nhận xét (W-13, S-06, SRS 3.13.3)

    public async Task<SessionDetailDto> GetSessionAsync(Guid actorId, Guid sessionId, CancellationToken ct = default)
    {
        var actor = await ActorAsync(actorId, ct);
        var session = await results.GetSessionDetailAsync(sessionId, ct) ?? throw SessionNotFound();
        await EnsureCanViewAsync(actor, session, ct);
        IReadOnlyCollection<SessionAttempt> attempts = await results.ListAttemptsAsync([session.EnrollmentId], ct);
        // Phiên bài giao thuộc lớp nào: xem AssignmentOf. Các lượt chỉ gồm lượt của cùng bài giao.
        ClassExercise? assignment = null;
        if (session.Mode == EnrollmentType.Assigned)
        {
            assignment = AssignmentOf(session, session.ClassExercise is not null ? []
                : await results.ListTraineeAssignmentsAsync(session.Enrollment.UserId, session.Enrollment.VersionId, ct));
            if (assignment is not null)
            {
                attempts = [.. AttemptStats.For(attempts, assignment)];
                // Bị xoá rồi vào lại lớp: lượt của lần vào lớp này và lượt trước đó là hai danh sách riêng (Duy 22/12)
                if ((await results.ListMembersAsync([assignment.ClassId], ct)).FirstOrDefault(m => m.UserId == session.Enrollment.UserId) is { } member
                    && attempts.FirstOrDefault(a => a.SessionId == sessionId) is { } current)
                {
                    var since = AttemptStats.IsSince(current, member.JoinedAt);
                    attempts = [.. attempts.Where(a => AttemptStats.IsSince(a, member.JoinedAt) == since)];
                }
            }
        }
        var own = attempts.FirstOrDefault(a => a.SessionId == sessionId);
        var rules = await Rules(ct);
        return ToDetail(session, await CanCommentAsync(actor, session, ct)) with
        {
            Attempts = ToAttempts([.. attempts]),
            ClassName = assignment?.Class.Name,
            CourseName = assignment?.Class.Course?.Name,
            AssignedBy = assignment?.AssignedBy.FullName,
            CommentedBy = session.CommentedBy?.FullName,
            CommentedAt = session.CommentedAt,
            TimePct = own?.TimePct,
            Level = own is null ? null : rules.Of(session.Outcome is SessionOutcome.Passed or SessionOutcome.Completed, session.Score),
            TimeRating = rules.Time(own?.TimePct),
        };
    }

    private async Task<ProficiencyRules> Rules(CancellationToken ct) => ProficiencyRules.From(await settings.ListScoreRulesAsync(ct));

    public async Task<SessionTrackDto> GetTrackAsync(Guid actorId, Guid sessionId, int everyNth, CancellationToken ct = default)
    {
        if (everyNth < 1)
            throw new AppException(ErrorCodes.ValidationFailed, "Bước lấy mẫu phải từ 1") { Details = [new ErrorDetail("everyNth", "Phải từ 1")] };
        var actor = await ActorAsync(actorId, ct);
        var session = await results.GetSessionDetailAsync(sessionId, ct) ?? throw SessionNotFound();
        await EnsureCanViewAsync(actor, session, ct);

        var samples = (await results.ListTelemetryAsync(sessionId, ct))
            .SelectMany(batch => JsonSerializer.Deserialize<List<TelemetrySampleDto>>(batch.Samples, Json) ?? [])
            .Where((_, i) => i % everyNth == 0).ToList();
        return new SessionTrackDto(sessionId, samples);
    }

    public async Task<SessionSummaryDto> CommentAsync(Guid actorId, Guid sessionId, CommentSessionRequest request, CancellationToken ct = default)
    {
        await commentValidator.EnsureValidAsync(request, ct);
        var actor = await ActorAsync(actorId, ct);
        var session = await results.GetSessionForUpdateAsync(sessionId, ct) ?? throw SessionNotFound();
        // BR-18: dữ liệu phiên chỉ đọc. Nhận xét chỉ cho kết quả bài giao, và chỉ người đã giao bài đó cho lớp của học viên (Duy 27/11)
        if (!await CanCommentAsync(actor, session, ct))
            throw new AppException(ErrorCodes.Forbidden,
                session.Mode == EnrollmentType.Assigned
                    ? "Chỉ giảng viên đã giao bài này mới nhận xét được kết quả"
                    : "Chỉ kết quả bài giao mới có nhận xét của giảng viên", AppErrorKind.Forbidden);

        var comment = request.Comment.Trim();
        session.InstructorComment = comment.Length == 0 ? null : comment;
        // ai nhận xét, lúc nào (W-11 bài đã giao, W-13); xoá nhận xét thì xoá luôn
        session.CommentedById = session.InstructorComment is null ? null : actor.Id;
        session.CommentedAt = session.InstructorComment is null ? null : clock.GetUtcNow();
        await uow.SaveChangesAsync(ct);
        return ToSummary(session);
    }

    // ───────────────────────────── học viên đang tập (W-12)

    public async Task<IReadOnlyList<InProgressSessionDto>> ListInProgressAsync(Guid actorId, Guid? classId, CancellationToken ct = default)
    {
        var actor = await ActorAsync(actorId, ct);
        var instructorId = await ScopeAsync(actor, classId, ct);
        IReadOnlyCollection<Guid>? userIds = null;
        if (instructorId is not null || classId is not null)
        {
            userIds = await results.ListTraineeIdsAsync(instructorId, classId, ct);
            if (userIds.Count == 0) return [];
        }
        // Giảng viên chỉ thấy học viên đang làm bài giao (không thấy lượt tự luyện ngoài lớp); lọc trong truy vấn để giới hạn số dòng không cắt mất phiên bài giao
        var sessions = await results.ListSessionsAsync(userIds, SessionOutcome.InProgress, endedOnly: false, traineesOnly: true, InProgressLimit,
            instructorId is null ? null : EnrollmentType.Assigned, ct);
        return [.. sessions.Select(s =>
        {
            var stage = s.CurrentStage ?? 1;
            var scenario = s.Enrollment.Version.Stages.FirstOrDefault(st => st.StageNumber == stage)?.Scenario ?? FirstStage(s.Enrollment.Version)?.Scenario;
            return new InProgressSessionDto(s.Id, s.Enrollment.User.Username, s.Enrollment.User.FullName, s.Mode, s.Enrollment.Version.Exercise.Name,
                scenario?.Code, stage, s.StartedAt, s.LastHeartbeatAt ?? s.StartedAt, s.ElapsedSec);
        })];
    }

    // ───────────────────────────── kết quả theo bài giao (W-12, SRS 3.13.2)

    public async Task<TraineeResultPageDto> ListResultsAsync(Guid actorId, ListResultsRequest request, CancellationToken ct = default)
    {
        var sort = ParseSort(request.Sort);
        var actor = await ActorAsync(actorId, ct);
        var rows = await BuildRowsAsync(actor, request.Filter, ct);
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);
        var sorted = Sort(rows.Select(r => r.Dto), sort);
        return new TraineeResultPageDto([.. sorted.Skip((page - 1) * pageSize).Take(pageSize)], rows.Count, page, pageSize);
    }

    public async Task<ResultSummaryDto> GetSummaryAsync(Guid actorId, ResultFilter filter, CancellationToken ct = default)
    {
        var actor = await ActorAsync(actorId, ct);
        var rows = await BuildRowsAsync(actor, filter, ct);
        var scored = rows.Where(r => r.Dto.BestScore is not null).Select(r => (decimal)r.Dto.BestScore!.Value).ToList();
        var passRates = rows.GroupBy(r => r.Dto.ExerciseId)
            .Select(g => new ExercisePassRateDto(g.Key, g.First().Dto.ExerciseName,
                // bài học (LEARN) không có đạt / chưa đạt: hoàn thành (COMPLETED) tính là đạt, nếu không tỉ lệ của bài học luôn 0 %
                Math.Round((decimal)g.Count(r => r.Dto.Status is EnrollmentStatus.Passed or EnrollmentStatus.Completed) / g.Count(), 4)))
            .OrderBy(p => p.ExerciseName, StringComparer.OrdinalIgnoreCase).ToList();
        // Một enrollment có thể xuất hiện ở hai dòng (học viên ở hai lớp cùng được giao một bài): chỉ đếm lỗi một lần
        var mistakes = rows.Where(r => r.EnrollmentId is not null).DistinctBy(r => r.EnrollmentId).SelectMany(r => r.Mistakes)
            .GroupBy(m => m.MistakeType, StringComparer.Ordinal)
            .Select(g => new MistakeFrequencyDto(g.Key, g.Sum(m => m.Count)))
            .OrderByDescending(m => m.Count).ThenBy(m => m.MistakeType, StringComparer.Ordinal).Take(SummaryMistakeCount).ToList();
        return new ResultSummaryDto(rows.Select(r => r.Dto.TraineeId).Distinct().Count(),
            scored.Count == 0 ? null : Math.Round(scored.Average(), 1), passRates, mistakes);
    }

    public async Task<ResultExport> ExportAsync(Guid actorId, ResultExportFormat format, ResultFilter filter, CancellationToken ct = default)
    {
        var actor = await ActorAsync(actorId, ct);
        var rows = await BuildRowsAsync(actor, filter, ct);
        if (rows.Count > MaxExportRows)
            throw new AppException(ErrorCodes.ExportTooLarge, $"Quá {MaxExportRows:N0} dòng, hãy thu hẹp bộ lọc", AppErrorKind.BusinessRule);

        var sorted = Sort(rows.Select(r => r.Dto), ParseSort(null)).ToList();
        var now = clock.GetUtcNow();
        var stamp = now.UtcDateTime.ToString("yyyyMMdd-HHmm", System.Globalization.CultureInfo.InvariantCulture);
        var file = format == ResultExportFormat.Pdf
            ? new ResultExport($"ket-qua-{stamp}.pdf", "application/pdf", ResultFileWriter.Pdf(sorted, Describe(filter), now))
            : new ResultExport($"ket-qua-{stamp}.csv", "text/csv", ResultFileWriter.Csv(sorted));

        audit.Record(actor, AuditActions.ResultsExported, "RESULT", null, new
        {
            format = format.ToString().ToUpperInvariant(),
            rowCount = sorted.Count,
            filter = new { filter.ClassId, filter.TraineeId, filter.ExerciseId, outcome = filter.Outcome is { } o ? JsonNamingPolicy.SnakeCaseUpper.ConvertName(o.ToString()) : null, filter.From, filter.To },
        });
        await uow.SaveChangesAsync(ct);
        return file;
    }

    public async Task<ClassProgressDto> GetClassProgressAsync(Guid actorId, Guid classId, CancellationToken ct = default)
    {
        var actor = await ActorAsync(actorId, ct);
        var instructorId = await ScopeAsync(actor, classId, ct);
        var className = await results.GetClassNameAsync(classId, ct) ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy lớp", AppErrorKind.NotFound);

        // Cột: bài giao chưa huỷ, cũ trước (thứ tự giảng viên giao). Ô: dòng W-12 của lớp (cùng cách tính điểm theo bài giao).
        var assignments = (await results.ListAssignmentsAsync(instructorId, classId, null, ct)).OrderBy(a => a.CreatedAt).ThenBy(a => a.Id).ToList();
        var rows = assignments.Count == 0 ? [] : await ClassRowsAsync(instructorId, new ResultFilter(ClassId: classId), ct);
        var rules = await Rules(ct);
        var now = clock.GetUtcNow();
        var byCell = rows.Where(r => r.Dto.AssignmentId is not null).ToDictionary(r => (r.Dto.TraineeId, r.Dto.AssignmentId!.Value), r => r.Dto);

        var members = (await results.ListMembersAsync([classId], ct)).Where(m => m.User.Role == UserRole.Trainee)
            .OrderBy(m => m.User.FullName, StringComparer.CurrentCultureIgnoreCase).ThenBy(m => m.User.Username, StringComparer.OrdinalIgnoreCase).ToList();
        // Bài tự làm ngoài lớp: chỉ đếm số bài (Duy 12/12 — giảng viên biết học viên đã làm bao nhiêu bài), không lộ điểm / phiên
        var self = members.Count == 0 ? [] : await results.ListSelfEnrollmentsAsync([.. members.Select(m => m.UserId)], null, ct);
        var selfCount = self.GroupBy(e => e.UserId).ToDictionary(g => g.Key, g => (
            Learn: g.Where(e => e.EnrollmentType == EnrollmentType.Learn).Select(e => e.Version.ExerciseId).Distinct().Count(),
            Practice: g.Where(e => e.EnrollmentType == EnrollmentType.Practice).Select(e => e.Version.ExerciseId).Distinct().Count()));

        var trainees = members.Select(m =>
        {
            var cells = assignments.Select(a => byCell.TryGetValue((m.UserId, a.Id), out var d)
                ? new ProgressCellDto(a.Id, d.Status, d.AttemptCount, d.BestScore, d.Late, d.LastAttemptAt, d.BestSessionId, d.LastSessionId,
                    rules.Of(IsPassed(d.Status), d.BestScore), d.TimePct, rules.Time(d.TimePct))
                : new ProgressCellDto(a.Id, EnrollmentStatus.NotStarted, 0, null, false, null, null, null)).ToList();
            // Hoàng 19/12: xếp loại tổng kết theo điểm trung bình (trọng số bài giao); bài quá hạn hoặc đã đóng mà chưa làm tính 0 điểm.
            // Thời gian xếp riêng (Nhanh / Đúng giờ / Chậm), không ảnh hưởng xếp loại điểm.
            var average = Weighted(cells.Select((c, i) => (c.AttemptCount == 0 && Missed(assignments[i], now) ? 0m : (decimal?)c.Score, assignments[i].Weight)));
            var time = Weighted(cells.Select((c, i) => (c.TimePct, assignments[i].Weight)));
            var level = rules.Summary(average);
            var counts = selfCount.GetValueOrDefault(m.UserId);
            return new ProgressTraineeDto(m.UserId, m.User.Username, m.User.FullName, cells.Count, cells.Count(c => c.AttemptCount > 0),
                cells.Count(c => IsPassed(c.Status)), average, cells.Max(c => c.LastAttemptAt), counts.Learn, counts.Practice, cells,
                level, time, rules.Time(time));
        }).ToList();

        var exercises = assignments.Select((a, i) =>
        {
            var column = trainees.Select(t => t.Cells[i]).ToList();
            var scored = column.Where(c => c.Score is not null).Select(c => (decimal)c.Score!.Value).ToList();
            return new ProgressExerciseDto(a.Id, a.Version.ExerciseId, a.Version.Exercise.Name, a.Version.VersionNumber, a.DueAt, a.Status, a.CreatedAt,
                column.Count(c => c.AttemptCount > 0), column.Count(c => IsPassed(c.Status)), scored.Count == 0 ? null : Math.Round(scored.Average(), 1), a.Weight);
        }).ToList();
        var summary = new ClassSummaryDto(trainees.Count, assignments.Count,
            trainees.Count(t => t.AssignedCount > 0 && t.AttemptedCount == t.AssignedCount), trainees.Count(t => t.AssignedCount > 0 && t.PassedCount == t.AssignedCount),
            Weighted(trainees.SelectMany(t => t.Cells.Select((c, i) => ((decimal?)c.Score, assignments[i].Weight)))), LevelCountsDto.Of(trainees.Select(t => t.Level)));
        return new ClassProgressDto(classId, className, exercises, trainees, summary);
    }

    /// <summary>Bài giao học viên đã lỡ: quá hạn không cho làm trễ, hoặc đã đóng.</summary>
    private static bool Missed(ClassExercise a, DateTimeOffset now) =>
        a.Status == ClassExerciseStatus.Closed || (a.DueAt is { } due && due < now && !a.AllowLate);

    /// <summary>Trung bình có trọng số trên các giá trị có mặt, 1 số lẻ; không có giá trị nào thì null.</summary>
    internal static decimal? Weighted(IEnumerable<(decimal? Value, short Weight)> values)
    {
        var list = values.Where(v => v.Value is not null).ToList();
        return list.Count == 0 ? null : Math.Round(list.Sum(v => v.Value!.Value * v.Weight) / list.Sum(v => v.Weight), 1);
    }

    public async Task<ResultExport> ExportClassReportAsync(Guid actorId, Guid classId, ResultExportFormat format, CancellationToken ct = default)
    {
        var actor = await ActorAsync(actorId, ct);
        var progress = await GetClassProgressAsync(actorId, classId, ct);
        var now = clock.GetUtcNow();
        var stamp = now.UtcDateTime.ToString("yyyyMMdd-HHmm", System.Globalization.CultureInfo.InvariantCulture);
        var file = format == ResultExportFormat.Pdf
            ? new ResultExport($"tong-ket-lop-{stamp}.pdf", "application/pdf", ClassReportWriter.Pdf(progress, now))
            : new ResultExport($"tong-ket-lop-{stamp}.csv", "text/csv", ClassReportWriter.Csv(progress));
        audit.Record(actor, AuditActions.ResultsExported, "CLASS", classId.ToString(),
            new { format = format.ToString().ToUpperInvariant(), rowCount = progress.Trainees.Count, Class = progress.ClassName });
        await uow.SaveChangesAsync(ct);
        return file;
    }

    // bài học (LEARN) không có đạt / chưa đạt: hoàn thành tính là đạt, như tỉ lệ đạt của W-12
    private static bool IsPassed(EnrollmentStatus s) => s is EnrollmentStatus.Passed or EnrollmentStatus.Completed;

    private sealed record ResultRow(TraineeResultDto Dto, Guid? EnrollmentId, IReadOnlyList<MistakeCount> Mistakes);

    /// <summary>
    /// Dòng W-12: bài giao qua lớp (<see cref="ClassRowsAsync"/>) và — khi không lọc theo lớp — bài tự luyện ngoài lớp
    /// (<see cref="SelfRowsAsync"/>: Học quy trình, Luyện tập). Mỗi dòng kèm phiên gần nhất để mở W-13.
    /// </summary>
    private async Task<List<ResultRow>> BuildRowsAsync(User actor, ResultFilter filter, CancellationToken ct)
    {
        ValidatePeriod(filter);
        var instructorId = await ScopeAsync(actor, filter.ClassId, ct);
        var rows = new List<ResultRow>();
        var rules = await Rules(ct);
        if (filter.Source != ResultSource.Self) rows.AddRange(await ClassRowsAsync(instructorId, filter, ct));
        // Duy 27/11: giảng viên chỉ thấy kết quả bài mình giao cho lớp mình; tự luyện ngoài lớp chỉ Training Manager xem
        if (filter.Source != ResultSource.Class && filter.ClassId is null && instructorId is null) rows.AddRange(await SelfRowsAsync(instructorId, filter, ct));

        // Dòng bài giao đã có phiên gần nhất / tính điểm theo mốc giao của lớp (ClassRowsAsync); dòng tự luyện tính trên mọi lượt
        var self = rows.Where(r => r.Dto.Kind != EnrollmentType.Assigned).Select(r => r.EnrollmentId).OfType<Guid>().Distinct().ToList();
        if (self.Count == 0) return Rated(rows);
        var attempts = (await results.ListAttemptsAsync(self, ct)).GroupBy(a => a.EnrollmentId).ToDictionary(g => g.Key, g => g.ToList());
        return Rated(rows.Select(r => r.Dto.Kind != EnrollmentType.Assigned && r.EnrollmentId is { } id && attempts.TryGetValue(id, out var list)
            ? r with { Dto = r.Dto with { LastSessionId = list[^1].SessionId, BestSessionId = AttemptStats.Best(list)?.SessionId, TimePct = AttemptStats.Best(list)?.TimePct } } : r));

        List<ResultRow> Rated(IEnumerable<ResultRow> all) =>
            [.. all.Select(r => r with { Dto = r.Dto with { Level = rules.Of(IsPassed(r.Dto.Status), r.Dto.BestScore), TimeRating = rules.Time(r.Dto.TimePct) } })];
    }

    private static List<SessionAttemptDto> ToAttempts(IReadOnlyList<SessionAttempt> list)
    {
        var best = AttemptStats.Best(list);
        return [.. list.Select((a, i) => new SessionAttemptDto(a.SessionId, i + 1, a.Score, a.Outcome, a.StartedAt, a.EndedAt, a.Late, a.HasComment,
            a.SessionId == best?.SessionId, i == list.Count - 1))];
    }

    /// <summary>Mỗi dòng = một học viên của lớp × một bài giao của lớp đó; số liệu lấy từ enrollment ASSIGNED dùng chung (BR-27).</summary>
    private async Task<List<ResultRow>> ClassRowsAsync(Guid? instructorId, ResultFilter filter, CancellationToken ct)
    {
        var assignments = await results.ListAssignmentsAsync(instructorId, filter.ClassId, filter.ExerciseId, ct);
        if (assignments.Count == 0) return [];

        var members = (await results.ListMembersAsync([.. assignments.Select(a => a.ClassId).Distinct()], ct))
            .Where(m => m.User.Role == UserRole.Trainee && (filter.TraineeId is null || m.UserId == filter.TraineeId))
            .ToLookup(m => m.ClassId);
        var userIds = members.SelectMany(g => g).Select(m => m.UserId).Distinct().ToList();
        var versionIds = assignments.Select(a => a.VersionId).Distinct().ToList();
        var enrollments = userIds.Count == 0 ? [] : (await results.ListAssignedEnrollmentsAsync(versionIds, userIds, ct))
            .ToDictionary(e => (e.UserId, e.VersionId));
        var enrollmentIds = enrollments.Values.Select(e => e.Id).ToList();
        var attempts = enrollmentIds.Count == 0 ? Enumerable.Empty<SessionAttempt>().ToLookup(x => x.EnrollmentId)
            : (await results.ListAttemptsAsync(enrollmentIds, ct)).ToLookup(x => x.EnrollmentId);
        // Lỗi đếm theo từng bài giao (lượt của lớp khác / trước khi lớp giao bài không thuộc lớp này)
        var mistakesByAssignment = new Dictionary<Guid, ILookup<Guid, MistakeCount>>();

        var rows = new List<ResultRow>();
        foreach (var a in assignments)
            foreach (var m in members[a.ClassId])
            {
                var e = enrollments.GetValueOrDefault((m.UserId, a.VersionId));
                var s = e is null ? AttemptStats.None : AttemptStats.Of(attempts[e.Id], a, m.JoinedAt);
                // Nhận xét mới nhất trong các lượt của lớp này (W-11 bài đã giao — Duy 28/11)
                var commented = e is null ? null : AttemptStats.For(attempts[e.Id], a, m.JoinedAt).Where(x => x.HasComment)
                    .OrderBy(x => x.CommentedAt ?? x.StartedAt).LastOrDefault();
                if (filter.Outcome is not null && s.Status != filter.Outcome) continue;
                // Khoảng thời gian lọc theo lần làm gần nhất; học viên chưa làm lần nào bị bỏ khi có khoảng thời gian
                if ((filter.From is not null || filter.To is not null)
                    && (s.LastAttemptAt is not { } last || (filter.From is not null && last < filter.From) || (filter.To is not null && last > filter.To)))
                    continue;
                List<MistakeCount> own = [];
                if (e is not null && s.Count > 0)
                {
                    var from = filter.From is { } f && f > a.CreatedAt ? f : a.CreatedAt;
                    if (!mistakesByAssignment.TryGetValue(a.Id, out var lookup))
                        mistakesByAssignment[a.Id] = lookup = (await results.CountMistakesAsync(enrollmentIds, from, filter.To, a.Id, ct)).ToLookup(x => x.EnrollmentId);
                    own = [.. lookup[e.Id]];
                    // Có lượt từ lần vào lớp trước: đếm lại lỗi chỉ của các lượt lần này
                    var current = AttemptStats.For(attempts[e.Id], a, m.JoinedAt).ToList();
                    if (current.Count < AttemptStats.For(attempts[e.Id], a).Count())
                    {
                        var first = current.Min(x => x.StartedAt);
                        own = await results.CountMistakesAsync([e.Id], first > from ? first : from, filter.To, a.Id, ct);
                    }
                }
                var frequent = own.OrderByDescending(x => x.Count).ThenBy(x => x.MistakeType, StringComparer.Ordinal)
                    .Take(RowMistakeCount).Select(x => x.MistakeType).ToList();
                rows.Add(new ResultRow(new TraineeResultDto(m.UserId, m.User.Username, m.User.FullName, a.Class.Name, a.Version.ExerciseId,
                    a.Version.Exercise.Name, a.Id, s.Status, s.Count, s.BestScore, s.Late, s.LastAttemptAt, frequent,
                    LastSessionId: s.LastSessionId, BestSessionId: s.BestSessionId)
                {
                    LatestComment = commented?.Comment,
                    CommentedBy = commented?.CommentedBy,
                    CommentedAt = commented?.CommentedAt,
                    CommentedSessionId = commented?.SessionId,
                    TimePct = s.TimePct,
                }, e?.Id, own));
            }
        return rows;
    }

    /// <summary>
    /// Tự luyện ngoài lớp: enrollment LEARN / PRACTICE đã làm ít nhất một lần. Chỉ Training Manager xem (Duy 27/11: giảng viên
    /// chỉ thấy bài mình giao). Một dòng = học viên × phiên bản bài (bài định sẵn lên phiên bản mới thì thành dòng mới).
    /// </summary>
    private async Task<List<ResultRow>> SelfRowsAsync(Guid? instructorId, ResultFilter filter, CancellationToken ct)
    {
        IReadOnlyCollection<Guid>? userIds = instructorId is null ? null : await results.ListTraineeIdsAsync(instructorId, null, ct);
        if (filter.TraineeId is { } trainee) userIds = userIds is null || userIds.Contains(trainee) ? [trainee] : [];
        if (userIds is { Count: 0 }) return [];

        var enrollments = (await results.ListSelfEnrollmentsAsync(userIds, filter.ExerciseId, ct))
            .Where(e => (filter.Outcome is null || e.Status == filter.Outcome)
                && (filter.From is null || e.LastAttemptAt >= filter.From) && (filter.To is null || e.LastAttemptAt <= filter.To))
            .ToList();
        if (enrollments.Count == 0) return [];
        var mistakes = (await results.CountMistakesAsync([.. enrollments.Select(e => e.Id)], filter.From, filter.To, ct: ct)).ToLookup(m => m.EnrollmentId);
        return [.. enrollments.Select(e =>
        {
            var own = mistakes[e.Id].ToList();
            var frequent = own.OrderByDescending(x => x.Count).ThenBy(x => x.MistakeType, StringComparer.Ordinal)
                .Take(RowMistakeCount).Select(x => x.MistakeType).ToList();
            return new ResultRow(new TraineeResultDto(e.UserId, e.User.Username, e.User.FullName, null, e.Version.ExerciseId, e.Version.Exercise.Name,
                null, e.Status, e.AttemptCount, e.BestScore, e.Late, e.LastAttemptAt, frequent, e.EnrollmentType), e.Id, own);
        })];
    }

    private static void ValidatePeriod(ResultFilter filter)
    {
        // MSG-31: kết thúc không trước ngày bắt đầu
        if (filter.From is { } from && filter.To is { } to && to < from)
            throw new AppException(ErrorCodes.ValidationFailed, "Bộ lọc không hợp lệ") { Details = [new ErrorDetail("to", "Ngày kết thúc phải sau ngày bắt đầu")] };
    }

    private static List<(Func<TraineeResultDto, object?> Key, bool Descending)> ParseSort(string? sort)
    {
        var parts = string.IsNullOrWhiteSpace(sort) ? ["className", "traineeName", "exerciseName"]
            : sort.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var keys = new List<(Func<TraineeResultDto, object?>, bool)>();
        foreach (var part in parts)
        {
            var descending = part.StartsWith('-');
            var name = descending ? part[1..] : part;
            if (!SortKeys.TryGetValue(name, out var key))
                throw new AppException(ErrorCodes.ValidationFailed, "Bộ lọc không hợp lệ") { Details = [new ErrorDetail("sort", $"Không sắp xếp được theo {name}")] };
            keys.Add((key, descending));
        }
        return keys;
    }

    private static IEnumerable<TraineeResultDto> Sort(IEnumerable<TraineeResultDto> rows, List<(Func<TraineeResultDto, object?> Key, bool Descending)> keys)
    {
        IOrderedEnumerable<TraineeResultDto>? ordered = null;
        foreach (var (key, descending) in keys)
            ordered = ordered is null
                ? descending ? rows.OrderByDescending(key, SortComparer.Instance) : rows.OrderBy(key, SortComparer.Instance)
                : descending ? ordered.ThenByDescending(key, SortComparer.Instance) : ordered.ThenBy(key, SortComparer.Instance);
        // Thứ tự ổn định giữa các trang
        return ordered!.ThenBy(r => r.TraineeId).ThenBy(r => r.AssignmentId).ThenBy(r => r.ExerciseId).ThenBy(r => r.Kind);
    }

    /// <summary>Chuỗi so không phân biệt hoa thường; giá trị null đứng trước (nên đứng cuối khi sắp giảm dần).</summary>
    private sealed class SortComparer : IComparer<object?>
    {
        public static readonly SortComparer Instance = new();

        public int Compare(object? x, object? y) => (x, y) switch
        {
            (null, null) => 0,
            (null, _) => -1,
            (_, null) => 1,
            (string a, string b) => StringComparer.OrdinalIgnoreCase.Compare(a, b),
            _ => Comparer<object>.Default.Compare(x, y),
        };
    }

    private static string Describe(ResultFilter f)
    {
        var parts = new List<string>();
        if (f.ClassId is not null) parts.Add("theo lớp");
        if (f.ClassId is null && f.Source == ResultSource.Class) parts.Add("chỉ bài giao qua lớp");
        if (f.Source == ResultSource.Self) parts.Add("chỉ tự luyện ngoài lớp");
        if (f.TraineeId is not null) parts.Add("theo học viên");
        if (f.ExerciseId is not null) parts.Add("theo bài");
        if (f.From is not null || f.To is not null) parts.Add($"lần làm gần nhất {f.From?.UtcDateTime:yyyy-MM-dd} – {f.To?.UtcDateTime:yyyy-MM-dd}");
        return parts.Count == 0 ? "Mọi kết quả trong phạm vi được xem" : "Lọc " + string.Join(", ", parts);
    }

    // ───────────────────────────── phạm vi (BR-11)

    private async Task<User> ActorAsync(Guid actorId, CancellationToken ct) =>
        await users.GetByIdAsync(actorId, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Phiên đăng nhập không hợp lệ", AppErrorKind.Unauthorized);

    /// <summary>
    /// Phạm vi lớp của người xem W-12: giảng viên = các lớp của mình (trả id giảng viên), Training Manager = mọi lớp (null).
    /// Lọc theo lớp của người khác → 403 (MSG-30).
    /// </summary>
    private async Task<Guid?> ScopeAsync(User actor, Guid? classId, CancellationToken ct)
    {
        if (actor.Role is not (UserRole.Instructor or UserRole.TrainingManager)) throw OutsideClass();
        if (classId is { } id)
        {
            var owner = await results.GetClassInstructorIdAsync(id, ct)
                ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy lớp", AppErrorKind.NotFound);
            if (actor.Role == UserRole.Instructor && owner != actor.Id) throw OutsideClass();
        }
        return actor.Role == UserRole.Instructor ? actor.Id : null;
    }

    private async Task EnsureCanViewAsync(User actor, TrainingSession session, CancellationToken ct)
    {
        if (session.Enrollment.UserId == actor.Id || actor.Role == UserRole.TrainingManager) return;
        // Giảng viên: chỉ phiên bài giao của học viên lớp mình (lượt tự luyện ngoài lớp chỉ Training Manager xem — Duy 27/11)
        if (actor.Role == UserRole.Instructor && session.Mode == EnrollmentType.Assigned
            && await results.IsInInstructorClassAsync(actor.Id, session.Enrollment.UserId, ct)) return;
        throw OutsideClass();
    }

    /// <summary>Phiên bài giao (ASSIGNED) và người xem chính là người đã giao phiên bản bài đó cho lớp có học viên này.</summary>
    private async Task<bool> CanCommentAsync(User actor, TrainingSession session, CancellationToken ct) =>
        session.Mode == EnrollmentType.Assigned
        && actor.Role is UserRole.Instructor or UserRole.TrainingManager
        && (session.ClassExerciseId is { } assignmentId
            // Phiên gắn bài giao: chỉ người giao bài đó cho lớp đó (Duy 28/11 — mỗi lớp nhận xét lượt của lớp mình)
            ? (await results.ListTraineeAssignmentsAsync(session.Enrollment.UserId, session.Enrollment.VersionId, ct))
                .Any(a => a.Id == assignmentId && a.AssignedById == actor.Id)
            : await results.IsAssignedByAsync(actor.Id, session.Enrollment.UserId, session.Enrollment.VersionId, ct));

    private static AppException OutsideClass() =>
        new(ErrorCodes.Forbidden, "Bạn không có quyền xem dữ liệu ngoài lớp của mình", AppErrorKind.Forbidden);

    private static AppException SessionNotFound() => new(ErrorCodes.NotFound, "Không tìm thấy phiên tập", AppErrorKind.NotFound);

    // ───────────────────────────── ánh xạ

    private static ExerciseStage? FirstStage(ExerciseVersion version) => version.Stages.OrderBy(st => st.StageNumber).FirstOrDefault();

    internal static SessionSummaryDto ToSummary(TrainingSession s) =>
        new(s.Id, s.Mode, s.Enrollment.User?.Username, s.Enrollment.Version?.Exercise?.Name,
            s.Enrollment.Version is null ? null : FirstStage(s.Enrollment.Version)?.Scenario?.Code,
            s.StartedAt, s.EndedAt, s.Outcome, s.Score, s.Late, s.InstructorComment);

    private static SessionDetailDto ToDetail(TrainingSession s, bool canComment)
    {
        var summary = ToSummary(s);
        var versionStages = s.Enrollment.Version.Stages.ToDictionary(st => (int)st.StageNumber);
        var stages = s.Stages.OrderBy(st => st.StageNumber).Select(st =>
        {
            var definition = versionStages.GetValueOrDefault(st.StageNumber);
            var steps = st.Steps.OrderBy(p => p.Step.StepOrder)
                .Select(p => new StepProgressRecord(p.Step.StepOrder, ToState(p.State), p.PerformedAtSec)).ToList();
            var violations = st.Violations.OrderBy(v => v.AtSec).Select(ToViolation).ToList();
            return new SessionDetailStageDto(st.StageNumber, st.ScenarioId, definition?.Scenario?.Code, st.FaultInjected, st.FaultTriggeredAtSec,
                st.WeatherPresetId, st.WeatherChangedAtSec, [], null, steps, violations, st.Score ?? 0, st.Outcome ?? StageOutcome.Failed, st.Entry,
                st.StartedAtSec, st.DurationSec, definition?.Scenario?.EstimatedMinutes);
        }).ToList();
        return new SessionDetailDto(summary.SessionId, summary.Mode, summary.TraineeUsername, summary.ExerciseName, summary.ScenarioCode,
            summary.StartedAt, summary.EndedAt, summary.Outcome, summary.Score, summary.Late, summary.InstructorComment, s.TimeOfDay,
            s.WeatherPreset?.Name, s.ReactionTimeSec, s.ClientVersion, s.Enrollment.VersionId, stages, canComment)
        {
            TimeLimitMin = s.Enrollment.Version.TimeLimitMin,
            PlannedStages = [.. versionStages.Values.OrderBy(st => st.StageNumber).Select(st => new PlannedStageDto(st.StageNumber, st.Scenario?.Code, st.Weight))],
            GroupWeights = AGVS.BLL.Modules.Exercises.WeightMath.Read(s.Enrollment.Version.GroupWeights),
        };
    }

    private static StepProgressState ToState(StepState state) => state switch
    {
        StepState.Completed => StepProgressState.DoneInOrder,
        StepState.OutOfOrder => StepProgressState.DoneOutOfOrder,
        StepState.Explained => StepProgressState.Explained,
        _ => StepProgressState.Skipped,
    };

    /// <summary>Chi tiết phụ của vi phạm (cột detail jsonb, ghi lúc nộp phiên).</summary>
    private sealed record ViolationDetail(string? CollisionObject, decimal? SpeedKmh, decimal? DeviationM, decimal? ReactionTimeSec, int? StepOrder);

    private static readonly JsonSerializerOptions DetailJson = new() { PropertyNameCaseInsensitive = true };

    private static SessionViolationDto ToViolation(ViolationEvent v)
    {
        ViolationDetail? detail = null;
        if (!string.IsNullOrWhiteSpace(v.Detail))
        {
            try { detail = JsonSerializer.Deserialize<ViolationDetail>(v.Detail, DetailJson); }
            catch (JsonException) { /* dữ liệu cũ khác dạng: bỏ phần chi tiết phụ */ }
        }
        return new SessionViolationDto(v.AtSec, v.X, v.Z, v.MistakeType, v.Severity, v.Rule is null ? -1 : v.Rule.RuleOrder - 1, null,
            detail?.CollisionObject, detail?.SpeedKmh, detail?.DeviationM, detail?.ReactionTimeSec, detail?.StepOrder, v.Penalty,
            v.Rule?.FeedbackMessage);
    }
}
