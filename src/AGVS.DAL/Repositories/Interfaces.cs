using AGVS.DAL.Entities;

namespace AGVS.DAL.Repositories;

// BLL chỉ dùng các interface này — không đụng DbContext trực tiếp (Agent-Rules 01 §4).

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    /// <summary>Tìm theo tên đăng nhập, không phân biệt hoa thường. Kèm lớp (Class).</summary>
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<bool> AnyAsync(CancellationToken ct = default);
    void Add(User user);

    /// <summary>Danh sách W-03: tìm theo họ tên / tên đăng nhập, lọc vai trò, trạng thái, sắp xếp, phân trang.</summary>
    Task<(IReadOnlyList<User> Items, int Total)> ListAsync(UserQuery query, CancellationToken ct = default);
    /// <summary>Số Administrator đang ACTIVE (BR-07: không bỏ được admin cuối cùng).</summary>
    Task<int> CountActiveAdminsAsync(CancellationToken ct = default);
    /// <summary>Email (đã chuẩn hoá chữ thường) đã dùng bởi tài khoản khác <paramref name="exceptUserId"/>.</summary>
    Task<bool> EmailInUseAsync(string email, Guid? exceptUserId, CancellationToken ct = default);
    /// <summary>Trong các tên đăng nhập / email cho trước, trả những cái đã có trong CSDL (import, BR-31).</summary>
    Task<HashSet<string>> ExistingUsernamesAsync(IReadOnlyCollection<string> usernames, CancellationToken ct = default);
    Task<HashSet<string>> ExistingEmailsAsync(IReadOnlyCollection<string> emails, CancellationToken ct = default);
}

/// <summary>Tham số lọc danh sách người dùng. Sort: danh sách field, dấu - là giảm dần (vd. "-createdAt").</summary>
public sealed record UserQuery(int Page, int PageSize, string? Sort, string? Q, UserRole? Role, UserStatus? Status);

public interface IAuditLogRepository
{
    void Add(AuditLog entry);
    /// <summary>Trang bản ghi khớp bộ lọc, mới nhất trước (kèm người thực hiện).</summary>
    Task<(IReadOnlyList<AuditLog> Items, int Total)> ListAsync(AuditQuery query, int page, int pageSize, CancellationToken ct = default);
    /// <summary>Tối đa <paramref name="limit"/> bản ghi khớp bộ lọc, mới nhất trước — dùng xuất CSV.</summary>
    Task<IReadOnlyList<AuditLog>> ListForExportAsync(AuditQuery query, int limit, CancellationToken ct = default);
}

/// <summary>Bộ lọc nhật ký: [From, To], tuỳ chọn người, hành động, loại đối tượng.</summary>
public sealed record AuditQuery(DateTimeOffset From, DateTimeOffset To, Guid? UserId, string? Action, string? TargetType);

/// <summary>Danh mục xe, bộ phận, giáo trình, bản đồ, kịch bản (SRS 3.4.1 – 3.4.3).</summary>
public interface ICatalogRepository
{
    Task<List<Vehicle>> ListVehiclesAsync(CatalogStatus? status, CancellationToken ct = default);
    /// <summary>Xe (đang theo dõi để sửa), kèm bộ phận nếu cần.</summary>
    Task<Vehicle?> GetVehicleAsync(Guid vehicleId, bool withComponents, CancellationToken ct = default);
    Task<int> CountActiveVehiclesAsync(CancellationToken ct = default);
    /// <summary>Mã giáo trình của từng xe, suy từ kịch bản của xe (bảng vehicles không có cột giáo trình).</summary>
    Task<Dictionary<Guid, string>> VehicleSyllabusCodesAsync(CancellationToken ct = default);
    Task<VehicleComponent?> GetComponentAsync(Guid vehicleId, Guid componentId, CancellationToken ct = default);
    Task<bool> HighlightKeyInUseAsync(Guid vehicleId, string highlightKey, Guid? exceptComponentId, CancellationToken ct = default);
    void Add(VehicleComponent component);
    void Remove(VehicleComponent component);

    Task<List<Syllabus>> ListSyllabiAsync(CancellationToken ct = default);
    Task<List<ApronMap>> ListMapsAsync(CancellationToken ct = default);

