using System.Text.Json;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Exercises;
using AGVS.BLL.Modules.Results;
using AGVS.BLL.Modules.Sessions.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using FluentValidation;

namespace AGVS.BLL.Modules.Sessions;

/// <summary>
/// Phiên tập từ Simulation Client (SRS 3.12.10; WF-03, WF-04; SDD §6.2 – 6.3): đăng ký IN_PROGRESS, heartbeat, telemetry và nộp bản ghi cuối.
/// Backend chấm lại điểm (BR-17, NFR-26), lưu phiên + giai đoạn + bước + vi phạm + enrollment trong một transaction (BR-18a) theo sessionId
/// do client sinh nên gửi lại không nhân đôi (NFR-11). Phiên đã nhận là bất biến (BR-18), trừ khi nó vừa bị đóng ABORTED do mất heartbeat (BR-41).
/// </summary>
public interface ISessionService
{
    Task<(SessionStartedDto Session, bool Created)> StartAsync(Guid userId, StartSessionRequest request, CancellationToken ct = default);
    Task HeartbeatAsync(Guid userId, Guid sessionId, SessionHeartbeat request, CancellationToken ct = default);
    Task UploadTelemetryAsync(Guid userId, Guid sessionId, TelemetryBatch batch, CancellationToken ct = default);
    Task<(SessionResultDto Result, bool Created)> SubmitAsync(Guid userId, SessionRecord record, CancellationToken ct = default);
    /// <summary>Đóng ABORTED (0 điểm) các phiên IN_PROGRESS không có heartbeat quá 10 phút; trả số phiên đã đóng (BR-41).</summary>
    Task<int> AbortStaleSessionsAsync(CancellationToken ct = default);
}

