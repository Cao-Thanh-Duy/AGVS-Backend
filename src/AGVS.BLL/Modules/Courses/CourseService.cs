using System.Globalization;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Results;
using AGVS.BLL.Modules.Results.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using FluentValidation;

namespace AGVS.BLL.Modules.Courses;

/// <summary>
/// Khoá học (nhận xét hội đồng 12/12/2026): Training Manager tạo / sửa / kết thúc; giảng viên chọn khoá khi tạo lớp.
/// Khoá ACTIVE → ENDED: không nhận lớp mới, lớp cũ và bài giao giữ nguyên. Khoá không bị xoá.
/// </summary>
public interface ICourseService
{
    Task<IReadOnlyList<CourseDto>> ListAsync(ListCoursesRequest request, CancellationToken ct = default);
    Task<CourseDto> GetAsync(Guid courseId, CancellationToken ct = default);
    Task<CourseDto> CreateAsync(Guid actorId, CourseInput input, CancellationToken ct = default);
    Task<CourseDto> UpdateAsync(Guid actorId, Guid courseId, CourseInput input, CancellationToken ct = default);
    Task<CourseDto> EndAsync(Guid actorId, Guid courseId, CancellationToken ct = default);
    Task<CourseDto> ReopenAsync(Guid actorId, Guid courseId, CancellationToken ct = default);
    Task<CourseReportDto> ReportAsync(Guid actorId, Guid courseId, CancellationToken ct = default);
    Task<ResultExport> ExportReportAsync(Guid actorId, Guid courseId, ResultExportFormat format, CancellationToken ct = default);
}