    Task<List<Scenario>> ListScenariosAsync(Guid? vehicleId, ExerciseGroup? group, CatalogStatus? status, CancellationToken ct = default);
    /// <summary>Kịch bản (đang theo dõi) kèm xe, bản đồ, giáo trình, mục tiêu và bước.</summary>
    Task<Scenario?> GetScenarioAsync(Guid scenarioId, CancellationToken ct = default);
    /// <summary>Số bài có phiên bản READY/PUBLISHED dùng kịch bản (MSG-66).</summary>
    Task<int> CountApprovedExercisesUsingAsync(Guid scenarioId, CancellationToken ct = default);
    /// <summary>Mã sự cố mà stage của phiên bản READY/PUBLISHED đang dùng trong kịch bản.</summary>
    Task<HashSet<string>> FaultCodesUsedByApprovedAsync(Guid scenarioId, CancellationToken ct = default);
}

/// <summary>Cấu hình mô phỏng: preset thời tiết, quy tắc chấm, giới hạn tốc độ (SRS 3.5.2 – 3.5.4).</summary>
public interface ISettingsRepository
{
    Task<List<WeatherPreset>> ListPresetsAsync(CatalogStatus? status, CancellationToken ct = default);
    Task<WeatherPreset?> GetPresetAsync(Guid presetId, CancellationToken ct = default);
    Task<bool> PresetNameInUseAsync(string name, Guid? exceptPresetId, CancellationToken ct = default);
    void Add(WeatherPreset preset);
    /// <summary>Số phiên bản READY/PUBLISHED có stage dùng preset (thời tiết bắt đầu hoặc đổi) — BR-33.</summary>
    Task<int> CountApprovedVersionsUsingPresetAsync(Guid presetId, CancellationToken ct = default);

    /// <summary>Mọi dòng score_rules (đang theo dõi để sửa).</summary>
    Task<List<ScoreRule>> ListScoreRulesAsync(CancellationToken ct = default);
    /// <summary>Bản đồ (đang theo dõi) — speed_zones là giới hạn hệ thống.</summary>
    Task<List<ApronMap>> ListMapsForUpdateAsync(CancellationToken ct = default);
    /// <summary>Kịch bản ACTIVE (đang theo dõi) kèm xe — để hạ vùng tốc độ riêng khi hạ giới hạn hệ thống.</summary>
    Task<List<Scenario>> ListActiveScenariosForUpdateAsync(CancellationToken ct = default);
    Task<List<string>> VehicleCodesAsync(CancellationToken ct = default);
}

/// <summary>Bài tập, phiên bản, stage, quy tắc chấm (SRS 3.6.1 – 3.6.4).</summary>
public interface IExerciseRepository
{
    /// <summary>Mọi bài kèm chủ bài và các phiên bản (stage → kịch bản → xe) — lọc, phân trang ở BLL (vài trăm bài).</summary>
    Task<List<Exercise>> ListWithVersionsAsync(CancellationToken ct = default);
    /// <summary>Mọi bài kèm chủ bài, người duyệt và các phiên bản đầy đủ (stage, quy tắc + score rule, kịch bản, xe) — để dựng gói bài cho Unity.</summary>
    Task<List<Exercise>> ListForClientAsync(CancellationToken ct = default);
    /// <summary>Bài (đang theo dõi) kèm chủ bài, phiên bản, stage, quy tắc, kịch bản, người duyệt.</summary>
    Task<Exercise?> GetAsync(Guid exerciseId, CancellationToken ct = default);
    /// <summary>Phiên bản (đang theo dõi) kèm bài, chủ bài, stage, quy tắc, kịch bản, người duyệt.</summary>
    Task<ExerciseVersion?> GetVersionAsync(Guid versionId, CancellationToken ct = default);
    Task<bool> NameInUseAsync(string name, Guid? exceptExerciseId, CancellationToken ct = default);
    Task<List<string>> CodesWithPrefixAsync(string prefix, CancellationToken ct = default);
    void Add(Exercise exercise);
    void Add(ExerciseVersion version);
    void Add(ExerciseStage stage);
    /// <summary>Xoá stage + quy tắc của bản nháp trước khi ghi lại.</summary>
    void RemoveStages(ExerciseVersion version);
    /// <summary>Hàng chờ duyệt: phiên bản PENDING, nộp sớm nhất trước.</summary>
    Task<(IReadOnlyList<ExerciseVersion> Items, int Total)> ListPendingAsync(int page, int pageSize, CancellationToken ct = default);
    Task<List<ClassExercise>> ListOpenClassExercisesAsync(Guid versionId, CancellationToken ct = default);
}