public sealed class SessionService(
    ISessionRepository sessions,
    IExerciseRepository exercises,
    IClassRepository classes,
    ISettingsRepository settings,
    IUserRepository users,
    IUnitOfWork uow,
    IValidator<StartSessionRequest> startValidator,
    IValidator<SessionRecord> recordValidator,
    TimeProvider clock) : ISessionService
{
    /// <summary>Không có heartbeat quá khoảng này thì đóng phiên ABORTED (BR-41).</summary>
    public static readonly TimeSpan StaleAfter = TimeSpan.FromMinutes(10);
    public const string HeartbeatLost = "HEARTBEAT_LOST";
    public const int MaxSamplesPerBatch = 1500;
    private const int StaleBatchSize = 500;

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    // ───────────────────────────── bắt đầu, heartbeat, telemetry

    public async Task<(SessionStartedDto Session, bool Created)> StartAsync(Guid userId, StartSessionRequest request, CancellationToken ct = default)
    {
        await startValidator.EnsureValidAsync(request, ct);
        var user = await LoadUser(userId, ct);
        if (await sessions.GetSessionAsync(request.SessionId, ct) is { } existing)
            return (ToStarted(OwnedBy(existing, user)), false); // gửi lại cùng sessionId: không tạo trùng

        var now = clock.GetUtcNow();
        var (enrollment, assignment) = await Resolve(user, request.Mode, request.ExerciseVersionId, request.AssignmentId, ct);
        var session = new TrainingSession
        {
            Id = request.SessionId,
            EnrollmentId = enrollment.Id,
            Enrollment = enrollment,
            WeatherPresetId = request.WeatherPresetId,
            Mode = request.Mode,
            StartedAt = request.StartedAt,
            LastHeartbeatAt = now,
            TimeOfDay = request.TimeOfDay,
            Outcome = SessionOutcome.InProgress,
            ClientVersion = request.ClientVersion.Trim(),
            Late = IsLate(assignment, now),
            ClassExerciseId = assignment?.Id,
        };
        sessions.Add(session);
        try
        {
            await uow.SaveChangesAsync(ct);
        }
        catch (UniqueViolationException)
        {
            // Hai yêu cầu cùng sessionId đến đồng thời: yêu cầu kia đã đăng ký phiên
            return (ToStarted(OwnedBy(await sessions.GetSessionAsync(request.SessionId, ct) ?? throw NotFound(), user)), false);
        }
        return (ToStarted(session), true);
    }

    public async Task HeartbeatAsync(Guid userId, Guid sessionId, SessionHeartbeat request, CancellationToken ct = default)
    {
        var session = await sessions.GetSessionAsync(sessionId, ct);
        if (session is null || session.Enrollment.UserId != userId) throw NotFound();
        if (request.CurrentStage < 1)
            throw new AppException(ErrorCodes.ValidationFailed, "Giai đoạn hiện tại phải từ 1") { Details = [new ErrorDetail("currentStage", "Phải từ 1")] };
        // Phiên đã đóng (nộp rồi hoặc bị đóng do mất heartbeat): client dừng gửi, bản ghi cuối vẫn nộp được (BR-41, BR-32)
        if (session.Outcome != SessionOutcome.InProgress)
            throw new AppException(ErrorCodes.InvalidState, "Phiên đã kết thúc", AppErrorKind.Conflict);

        session.LastHeartbeatAt = clock.GetUtcNow();
        session.CurrentStage = (short)Math.Min(request.CurrentStage, short.MaxValue);
        if (request.ElapsedSec is { } elapsed && elapsed >= 0) session.ElapsedSec = Math.Min(elapsed, 999999m);
        await uow.SaveChangesAsync(ct);
    }

    public async Task UploadTelemetryAsync(Guid userId, Guid sessionId, TelemetryBatch batch, CancellationToken ct = default)
    {
        var session = await sessions.GetSessionAsync(sessionId, ct);
        if (session is null || session.Enrollment.UserId != userId) throw NotFound();

        var errors = new List<ErrorDetail>();
        if (batch.SessionId != sessionId) errors.Add(new ErrorDetail("sessionId", "Phải trùng sessionId trên đường dẫn"));
        if (batch.Sequence < 0) errors.Add(new ErrorDetail("sequence", "Phải từ 0"));
        var samples = batch.Samples ?? [];
        if (batch.Samples is null || samples.Count > MaxSamplesPerBatch)
            errors.Add(new ErrorDetail("samples", $"Tối đa {MaxSamplesPerBatch} mẫu mỗi lô"));
        if (errors.Count > 0) throw new AppException(ErrorCodes.ValidationFailed, "Lô telemetry không hợp lệ") { Details = errors };

        // Khoá (sessionId, sequence): gửi lại lô đã nhận thì bỏ qua (NFR-11); lô có thể đến trước hoặc sau bản ghi cuối (BR-18a)
        if (await sessions.TelemetryExistsAsync(sessionId, batch.Sequence, ct)) return;
        sessions.Add(new SessionTelemetry
        {
            SessionId = sessionId,
            Sequence = batch.Sequence,
            Samples = JsonSerializer.Serialize(samples, Json),
            SampleCount = (short)samples.Count,
            ReceivedAt = clock.GetUtcNow(),
        });
        try
        {
            await uow.SaveChangesAsync(ct);
        }
        catch (UniqueViolationException)
        {
            // Lô cùng khoá vừa được yêu cầu khác lưu — coi như đã nhận
        }
    }

    // ───────────────────────────── nộp bản ghi cuối (BR-17, BR-18a)

    public async Task<(SessionResultDto Result, bool Created)> SubmitAsync(Guid userId, SessionRecord record, CancellationToken ct = default)
    {
        await recordValidator.EnsureValidAsync(record, ct);
        var user = await LoadUser(userId, ct);
        var existing = await sessions.GetSessionAsync(record.SessionId, ct);
        var replacingAborted = false;
        if (existing is not null)
        {
            OwnedBy(existing, user);
            if (existing.Outcome != SessionOutcome.InProgress)
            {
                // Phiên đã nhận là bất biến (BR-18): gửi lại trả đúng kết quả cũ. Ngoại lệ: phiên bị đóng do mất heartbeat — bản ghi tải lên sau thay kết quả (BR-41)
                if (existing is not { Outcome: SessionOutcome.Aborted, EndReason: HeartbeatLost }) return (ToResult(existing), false);
                replacingAborted = true;
            }
        }

        var version = await exercises.GetVersionAsync(record.ExerciseVersionId, ct) ?? throw Rejected("Không tìm thấy phiên bản bài");
        if (existing is not null && (existing.Enrollment.VersionId != version.Id || existing.Mode != record.Mode))
            throw Rejected("Bản ghi không khớp phiên đã đăng ký");
        if (record.EndedAt < record.StartedAt) throw Rejected("Thời điểm kết thúc trước thời điểm bắt đầu");
        ValidateStages(version, record);

        var scoreRules = (await settings.ListScoreRulesAsync(ct)).ToDictionary(r => r.RuleKey, StringComparer.OrdinalIgnoreCase);
        var score = SessionScorer.Evaluate(record.Mode, record.EndReason, version, record.Stages, scoreRules);

        ExerciseEnrollment enrollment;
        ClassExercise? assignment = null;
        TrainingSession session;
        var created = existing is null;
        if (existing is null)
        {
            (enrollment, assignment) = await Resolve(user, record.Mode, record.ExerciseVersionId, record.AssignmentId, ct);
            session = new TrainingSession
            {
                Id = record.SessionId,
                EnrollmentId = enrollment.Id,
                Enrollment = enrollment,
                Mode = record.Mode,
                StartedAt = record.StartedAt,
                ClientVersion = record.ClientVersion.Trim(),
                StartedOffline = record.StartedOffline,
                ClassExerciseId = assignment?.Id,
            };
        }
        else
        {
            session = existing;
            enrollment = existing.Enrollment;
            if (record.Mode == EnrollmentType.Assigned && record.AssignmentId is { } id) assignment = await classes.GetAssignmentAsync(id, ct);
            // Phiên bắt đầu trước khi có cột bài giao: gắn theo bản ghi nộp (chỉ khi bài giao đúng phiên bản của enrollment)
            if (session.ClassExerciseId is null && assignment?.VersionId == enrollment.VersionId) session.ClassExerciseId = assignment.Id;
            if (replacingAborted) sessions.RemoveStages(session);
        }

        session.EndedAt = record.EndedAt;
        session.Outcome = score.Outcome;
        session.EndReason = EndReasonCode(record.EndReason);
        session.Score = score.Score;
        session.ReactionTimeSec = record.ReactionTimeSec;
        session.TimeOfDay = record.TimeOfDay;
        session.WeatherPresetId = record.WeatherPresetId ?? session.WeatherPresetId;
        session.Late = IsLate(assignment, record.EndedAt);

        var stepIds = await sessions.StepIdsByScenarioAsync([.. version.Stages.Select(s => s.ScenarioId).Distinct()], ct);
        foreach (var scored in score.Stages)
        {
            var vStage = version.Stages.Single(s => s.StageNumber == scored.Source.StageNumber);
            var stage = BuildStage(session, vStage, scored, stepIds.GetValueOrDefault(vStage.ScenarioId));
            session.Stages.Add(stage);
            if (existing is not null) sessions.Add(stage); // phiên đang theo dõi: thêm tường minh để EF coi là bản ghi mới (khoá Guid đã đặt sẵn)
        }

        Aggregate(enrollment, session, score, record.EndedAt, newAttempt: !replacingAborted);
        if (created) sessions.Add(session);

        try
        {
            await uow.SaveChangesAsync(ct); // một transaction: phiên + giai đoạn + bước + vi phạm + enrollment (BR-18a)
        }
        catch (UniqueViolationException)
        {
            // Hai bản ghi cùng sessionId đến đồng thời: bản kia đã vào trước → trả kết quả của nó (NFR-11)
            var winner = await sessions.GetSessionAsync(record.SessionId, ct) ?? throw NotFound();
            return (ToResult(OwnedBy(winner, user)), false);
        }
        return (ToResult(session), created);
    }

    // ───────────────────────────── job đóng phiên mất heartbeat (BR-41, TC-ST-12)

    public async Task<int> AbortStaleSessionsAsync(CancellationToken ct = default)
    {
        var cutoff = clock.GetUtcNow() - StaleAfter;
        var stale = await sessions.ListStaleSessionsAsync(cutoff, StaleBatchSize, ct);
        foreach (var session in stale)
        {
            session.Outcome = SessionOutcome.Aborted;
            session.Score = 0;
            session.EndReason = HeartbeatLost;
            session.EndedAt = session.LastHeartbeatAt ?? session.StartedAt;
            Aggregate(session.Enrollment, session, new SessionScore(SessionOutcome.Aborted, 0, []), session.EndedAt.Value, newAttempt: true);
        }
        if (stale.Count > 0) await uow.SaveChangesAsync(ct);
        return stale.Count;
    }

    // ───────────────────────────── quyền theo loại phiên, enrollment

    /// <summary>
    /// Kiểm tra bài và bài giao thuộc về người dùng rồi tìm hoặc tạo enrollment đúng loại (BR-30, BR-39, SRS 3.12.10).
    /// Sai quyền → 403; bản ghi không hợp lệ về nghiệp vụ → 422 SESSION_REJECTED.
    /// </summary>
    private async Task<(ExerciseEnrollment Enrollment, ClassExercise? Assignment)> Resolve(
        User user, EnrollmentType mode, Guid versionId, Guid? assignmentId, CancellationToken ct)
    {
        var version = await exercises.GetVersionAsync(versionId, ct) ?? throw Rejected("Không tìm thấy phiên bản bài");
        var exercise = version.Exercise;
        var staff = user.Role is UserRole.Instructor or UserRole.TrainingManager;

        // Bài học (LEARN) chỉ dùng cho lượt học; chế độ khác không dùng bài học
        if ((mode == EnrollmentType.Learn) != (exercise.Purpose == ExercisePurpose.Learn))
            throw Rejected(mode == EnrollmentType.Learn ? "Chế độ học cần bài học của kịch bản" : "Bài học chỉ dùng ở chế độ học");

        ClassExercise? assignment = null;
        switch (mode)
        {
            case EnrollmentType.Learn:
                if (version.Status != VersionStatus.Published) throw Forbidden();
                break;
            case EnrollmentType.Practice:
                // Thư viện luyện tập: chỉ học viên, chỉ phiên bản PUBLISHED, không cần vào lớp
                if (user.Role != UserRole.Trainee || version.Status != VersionStatus.Published) throw Forbidden();
                break;
            case EnrollmentType.Assigned:
                if (user.Role != UserRole.Trainee || assignmentId is null) throw Forbidden();
                assignment = await classes.GetAssignmentAsync(assignmentId.Value, ct);
                if (assignment is null || assignment.VersionId != versionId || await classes.GetMemberAsync(assignment.ClassId, user.Id, ct) is not { } member)
                    throw Forbidden();
                if (assignment.Status != ClassExerciseStatus.Open) throw Rejected("Bài giao đã huỷ hoặc đã đóng");
                // Duy 28/11: tuỳ chọn của bài giao — quá hạn không cho làm trễ, hết số lượt
                if (!assignment.AllowLate && assignment.DueAt is { } due && clock.GetUtcNow() > due)
                    throw new AppException(ErrorCodes.AssignmentOverdue, "Bài giao đã quá hạn nộp, giảng viên không cho làm trễ", AppErrorKind.BusinessRule);
                if (assignment.MaxAttempts is { } max
                    && await sessions.GetEnrollmentAsync(user.Id, versionId, EnrollmentType.Assigned, ct) is { } assigned
                    && AttemptStats.For(await classes.ListAttemptsAsync([assigned.Id], ct), assignment, member.JoinedAt).Count() >= max)
                    throw new AppException(ErrorCodes.AttemptsExhausted, $"Bạn đã làm đủ {max} lượt cho phép của bài giao này", AppErrorKind.BusinessRule);
                break;
            case EnrollmentType.Demo:
                // Chạy trình diễn của giảng viên / Training Manager: mọi bài READY hoặc PUBLISHED (BR-30)
                if (!staff || !ExerciseService.IsApproved(version.Status)) throw Forbidden();
                break;
            case EnrollmentType.TestRun:
                // Chạy thử bài của chính mình (Training Manager: mọi bài) ở mọi trạng thái trừ RETIRED (BR-30)
                if (!staff || version.Status == VersionStatus.Retired || (user.Role != UserRole.TrainingManager && exercise.OwnerId != user.Id))
                    throw Forbidden();
                break;
            default:
                throw Forbidden();
        }

        var enrollment = await sessions.GetEnrollmentAsync(user.Id, versionId, mode, ct);
        if (enrollment is null)
        {
            enrollment = new ExerciseEnrollment
            {
                Id = Guid.CreateVersion7(),
                UserId = user.Id,
                VersionId = versionId,
                EnrollmentType = mode,
                Status = EnrollmentStatus.NotStarted,
                CreatedAt = clock.GetUtcNow(),
            };
            sessions.Add(enrollment);
        }
        return (enrollment, assignment);
    }

    /// <summary>
    /// Cập nhật enrollment sau một lượt (BR-27): đếm lượt, giữ điểm cao nhất; NOT_STARTED → PASSED / NOT_PASSED, NOT_PASSED → PASSED,
    /// PASSED không bị hạ; lượt học COMPLETED thì enrollment LEARN hoàn thành.
    /// </summary>
    private static void Aggregate(ExerciseEnrollment e, TrainingSession s, SessionScore score, DateTimeOffset endedAt, bool newAttempt)
    {
        if (newAttempt) e.AttemptCount++;
        if (e.LastAttemptAt is null || endedAt > e.LastAttemptAt) e.LastAttemptAt = endedAt;
        if (e.BestScore is null || score.Score > e.BestScore) e.BestScore = score.Score;

        if (e.EnrollmentType == EnrollmentType.Learn)
        {
            if (score.Outcome == SessionOutcome.Completed) e.Status = EnrollmentStatus.Completed;
            return;
        }
        if (e.Status == EnrollmentStatus.Passed) return; // đã đạt thì không hạ cấp
        if (score.Outcome == SessionOutcome.Passed)
        {
            e.Status = EnrollmentStatus.Passed;
            e.PassedAt = endedAt;
        }
        else if (e.Status == EnrollmentStatus.NotStarted)
        {
            e.Status = EnrollmentStatus.NotPassed;
        }
        e.Late = s.Late; // quá hạn tính theo lượt quyết định kết quả (BR-27)
    }

    // ───────────────────────────── ánh xạ

    private static SessionStage BuildStage(TrainingSession session, ExerciseStage vStage, ScoredStage scored, Dictionary<int, Guid>? stepIds)
    {
        var r = scored.Source;
        var stage = new SessionStage
        {
            Id = Guid.CreateVersion7(),
            SessionId = session.Id,
            Session = session,
            StageNumber = (short)r.StageNumber,
            ScenarioId = vStage.ScenarioId,
            FaultInjected = r.FaultInjected,
            FaultTriggeredAtSec = r.FaultTriggeredAtSec,
            WeatherPresetId = r.WeatherPresetId,
            WeatherChangedAtSec = r.WeatherChangedAtSec,
            Score = scored.Score,
            Outcome = scored.Outcome,
            Entry = r.Entry,
            StartedAtSec = r.StartedAtSec,
            DurationSec = r.DurationSec,
        };
        // Bước không có trong kịch bản (client dùng nội dung cũ) bị bỏ qua, không làm hỏng cả bản ghi
        foreach (var step in r.Steps.GroupBy(p => p.StepOrder).Select(g => g.Last()))
            if (stepIds is not null && stepIds.TryGetValue(step.StepOrder, out var stepId))
                stage.Steps.Add(new SessionStepProgress
                {
                    Id = Guid.CreateVersion7(),
                    SessionStageId = stage.Id,
                    StepId = stepId,
                    State = step.State switch
                    {
                        StepProgressState.DoneInOrder => StepState.Completed,
                        StepProgressState.DoneOutOfOrder => StepState.OutOfOrder,
                        StepProgressState.Skipped => StepState.Missing,
                        _ => StepState.Explained,
                    },
                    PerformedAtSec = step.PerformedAtSec,
                });
        foreach (var v in scored.Violations)
            stage.Violations.Add(new ViolationEvent
            {
                Id = Guid.CreateVersion7(),
                SessionStageId = stage.Id,
                RuleId = v.Rule?.Id,
                AtSec = v.Source.AtSec,
                X = v.Source.X,
                Z = v.Source.Z,
                MistakeType = v.Source.MistakeType.Trim().ToUpperInvariant(),
                Severity = v.Severity,
                Penalty = v.Penalty,
                Detail = JsonSerializer.Serialize(new
                {
                    v.Source.CollisionObject,
                    v.Source.SpeedKmh,
                    v.Source.DeviationM,
                    v.Source.ReactionTimeSec,
                    v.Source.StepOrder,
                    v.Source.ProvisionalPenalty,
                }, new JsonSerializerOptions(JsonSerializerDefaults.Web) { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull }),
            });
        return stage;
    }

    private static void ValidateStages(ExerciseVersion version, SessionRecord record)
    {
        var numbers = record.Stages.Select(s => s.StageNumber).ToList();
        if (numbers.Distinct().Count() != numbers.Count) throw Rejected("Số giai đoạn bị lặp");
        foreach (var stage in record.Stages)
        {
            var vStage = version.Stages.FirstOrDefault(s => s.StageNumber == stage.StageNumber) ?? throw Rejected($"Bài không có giai đoạn {stage.StageNumber}");
            if (stage.ScenarioId is { } scenarioId && scenarioId != vStage.ScenarioId) throw Rejected($"Giai đoạn {stage.StageNumber} không đúng kịch bản của bài");
        }
    }

    private static SessionStartedDto ToStarted(TrainingSession s) => new(s.Id, s.EnrollmentId, s.Mode, s.Outcome, s.Late);

    private static SessionResultDto ToResult(TrainingSession s)
    {
        var e = s.Enrollment;
        return new SessionResultDto(s.Id, s.Outcome, s.Score ?? 0, s.Late,
            [.. s.Stages.OrderBy(g => g.StageNumber).Select(g => new StageResultDto(g.StageNumber, g.Score ?? 0, g.Outcome ?? StageOutcome.Failed))],
            new EnrollmentInfoDto(e.Id, e.EnrollmentType, e.Status, e.AttemptCount, e.BestScore, e.PassedAt, e.Late, e.LastAttemptAt));
    }

    private static string EndReasonCode(EndReason reason) => reason switch
    {
        EndReason.Completed => "COMPLETED",
        EndReason.CriticalMistake => "CRITICAL_MISTAKE",
        EndReason.TimeLimit => "TIME_LIMIT",
        EndReason.Left => "LEFT",
        _ => "LOGGED_OUT",
    };

    private static bool IsLate(ClassExercise? assignment, DateTimeOffset at) => assignment?.DueAt is { } due && at > due;

    private static TrainingSession OwnedBy(TrainingSession s, User user) =>
        s.Enrollment.UserId == user.Id ? s : throw Forbidden();

    private async Task<User> LoadUser(Guid id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Phiên đăng nhập không hợp lệ", AppErrorKind.Unauthorized);

    private static AppException Rejected(string message) => new(ErrorCodes.SessionRejected, message, AppErrorKind.BusinessRule); // MSG-47

    private static AppException Forbidden() =>
        new(ErrorCodes.Forbidden, "Bài hoặc bài giao không thuộc về bạn", AppErrorKind.Forbidden);

    private static AppException NotFound() => new(ErrorCodes.NotFound, "Không tìm thấy phiên", AppErrorKind.NotFound);
}
