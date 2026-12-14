using System.Globalization;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Classes.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using FluentValidation;

namespace AGVS.BLL.Modules.Classes;

/// <summary>
/// Lớp học đơn giản (SRS 3.7.1, 3.7.3; UC-19, UC-20): danh sách học viên dùng để giao bài, học viên tự vào bằng mã lớp.
/// Vòng đời lớp PLANNED → ACTIVE → ARCHIVED, kết thúc rồi mở lại được (hội đồng 12/12, contract.56); lớp không bao giờ bị xoá.
/// Lớp sắp mở: thêm học viên, vào bằng mã được, chưa giao bài được.
/// </summary>
public interface IClassService
{
    Task<ClassPageDto> ListAsync(Guid actorId, ListClassesRequest request, CancellationToken ct = default);
    Task<TrainingClassDto> GetAsync(Guid actorId, Guid classId, CancellationToken ct = default);
    Task<TrainingClassDto> CreateAsync(Guid actorId, ClassInput input, CancellationToken ct = default);
    Task<TrainingClassDto> UpdateAsync(Guid actorId, Guid classId, ClassInput input, CancellationToken ct = default);
    Task<TrainingClassDto> StartAsync(Guid actorId, Guid classId, CancellationToken ct = default);
    Task<TrainingClassDto> ReopenAsync(Guid actorId, Guid classId, CancellationToken ct = default);
    Task<TrainingClassDto> ArchiveAsync(Guid actorId, Guid classId, CancellationToken ct = default);
    Task<TrainingClassDto> RegenerateCodeAsync(Guid actorId, Guid classId, CancellationToken ct = default);
    Task<IReadOnlyList<ClassMemberDto>> ListMembersAsync(Guid actorId, Guid classId, CancellationToken ct = default);
    Task<AddMembersResultDto> AddMembersAsync(Guid actorId, Guid classId, AddMembersRequest request, CancellationToken ct = default);
    Task RemoveMemberAsync(Guid actorId, Guid classId, Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<ClassInfoDto>> ListMyClassesAsync(Guid userId, CancellationToken ct = default);
    Task<ClassInfoDto> LookupAsync(Guid userId, ClassCodeRequest request, CancellationToken ct = default);
    Task<ClassInfoDto> JoinAsync(Guid userId, ClassCodeRequest request, CancellationToken ct = default);
}

public sealed class ClassService(
    IClassRepository classes,
    IUserRepository users,
    IUnitOfWork uow,
    IAuditTrail audit,
    IClassCodeGenerator codes,
    IValidator<ClassInput> inputValidator,
    TimeProvider clock) : IClassService
{
    public const int MaxMembersPerRequest = 500;
    private const int CodeAttempts = 50;

    // ───────────────────────────── lớp

    public async Task<ClassPageDto> ListAsync(Guid actorId, ListClassesRequest request, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var page = Math.Max(1, request.Page);
        var size = Math.Clamp(request.PageSize, 1, 100);
        // BR-12: Instructor thấy lớp của mình; Training Manager thấy mọi lớp
        var owner = actor.Role == UserRole.TrainingManager ? (Guid?)null : actor.Id;
        var (items, total) = await classes.ListClassesAsync(owner, request.Status, request.Q, page, size, ct, request.CourseId);
        var counts = await classes.ClassCountsAsync([.. items.Select(c => c.Id)], ct);
        return new ClassPageDto([.. items.Select(c => ToDto(c, counts.GetValueOrDefault(c.Id, new ClassCounts(0, 0))))], total, page, size);
    }

    public async Task<TrainingClassDto> GetAsync(Guid actorId, Guid classId, CancellationToken ct = default)
    {
        var (_, cls) = await LoadViewable(actorId, classId, ct);
        return await ToDtoAsync(cls, ct);
    }

    public async Task<TrainingClassDto> CreateAsync(Guid actorId, ClassInput input, CancellationToken ct = default)
    {
        await inputValidator.EnsureValidAsync(input, ct);
        var actor = await LoadActor(actorId, ct);
        var name = input.Name.Trim();
        // Hội đồng 12/12: lớp bắt buộc thuộc một khoá học đang mở
        var course = await LoadOpenCourse(input.CourseId, ct);
        await EnsureNameFree(actor.Id, name, null, ct);

        var cls = new TrainingClass
        {
            Id = Guid.CreateVersion7(),
            Code = await NextCode(ct),
            Name = name,
            Description = Blank(input.Description),
            JoiningOpen = input.JoiningOpen,
            Status = input.Planned ? ClassStatus.Planned : ClassStatus.Active,
            InstructorId = actor.Id,
            Instructor = actor,
            CourseId = course.Id,
            Course = course,
            CreatedAt = clock.GetUtcNow(),
        };
        classes.Add(cls);
        audit.Record(actor, AuditActions.ClassSaved, "CLASS", cls.Id.ToString(), new { cls.Name, Created = true });
        await Save(ct);
        return ToDto(cls, new ClassCounts(0, 0));
    }

    public async Task<TrainingClassDto> UpdateAsync(Guid actorId, Guid classId, ClassInput input, CancellationToken ct = default)
    {
        await inputValidator.EnsureValidAsync(input, ct);
        var (actor, cls) = await LoadManaged(actorId, classId, ct);
        EnsureOpen(cls);
        if (!string.IsNullOrWhiteSpace(input.RowVersion) && !string.Equals(RowVersionOf(cls), input.RowVersion.Trim(), StringComparison.Ordinal))
            throw Concurrent();
        var name = input.Name.Trim();
        await EnsureNameFree(cls.InstructorId, name, cls.Id, ct);

        if (input.CourseId is { } courseId && courseId != cls.CourseId)
        {
            var course = await LoadOpenCourse(courseId, ct);
            cls.CourseId = course.Id;
            cls.Course = course;
        }
        cls.Name = name;
        cls.Description = Blank(input.Description);
        cls.JoiningOpen = input.JoiningOpen;
        audit.Record(actor, AuditActions.ClassSaved, "CLASS", cls.Id.ToString(), new { cls.Name, cls.JoiningOpen, cls.CourseId });
        await Save(ct);
        return await ToDtoAsync(cls, ct);
    }

    public async Task<TrainingClassDto> ArchiveAsync(Guid actorId, Guid classId, CancellationToken ct = default)
    {
        var (actor, cls) = await LoadManaged(actorId, classId, ct);
        if (cls.Status != ClassStatus.Active) throw InvalidState(cls.Status == ClassStatus.Planned ? "Lớp chưa bắt đầu" : "Lớp đã kết thúc");
        // bài giao đang mở vẫn mở cho học viên tới khi giảng viên huỷ (SRS 3.7.1)
        return await SetStatus(actor, cls, ClassStatus.Archived, ct);
    }

    public async Task<TrainingClassDto> StartAsync(Guid actorId, Guid classId, CancellationToken ct = default)
    {
        var (actor, cls) = await LoadManaged(actorId, classId, ct);
        if (cls.Status != ClassStatus.Planned) throw InvalidState("Chỉ bắt đầu được lớp sắp mở");
        return await SetStatus(actor, cls, ClassStatus.Active, ct);
    }

    public async Task<TrainingClassDto> ReopenAsync(Guid actorId, Guid classId, CancellationToken ct = default)
    {
        var (actor, cls) = await LoadManaged(actorId, classId, ct);
        if (cls.Status != ClassStatus.Archived) throw InvalidState("Chỉ mở lại được lớp đã kết thúc");
        await LoadOpenCourse(cls.CourseId, ct); // khoá đã kết thúc thì Training Manager mở lại khoá trước
        return await SetStatus(actor, cls, ClassStatus.Active, ct);
    }

    private async Task<TrainingClassDto> SetStatus(User actor, TrainingClass cls, ClassStatus status, CancellationToken ct)
    {
        cls.Status = status;
        audit.Record(actor, AuditActions.ClassSaved, "CLASS", cls.Id.ToString(), new { cls.Name, Status = status.ToString() });
        await Save(ct);
        return await ToDtoAsync(cls, ct);
    }

    public async Task<TrainingClassDto> RegenerateCodeAsync(Guid actorId, Guid classId, CancellationToken ct = default)
    {
        var (actor, cls) = await LoadManaged(actorId, classId, ct);
        EnsureOpen(cls);
        cls.Code = await NextCode(ct); // mã cũ hết hiệu lực ngay: không còn lớp nào mang mã đó (BR-40)
        audit.Record(actor, AuditActions.ClassSaved, "CLASS", cls.Id.ToString(), new { cls.Name, CodeRegenerated = true });
        await Save(ct);
        return await ToDtoAsync(cls, ct);
    }

    // ───────────────────────────── thành viên

    public async Task<IReadOnlyList<ClassMemberDto>> ListMembersAsync(Guid actorId, Guid classId, CancellationToken ct = default)
    {
        await LoadViewable(actorId, classId, ct);
        return [.. (await classes.ListMembersAsync(classId, ct)).Select(m =>
            new ClassMemberDto(m.UserId, m.User.Username, m.User.FullName, m.JoinedAt, m.AddedBy.Username))];
    }

    public async Task<AddMembersResultDto> AddMembersAsync(Guid actorId, Guid classId, AddMembersRequest request, CancellationToken ct = default)
    {
        var (actor, cls) = await LoadManaged(actorId, classId, ct);
        EnsureOpen(cls);
        var names = request.Usernames ?? [];
        if (names.Count is 0 or > MaxMembersPerRequest)
            throw new AppException(ErrorCodes.ValidationFailed, $"Danh sách phải có từ 1 đến {MaxMembersPerRequest} tên đăng nhập")
            {
                Details = [new ErrorDetail("usernames", $"Phải có từ 1 đến {MaxMembersPerRequest} tên đăng nhập")],
            };

        var normalized = names.Select(AccountRules.NormalizeUsername).ToList();
        var found = (await classes.FindUsersByUsernamesAsync([.. normalized.Distinct()], ct)).ToDictionary(u => u.Username, StringComparer.OrdinalIgnoreCase);
        var current = (await classes.ListMembersAsync(cls.Id, ct)).Select(m => m.UserId).ToHashSet();
        var now = clock.GetUtcNow();
        var added = new List<string>();
        var addedIds = new List<Guid>();
        var skipped = new List<ErrorDetail>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var name in normalized)
        {
            if (!seen.Add(name)) { skipped.Add(Skip(name, "lặp trong danh sách")); continue; }
            if (!found.TryGetValue(name, out var user)) { skipped.Add(Skip(name, "không tồn tại")); continue; }
            if (user.Role != UserRole.Trainee || !user.IsActive) { skipped.Add(Skip(name, "không phải học viên đang hoạt động")); continue; }
            if (current.Contains(user.Id)) { skipped.Add(Skip(name, "đã là thành viên")); continue; }

            classes.Add(new ClassMember { ClassId = cls.Id, UserId = user.Id, AddedById = actor.Id, JoinedAt = now });
            added.Add(user.Username);
            addedIds.Add(user.Id);
        }

        if (addedIds.Count > 0)
        {
            // BR-25: học viên thêm sau nhận các bài giao đang mở của lớp
            await ClassSupport.EnsureAssignedEnrollmentsAsync(classes, now, addedIds, await classes.ListOpenAssignmentsAsync(cls.Id, ct), ct);
            audit.Record(actor, AuditActions.ClassSaved, "CLASS", cls.Id.ToString(), new { cls.Name, MembersAdded = addedIds.Count, Skipped = skipped.Count });
        }
        await Save(ct);
        return new AddMembersResultDto(added, skipped);
    }