/// <summary>Số thành viên và số bài giao đang mở của một lớp.</summary>
public sealed record ClassCounts(int Members, int OpenAssignments);

/// <summary>Lớp, thành viên, bài giao, enrollment ASSIGNED (SRS 3.7.1 – 3.7.3).</summary>
/// <summary>Phiên tập, enrollment, telemetry (SRS 3.12.10, BR-17, BR-18a, BR-41).</summary>
public interface ISessionRepository
{
    /// <summary>Phiên (đang theo dõi) kèm enrollment, giai đoạn, bước, vi phạm.</summary>
    Task<TrainingSession?> GetSessionAsync(Guid sessionId, CancellationToken ct = default);
    Task<ExerciseEnrollment?> GetEnrollmentAsync(Guid userId, Guid versionId, EnrollmentType type, CancellationToken ct = default);
    /// <summary>Mọi enrollment của người dùng (số lượng nhỏ) — kết quả tốt nhất hiển thị trong Unity.</summary>
    Task<List<ExerciseEnrollment>> ListEnrollmentsAsync(Guid userId, CancellationToken ct = default);
    void Add(TrainingSession session);
    /// <summary>Thêm giai đoạn (kèm bước, vi phạm) vào phiên đã có — EF coi là bản ghi mới dù khoá Guid đã đặt sẵn.</summary>
    void Add(SessionStage stage);
    void Add(ExerciseEnrollment enrollment);
    /// <summary>Xoá giai đoạn, bước, vi phạm của phiên (khi bản ghi nộp sau thay kết quả ABORTED do mất heartbeat).</summary>
    void RemoveStages(TrainingSession session);
    /// <summary>Bước của từng kịch bản: scenarioId → (số thứ tự bước → stepId).</summary>
    Task<Dictionary<Guid, Dictionary<int, Guid>>> StepIdsByScenarioAsync(IReadOnlyCollection<Guid> scenarioIds, CancellationToken ct = default);
    Task<bool> TelemetryExistsAsync(Guid sessionId, int sequence, CancellationToken ct = default);
    void Add(SessionTelemetry batch);
    /// <summary>Phiên IN_PROGRESS có heartbeat cuối (hoặc lúc bắt đầu) trước <paramref name="cutoff"/> — job đóng phiên (BR-41).</summary>
    Task<List<TrainingSession>> ListStaleSessionsAsync(DateTimeOffset cutoff, int limit, CancellationToken ct = default);
}

public interface IClassRepository
{
    /// <summary>Lớp theo mã (không phân biệt hoa thường), mọi trạng thái, kèm giảng viên.</summary>
    Task<TrainingClass?> GetByCodeAsync(string code, CancellationToken ct = default);
    /// <summary>Lớp (đang theo dõi) kèm giảng viên.</summary>
    Task<TrainingClass?> GetClassAsync(Guid classId, CancellationToken ct = default);
    Task<(IReadOnlyList<TrainingClass> Items, int Total)> ListClassesAsync(
        Guid? instructorId, ClassStatus? status, string? q, int page, int pageSize, CancellationToken ct = default);
    Task<Dictionary<Guid, ClassCounts>> ClassCountsAsync(IReadOnlyCollection<Guid> classIds, CancellationToken ct = default);
    /// <summary>Mã đã có ở bất kỳ lớp nào (kể cả đã archive — cột class_code là duy nhất toàn bảng).</summary>
    Task<bool> ClassCodeExistsAsync(string code, CancellationToken ct = default);
    Task<bool> ClassNameInUseAsync(Guid instructorId, string name, Guid? exceptClassId, CancellationToken ct = default);
    void Add(TrainingClass trainingClass);