public sealed class CourseService(
    IClassRepository classes,
    IUserRepository users,
    IResultService results,
    IUnitOfWork uow,
    IAuditTrail audit,
    IValidator<CourseInput> validator,
    TimeProvider clock) : ICourseService
{
    public async Task<IReadOnlyList<CourseDto>> ListAsync(ListCoursesRequest request, CancellationToken ct = default)
    {
        var items = await classes.ListCoursesAsync(request.Status, request.Q, ct);
        var counts = await classes.CourseCountsAsync([.. items.Select(c => c.Id)], ct);
        return [.. items.Select(c => ToDto(c, counts.GetValueOrDefault(c.Id, new CourseCounts(0, 0, 0))))];
    }

    public async Task<CourseDto> GetAsync(Guid courseId, CancellationToken ct = default) => await ToDtoAsync(await Load(courseId, ct), ct);

    public async Task<CourseDto> CreateAsync(Guid actorId, CourseInput input, CancellationToken ct = default)
    {
        await validator.EnsureValidAsync(input, ct);
        var actor = await Manager(actorId, ct);
        var (code, name) = (input.Code.Trim().ToUpperInvariant(), input.Name.Trim());
        await EnsureFree(code, name, null, ct);
        var course = new Course
        {
            Id = Guid.CreateVersion7(),
            Code = code,
            Name = name,
            Description = Blank(input.Description),
            StartsOn = input.StartsOn,
            EndsOn = input.EndsOn,
            Status = CourseStatus.Active,
            CreatedAt = clock.GetUtcNow(),
        };
        classes.Add(course);
        audit.Record(actor, AuditActions.CourseSaved, "COURSE", course.Id.ToString(), new { course.Code, course.Name, Created = true });
        await Save(ct);
        return ToDto(course, new CourseCounts(0, 0, 0));
    }

    public async Task<CourseDto> UpdateAsync(Guid actorId, Guid courseId, CourseInput input, CancellationToken ct = default)
    {
        await validator.EnsureValidAsync(input, ct);
        var actor = await Manager(actorId, ct);
        var course = await Load(courseId, ct);
        if (!string.IsNullOrWhiteSpace(input.RowVersion) && !string.Equals(RowVersionOf(course), input.RowVersion.Trim(), StringComparison.Ordinal))
            throw Concurrent();
        var (code, name) = (input.Code.Trim().ToUpperInvariant(), input.Name.Trim());
        // "Khoá chung" giữ mã cố định: lớp cũ được gom vào theo mã này
        if (course.Id == DAL.Postgres.ReferenceData.DefaultCourseId && code != course.Code)
            throw new AppException(ErrorCodes.InvalidState, "Không đổi được mã của Khoá chung", AppErrorKind.BusinessRule);
        await EnsureFree(code, name, course.Id, ct);
        course.Code = code;
        course.Name = name;
        course.Description = Blank(input.Description);
        course.StartsOn = input.StartsOn;
        course.EndsOn = input.EndsOn;
        course.UpdatedAt = clock.GetUtcNow();
        audit.Record(actor, AuditActions.CourseSaved, "COURSE", course.Id.ToString(), new { course.Code, course.Name });
        await Save(ct);
        return await ToDtoAsync(course, ct);
    }

    public Task<CourseDto> EndAsync(Guid actorId, Guid courseId, CancellationToken ct = default) =>
        SetStatus(actorId, courseId, CourseStatus.Ended, ct);

    public Task<CourseDto> ReopenAsync(Guid actorId, Guid courseId, CancellationToken ct = default) =>
        SetStatus(actorId, courseId, CourseStatus.Active, ct);

    public async Task<CourseReportDto> ReportAsync(Guid actorId, Guid courseId, CancellationToken ct = default) =>
        (await BuildReportAsync(actorId, courseId, ct)).Report;

    /// <summary>File PDF / CSV của báo cáo khoá: cùng số liệu và phạm vi với ReportAsync (giảng viên chỉ lớp của mình).</summary>
    public async Task<ResultExport> ExportReportAsync(Guid actorId, Guid courseId, ResultExportFormat format, CancellationToken ct = default)
    {
        var (actor, report, parts) = await BuildReportAsync(actorId, courseId, ct);
        var now = clock.GetUtcNow();
        var stamp = now.UtcDateTime.ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture);
        var name = $"tong-ket-khoa-{report.Code.ToLowerInvariant()}-{stamp}";
        var file = format == ResultExportFormat.Pdf
            ? new ResultExport($"{name}.pdf", "application/pdf", CourseReportWriter.Pdf(report, parts, actor.Role == UserRole.Instructor, now))
            : new ResultExport($"{name}.csv", "text/csv", CourseReportWriter.Csv(report, parts));
        audit.Record(actor, AuditActions.ResultsExported, "COURSE", courseId.ToString(),
            new { format = format.ToString().ToUpperInvariant(), rowCount = parts.Sum(p => p.Progress.Trainees.Count), Course = report.Code });
        await uow.SaveChangesAsync(ct);
        return file;
    }

    private async Task<(User Actor, CourseReportDto Report, List<CourseReportWriter.ClassPart> Parts)> BuildReportAsync(Guid actorId, Guid courseId, CancellationToken ct)
    {
        var actor = await users.GetByIdAsync(actorId, ct) ?? throw Unauthorized();
        if (actor.Role is not (UserRole.TrainingManager or UserRole.Instructor))
            throw new AppException(ErrorCodes.Forbidden, "Không có quyền xem báo cáo khoá học", AppErrorKind.Forbidden);
        var course = await Load(courseId, ct);
        // Giảng viên chỉ thấy lớp của mình trong khoá (BR-11, BR-12)
        var list = await classes.ListCourseClassesAsync(course.Id, actor.Role == UserRole.Instructor ? actor.Id : null, ct);

        var rows = new List<CourseReportClassDto>();
        var parts = new List<CourseReportWriter.ClassPart>();
        var trainees = new Dictionary<Guid, (int Assigned, int Passed)>();
        var scores = new List<(decimal?, short)>();
        foreach (var cls in list)
        {
            var progress = await results.GetClassProgressAsync(actor.Id, cls.Id, ct);
            var cells = progress.Trainees.SelectMany(t => t.Cells).ToList();
            scores.AddRange(progress.Trainees.SelectMany(t => t.Cells.Select((c, i) => ((decimal?)c.Score, (short)progress.Exercises[i].Weight))));
            var allPassed = 0;
            foreach (var t in progress.Trainees)
            {
                var passed = t.Cells.Count(c => IsPassed(c.Status));
                if (t.AssignedCount > 0 && passed == t.AssignedCount) allPassed++;
                var prev = trainees.GetValueOrDefault(t.TraineeId);
                trainees[t.TraineeId] = (prev.Assigned + t.AssignedCount, prev.Passed + passed);
            }
            rows.Add(new CourseReportClassDto(cls.Id, cls.Name, cls.Instructor.FullName, cls.Status, progress.Trainees.Count, progress.Exercises.Count,
                cells.Count, cells.Count(c => c.AttemptCount > 0), cells.Count(c => IsPassed(c.Status)), progress.Summary.AverageScore, allPassed,
                progress.Summary.Levels));
            parts.Add(new CourseReportWriter.ClassPart(rows[^1], progress));
        }

        return (actor, new CourseReportDto(course.Id, course.Code, course.Name, course.Status, course.StartsOn, course.EndsOn,
            rows.Count, trainees.Count, rows.Sum(r => r.AssignmentCount), rows.Sum(r => r.CellCount), rows.Sum(r => r.AttemptedCount),
            rows.Sum(r => r.PassedCount), ResultService.Weighted(scores), trainees.Values.Count(t => t.Assigned > 0 && t.Passed == t.Assigned), rows,
            LevelCountsDto.Sum(rows.Select(r => r.Levels))), parts);
    }

    // bài giao không có bài học (LEARN) nhưng giữ cùng luật với tiến độ lớp: hoàn thành tính là đạt
    private static bool IsPassed(EnrollmentStatus s) => s is EnrollmentStatus.Passed or EnrollmentStatus.Completed;

    private async Task<CourseDto> SetStatus(Guid actorId, Guid courseId, CourseStatus status, CancellationToken ct)
    {
        var actor = await Manager(actorId, ct);
        var course = await Load(courseId, ct);
        if (course.Status == status)
            throw new AppException(ErrorCodes.InvalidState, status == CourseStatus.Ended ? "Khoá học đã kết thúc" : "Khoá học đang mở", AppErrorKind.BusinessRule);
        course.Status = status;
        course.UpdatedAt = clock.GetUtcNow();
        audit.Record(actor, AuditActions.CourseSaved, "COURSE", course.Id.ToString(), new { course.Code, Status = status.ToString() });
        await Save(ct);
        return await ToDtoAsync(course, ct);
    }

    private async Task EnsureFree(string code, string name, Guid? exceptId, CancellationToken ct)
    {
        if (await classes.CourseCodeInUseAsync(code, exceptId, ct))
            throw new AppException(ErrorCodes.Duplicate, $"Mã khoá học {code} đã có", AppErrorKind.Conflict) { Details = [new ErrorDetail("code", $"{code} đã có")] };
        if (await classes.CourseNameInUseAsync(name, exceptId, ct))
            throw new AppException(ErrorCodes.Duplicate, $"Khoá học {name} đã có", AppErrorKind.Conflict) { Details = [new ErrorDetail("name", $"{name} đã có")] };
    }

    private async Task<User> Manager(Guid actorId, CancellationToken ct)
    {
        var actor = await users.GetByIdAsync(actorId, ct) ?? throw Unauthorized();
        // Duy 14/12: chỉ Training Manager quản lý khoá học
        if (actor.Role != UserRole.TrainingManager)
            throw new AppException(ErrorCodes.Forbidden, "Chỉ Training Manager quản lý khoá học", AppErrorKind.Forbidden);
        return actor;
    }

    private async Task<Course> Load(Guid courseId, CancellationToken ct) =>
        await classes.GetCourseAsync(courseId, ct) ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy khoá học", AppErrorKind.NotFound);

    private async Task<CourseDto> ToDtoAsync(Course c, CancellationToken ct)
    {
        var counts = await classes.CourseCountsAsync([c.Id], ct);
        return ToDto(c, counts.GetValueOrDefault(c.Id, new CourseCounts(0, 0, 0)));
    }

    private static CourseDto ToDto(Course c, CourseCounts n) =>
        new(c.Id, c.Code, c.Name, c.Description, c.StartsOn, c.EndsOn, c.Status, n.Classes, n.ActiveClasses, n.Trainees, c.CreatedAt, RowVersionOf(c));

    private static string RowVersionOf(Course c) => c.RowVersion.ToString(CultureInfo.InvariantCulture);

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
            throw new AppException(ErrorCodes.Duplicate, "Mã khoá học vừa được người khác dùng, tải lại rồi thử lại", AppErrorKind.Conflict);
        }
    }

    private static AppException Concurrent() => new(ErrorCodes.ConcurrentEdit, "Khoá học đã bị người khác sửa, tải lại rồi thử lại", AppErrorKind.Conflict);
    private static AppException Unauthorized() => new(ErrorCodes.AuthRequired, "Phiên đăng nhập không hợp lệ", AppErrorKind.Unauthorized);
    private static string? Blank(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