    public async Task RemoveMemberAsync(Guid actorId, Guid classId, Guid userId, CancellationToken ct = default)
    {
        var (actor, cls) = await LoadManaged(actorId, classId, ct);
        var member = await classes.GetMemberAsync(classId, userId, ct) ?? throw NotFound("Học viên không thuộc lớp");
        classes.Remove(member); // kết quả và enrollment đã có được giữ nguyên (BR-25)
        audit.Record(actor, AuditActions.ClassSaved, "CLASS", cls.Id.ToString(), new { cls.Name, MemberRemoved = userId });
        await Save(ct);
    }

    // ───────────────────────────── học viên vào lớp bằng mã (3.7.3, BR-40)

    public async Task<IReadOnlyList<ClassInfoDto>> ListMyClassesAsync(Guid userId, CancellationToken ct = default) =>
        [.. (await classes.ListMembershipsAsync(userId, ct)).Select(m =>
            new ClassInfoDto(m.ClassId, m.Class.Name, m.Class.Instructor.FullName, m.JoinedAt, m.Class.CourseId, m.Class.Course?.Name))];

    public async Task<ClassInfoDto> LookupAsync(Guid userId, ClassCodeRequest request, CancellationToken ct = default)
    {
        var cls = await FindJoinable(request.ClassCode, ct);
        var member = await classes.GetMemberAsync(cls.Id, userId, ct);
        return new ClassInfoDto(cls.Id, cls.Name, cls.Instructor.FullName, member?.JoinedAt, cls.CourseId, cls.Course?.Name);
    }