    Task<List<ClassMember>> ListMembersAsync(Guid classId, CancellationToken ct = default);
    Task<ClassMember?> GetMemberAsync(Guid classId, Guid userId, CancellationToken ct = default);
    void Add(ClassMember member);
    void Remove(ClassMember member);
    Task<List<User>> FindUsersByUsernamesAsync(IReadOnlyCollection<string> usernames, CancellationToken ct = default);
    /// <summary>Các lớp học viên đã tham gia, kèm lớp và giảng viên.</summary>
    Task<List<ClassMember>> ListMembershipsAsync(Guid userId, CancellationToken ct = default);

    /// <summary>Bài giao của lớp, mới nhất trước, kèm phiên bản, bài và người giao.</summary>
    Task<List<ClassExercise>> ListAssignmentsAsync(Guid classId, CancellationToken ct = default);
    Task<ClassExercise?> GetAssignmentAsync(Guid assignmentId, CancellationToken ct = default);
    Task<ClassExercise?> FindAssignmentAsync(Guid classId, Guid versionId, CancellationToken ct = default);
    Task<List<ClassExercise>> ListOpenAssignmentsAsync(Guid classId, CancellationToken ct = default);
    /// <summary>Bài giao OPEN của mọi lớp mà học viên là thành viên (kể cả lớp đã archive).</summary>
    Task<List<ClassExercise>> ListOpenAssignmentsForUserAsync(Guid userId, CancellationToken ct = default);
    void Add(ClassExercise assignment);

    Task<List<ExerciseEnrollment>> GetAssignedEnrollmentsAsync(Guid versionId, IReadOnlyCollection<Guid> userIds, CancellationToken ct = default);
    Task<List<ExerciseEnrollment>> GetAssignedEnrollmentsForUserAsync(Guid userId, IReadOnlyCollection<Guid> versionIds, CancellationToken ct = default);
    void Add(ExerciseEnrollment enrollment);
    Task<int> CountPassedAsync(Guid versionId, IReadOnlyCollection<Guid> userIds, CancellationToken ct = default);
}

public interface IRefreshTokenRepository
{
    /// <summary>Kèm User.</summary>
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default);
    /// <summary>Thu hồi mọi phiên còn hiệu lực của người dùng (đăng xuất mọi nơi / phát hiện token bị đánh cắp).</summary>
    Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken ct = default);
    /// <summary>Thu hồi các phiên còn hiệu lực của người dùng thuộc các client cho trước (vd. launcher + simulator).</summary>
    Task RevokeForClientsAsync(Guid userId, IReadOnlyCollection<string> clients, DateTimeOffset now, CancellationToken ct = default);
    void Add(RefreshToken token);
}

public interface ILaunchTicketRepository
{
    /// <summary>Kèm User.</summary>
    Task<LaunchTicket?> GetByHashAsync(string ticketHash, CancellationToken ct = default);
    void Add(LaunchTicket ticket);
}

public interface IReleaseRepository
{
    Task<Release?> GetLatestAsync(ReleaseApp app, CancellationToken ct = default);
    Task<bool> AnyAsync(CancellationToken ct = default);
    void Add(Release release);
}

/// <summary>Lưu mọi thay đổi Postgres trong một giao dịch — BLL gọi một lần ở cuối mỗi nghiệp vụ.</summary>
public interface IUnitOfWork
{
    /// <summary>Ném <see cref="ConcurrencyConflictException"/> khi dòng đã bị người khác sửa (row_version / xmin lệch).</summary>
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

/// <summary>Sửa đồng thời: BLL đổi thành CONCURRENT_EDIT (409) mà không phải biết EF Core.</summary>
/// <summary>Vi phạm khoá duy nhất (hai yêu cầu cùng ghi một khoá, ví dụ gửi lại cùng sessionId đồng thời).</summary>
public sealed class UniqueViolationException(Exception inner) : Exception("Khoá duy nhất đã tồn tại", inner);

public sealed class ConcurrencyConflictException(Exception inner) : Exception("Dữ liệu đã bị người khác sửa", inner);