    public async Task<ClassInfoDto> JoinAsync(Guid userId, ClassCodeRequest request, CancellationToken ct = default)
    {
        var user = await LoadActor(userId, ct);
        var cls = await FindJoinable(request.ClassCode, ct);
        if (await classes.GetMemberAsync(cls.Id, user.Id, ct) is not null)
            throw new AppException(ErrorCodes.AlreadyMember, "Bạn đã là thành viên của lớp này", AppErrorKind.BusinessRule); // MSG-78

        var now = clock.GetUtcNow();
        classes.Add(new ClassMember { ClassId = cls.Id, UserId = user.Id, AddedById = user.Id, JoinedAt = now });
        // BR-25: vào sau vẫn nhận các bài giao đang mở
        await ClassSupport.EnsureAssignedEnrollmentsAsync(classes, now, [user.Id], await classes.ListOpenAssignmentsAsync(cls.Id, ct), ct);
        audit.Record(user, AuditActions.ClassJoined, "CLASS", cls.Id.ToString(), new { cls.Name });
        // Hai yêu cầu vào lớp cùng lúc: bản sau vấp khoá (lớp, học viên) → báo đã là thành viên như MSG-78, không 500
        await Save(ct, () => new AppException(ErrorCodes.AlreadyMember, "Bạn đã là thành viên của lớp này", AppErrorKind.BusinessRule));
        return new ClassInfoDto(cls.Id, cls.Name, cls.Instructor.FullName, now, cls.CourseId, cls.Course?.Name);
    }

    /// <summary>Lớp chưa kết thúc, đang mở tham gia khớp mã; mã sai dạng, không có, đã đóng hoặc đã archive đều cùng một lỗi MSG-77 (không lộ thông tin lớp).</summary>
    private async Task<TrainingClass> FindJoinable(string? code, CancellationToken ct)
    {
        var normalized = ClassCodes.Normalize(code);
        var cls = normalized is null ? null : await classes.GetByCodeAsync(normalized, ct);
        if (cls is null || cls.Status == ClassStatus.Archived || !cls.JoiningOpen)
            throw new AppException(ErrorCodes.ClassCodeInvalid, "Không tìm thấy lớp hoặc lớp đã đóng tham gia", AppErrorKind.BusinessRule);
        return cls;
    }

    // ───────────────────────────── tiện ích

    private async Task<string> NextCode(CancellationToken ct)
    {
        for (var i = 0; i < CodeAttempts; i++)
        {
            var code = codes.Next().ToUpperInvariant();
            if (!await classes.ClassCodeExistsAsync(code, ct)) return code;
        }
        throw new InvalidOperationException("Không sinh được mã lớp duy nhất");
    }

    private async Task EnsureNameFree(Guid instructorId, string name, Guid? exceptId, CancellationToken ct)
    {
        // MSG-08: tên lớp duy nhất trong các lớp của một giảng viên
        if (await classes.ClassNameInUseAsync(instructorId, name, exceptId, ct))
            throw new AppException(ErrorCodes.Duplicate, $"Lớp {name} đã tồn tại", AppErrorKind.Conflict) { Details = [new ErrorDetail("name", $"{name} đã tồn tại")] };
    }

    private async Task<TrainingClassDto> ToDtoAsync(TrainingClass cls, CancellationToken ct)
    {
        var counts = await classes.ClassCountsAsync([cls.Id], ct);
        return ToDto(cls, counts.GetValueOrDefault(cls.Id, new ClassCounts(0, 0)));
    }

    private static TrainingClassDto ToDto(TrainingClass c, ClassCounts counts) =>
        new(c.Id, c.Name, c.Description, c.Code, c.JoiningOpen, c.Status, c.Instructor.Username, c.Instructor.FullName, counts.Members, counts.OpenAssignments, c.CreatedAt, RowVersionOf(c),
            c.CourseId, c.Course?.Code ?? "", c.Course?.Name ?? "");

    private static string RowVersionOf(TrainingClass c) => c.RowVersion.ToString(CultureInfo.InvariantCulture);

    private static ErrorDetail Skip(string username, string reason) => new("usernames", $"{username}: {reason}");

    private static void EnsureOpen(TrainingClass cls)
    {
        if (cls.Status == ClassStatus.Archived) throw InvalidState("Lớp đã kết thúc, mở lại lớp rồi mới sửa được");
    }

    private static AppException InvalidState(string message) => new(ErrorCodes.InvalidState, message, AppErrorKind.BusinessRule);

    // thao tác sửa: chỉ người tạo lớp (Duy 06/12)
    private async Task<(User Actor, TrainingClass Class)> LoadManaged(Guid actorId, Guid classId, CancellationToken ct)
    {
        var actor = await LoadActor(actorId, ct);
        var cls = await classes.GetClassAsync(classId, ct) ?? throw NotFound("Không tìm thấy lớp");
        ClassSupport.EnsureOwner(actor, cls);
        return (actor, cls);
    }

    // xem: người tạo lớp hoặc Training Manager (BR-12)
    private async Task<(User Actor, TrainingClass Class)> LoadViewable(Guid actorId, Guid classId, CancellationToken ct)
    {
        var actor = await LoadActor(actorId, ct);
        var cls = await classes.GetClassAsync(classId, ct) ?? throw NotFound("Không tìm thấy lớp");
        ClassSupport.EnsureCanView(actor, cls);
        return (actor, cls);
    }

    private async Task<Course> LoadOpenCourse(Guid? courseId, CancellationToken ct)
    {
        if (courseId is not { } id || id == Guid.Empty)
            throw new AppException(ErrorCodes.ValidationFailed, "Chọn khoá học của lớp") { Details = [new ErrorDetail("courseId", "Chọn khoá học")] };
        var course = await classes.GetCourseAsync(id, ct)
            ?? throw new AppException(ErrorCodes.ValidationFailed, "Khoá học không tồn tại") { Details = [new ErrorDetail("courseId", "Khoá học không tồn tại")] };
        if (course.Status != CourseStatus.Active)
            throw new AppException(ErrorCodes.InvalidState, $"Khoá học {course.Name} đã kết thúc, không thêm lớp được", AppErrorKind.BusinessRule);
        return course;
    }

    private async Task<User> LoadActor(Guid id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Phiên đăng nhập không hợp lệ", AppErrorKind.Unauthorized);

    /// <param name="onDuplicate">Lỗi trả khi yêu cầu khác cùng lúc đã ghi trước một khoá duy nhất; mặc định 409 DUPLICATE.</param>
    private async Task Save(CancellationToken ct, Func<AppException>? onDuplicate = null)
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
            throw onDuplicate?.Invoke()
                ?? new AppException(ErrorCodes.Duplicate, "Dữ liệu vừa được người khác ghi trước, tải lại rồi thử lại", AppErrorKind.Conflict);
        }
    }

    private static AppException Concurrent() => new(ErrorCodes.ConcurrentEdit, "Lớp đã bị người khác sửa, tải lại rồi thử lại", AppErrorKind.Conflict);

    private static AppException NotFound(string message) => new(ErrorCodes.NotFound, message, AppErrorKind.NotFound);

    private static string? Blank(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
