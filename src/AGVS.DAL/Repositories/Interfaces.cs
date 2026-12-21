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
    /// <summary>Trong các tên đăng nhập / email cho trước, trả những cái đã có trong CSDL (import, BR-31). Tên so không phân biệt hoa thường, tập trả về cũng vậy.</summary>
    Task<HashSet<string>> ExistingUsernamesAsync(IReadOnlyCollection<string> usernames, CancellationToken ct = default);
    /// <summary>Mọi tên đăng nhập bắt đầu bằng <paramref name="prefix"/> (không phân biệt hoa thường) — để sinh tên AGVS.CT-Duy2 khi trùng.</summary>
    Task<List<string>> UsernamesStartingWithAsync(string prefix, CancellationToken ct = default);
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
    /// <summary>Phương tiện ngoài thùng rác; <paramref name="trash"/> = chỉ phương tiện trong thùng rác.</summary>
    Task<List<Vehicle>> ListVehiclesAsync(VehicleStatus? status, CancellationToken ct = default, bool trash = false);
    /// <summary>Xe (đang theo dõi để sửa) kèm loại và model hiện hành, kèm bộ phận nếu cần.</summary>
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
    /// <summary>Trọng số chấm điểm (nhóm lỗi + giai đoạn), đang theo dõi để sửa.</summary>
    Task<List<ScoringWeight>> ListScoringWeightsAsync(CancellationToken ct = default);
    /// <summary>Bản đồ (đang theo dõi) — speed_zones là giới hạn hệ thống.</summary>
    Task<List<ApronMap>> ListMapsForUpdateAsync(CancellationToken ct = default);
    /// <summary>Kịch bản ACTIVE (đang theo dõi) kèm xe — để hạ vùng tốc độ riêng khi hạ giới hạn hệ thống.</summary>
    Task<List<Scenario>> ListActiveScenariosForUpdateAsync(CancellationToken ct = default);
    Task<List<string>> VehicleCodesAsync(CancellationToken ct = default);
}

/// <summary>Bài tập, phiên bản, stage, quy tắc chấm (SRS 3.6.1 – 3.6.4).</summary>
public interface IExerciseRepository
{
    /// <summary>Mọi bài kèm chủ bài và các phiên bản (stage → kịch bản → xe, quy tắc → score rule) — lọc, phân trang ở BLL (vài trăm bài).</summary>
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
    /// <summary>Hàng chờ duyệt; <paramref name="excludeOwnerId"/> bỏ bài của chính người duyệt (không tự duyệt bài mình — Duy 06/12).</summary>
    Task<(IReadOnlyList<ExerciseVersion> Items, int Total)> ListPendingAsync(int page, int pageSize, Guid? excludeOwnerId = null, bool newestFirst = false, string? search = null, Guid? vehicleId = null, CancellationToken ct = default);
    Task<List<ClassExercise>> ListOpenClassExercisesAsync(Guid versionId, CancellationToken ct = default);
    /// <summary>
    /// Xoá hẳn bài (chưa từng duyệt) cùng phiên bản, stage, quy tắc và lượt chạy thử (TEST_RUN) trên các phiên bản đó.
    /// Lượt chạy thử xoá ngay; bài xoá khi SaveChanges.
    /// </summary>
    Task RemoveAsync(Exercise exercise, CancellationToken ct = default);

    /// <summary>Phiên bản đã giao lớp hoặc có học viên học / luyện (không tính chạy thử, demo) — không xoá hẳn được.</summary>
    Task<bool> InUseAsync(IReadOnlyCollection<Guid> versionIds, CancellationToken ct = default);
}

/// <summary>Số thành viên và số bài giao đang mở của một lớp.</summary>
public sealed record ClassCounts(int Members, int OpenAssignments);

/// <summary>Số lớp (mọi trạng thái), lớp đang hoạt động và học viên khác nhau của một khoá học.</summary>
public sealed record CourseCounts(int Classes, int ActiveClasses, int Trainees);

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

/// <summary>Số lần mỗi loại lỗi xuất hiện trong các phiên của một enrollment.</summary>
public sealed record MistakeCount(Guid EnrollmentId, string MistakeType, int Count);

/// <summary>Một lượt đã kết thúc của enrollment (W-12 mở lượt điểm cao nhất, W-13 dải các lượt làm).</summary>
public sealed record SessionAttempt(
    Guid EnrollmentId, Guid SessionId, DateTimeOffset StartedAt, DateTimeOffset? EndedAt, short? Score, SessionOutcome Outcome, bool Late, bool HasComment,
    string? Comment = null, string? CommentedBy = null, DateTimeOffset? CommentedAt = null, Guid? ClassExerciseId = null,
    decimal? StagesSec = null, int EstimatedMinutes = 0)
{
    /// <summary>
    /// Thời gian làm so với thời gian ước tính của bài (%), để xếp loại. Lấy tổng các giai đoạn (không tính tạm dừng); phiên cũ chưa
    /// gửi thời gian giai đoạn thì lấy từ lúc bắt đầu tới lúc kết thúc. Lượt bị ngắt (ABORTED) không có — không làm xong bài thì
    /// không xếp Nhanh / Chậm (UI issue #02, 20/12).
    /// </summary>
    public decimal? TimePct =>
        Outcome != SessionOutcome.Aborted && EstimatedMinutes > 0 && (StagesSec ?? (EndedAt is { } end ? (decimal)(end - StartedAt).TotalSeconds : null)) is { } sec
            ? Math.Round(sec / (EstimatedMinutes * 60m) * 100m, 1)
            : null;
}

/// <summary>Truy vấn chỉ đọc cho kết quả, lịch sử, chi tiết phiên và dashboard (SRS 3.13.1 – 3.13.3, W-02).</summary>
public interface IResultRepository
{
    /// <summary>Bài giao (trừ CANCELLED) kèm lớp, phiên bản và bài; <paramref name="instructorId"/> null = mọi lớp.</summary>
    Task<List<ClassExercise>> ListAssignmentsAsync(Guid? instructorId, Guid? classId, Guid? exerciseId, CancellationToken ct = default);
    /// <summary>Thành viên các lớp, kèm người dùng.</summary>
    Task<List<ClassMember>> ListMembersAsync(IReadOnlyCollection<Guid> classIds, CancellationToken ct = default);
    Task<List<ExerciseEnrollment>> ListAssignedEnrollmentsAsync(
        IReadOnlyCollection<Guid> versionIds, IReadOnlyCollection<Guid> userIds, CancellationToken ct = default);
    /// <summary>
    /// Enrollment tự luyện (LEARN, PRACTICE — không qua lớp) đã làm ít nhất một lần của học viên (vai trò TRAINEE), kèm người dùng,
    /// phiên bản, bài. <paramref name="userIds"/> null = mọi học viên; <paramref name="exerciseId"/> lọc theo bài.
    /// </summary>
    Task<List<ExerciseEnrollment>> ListSelfEnrollmentsAsync(
        IReadOnlyCollection<Guid>? userIds, Guid? exerciseId, CancellationToken ct = default);
    /// <summary>Phiên đã kết thúc mới nhất của mỗi enrollment (để mở W-13 từ một dòng W-12).</summary>
    Task<Dictionary<Guid, Guid>> LatestSessionIdsAsync(IReadOnlyCollection<Guid> enrollmentIds, CancellationToken ct = default);
    /// <summary>Mọi lượt đã kết thúc (bỏ phiên đang chạy) của các enrollment, cũ trước.</summary>
    Task<List<SessionAttempt>> ListAttemptsAsync(IReadOnlyCollection<Guid> enrollmentIds, CancellationToken ct = default);
    /// <summary>Bài giao (chưa huỷ) phiên bản này ở các lớp có học viên, kèm lớp và người giao — để biết phiên bài giao thuộc lớp nào (W-13).</summary>
    Task<List<ClassExercise>> ListTraineeAssignmentsAsync(Guid traineeId, Guid versionId, CancellationToken ct = default);
    /// <summary>Đếm lỗi theo enrollment trong các phiên bắt đầu trong khoảng [from, to] (null = không giới hạn).</summary>
    Task<List<MistakeCount>> CountMistakesAsync(
        IReadOnlyCollection<Guid> enrollmentIds, DateTimeOffset? from, DateTimeOffset? to, Guid? classExerciseId = null, CancellationToken ct = default);

    /// <summary>Phiên (chỉ đọc) kèm người học, phiên bản, bài, kịch bản các stage, giai đoạn, bước, vi phạm, quy tắc.</summary>
    Task<TrainingSession?> GetSessionDetailAsync(Guid sessionId, CancellationToken ct = default);
    /// <summary>Phiên (đang theo dõi) chỉ kèm enrollment — để ghi nhận xét.</summary>
    Task<TrainingSession?> GetSessionForUpdateAsync(Guid sessionId, CancellationToken ct = default);
    Task<List<SessionTelemetry>> ListTelemetryAsync(Guid sessionId, CancellationToken ct = default);
    /// <summary>Người dùng là thành viên một lớp của giảng viên (BR-11).</summary>
    Task<bool> IsInInstructorClassAsync(Guid instructorId, Guid userId, CancellationToken ct = default);
    /// <summary>Người dùng <paramref name="actorId"/> đã giao phiên bản bài này (chưa huỷ) cho một lớp có học viên <paramref name="traineeId"/>.</summary>
    Task<bool> IsAssignedByAsync(Guid actorId, Guid traineeId, Guid versionId, CancellationToken ct = default);
    /// <summary>Học viên thuộc các lớp của giảng viên (null = mọi lớp), lọc thêm theo lớp.</summary>
    Task<List<Guid>> ListTraineeIdsAsync(Guid? instructorId, Guid? classId, CancellationToken ct = default);
    /// <summary>
    /// Phiên mới nhất trước, kèm người học, phiên bản, bài, kịch bản các stage. <paramref name="userIds"/> null = mọi người;
    /// <paramref name="endedOnly"/> bỏ phiên IN_PROGRESS; <paramref name="traineesOnly"/> bỏ phiên trình diễn / chạy thử của giảng viên;
    /// <paramref name="mode"/> khác null = chỉ phiên của loại bài đó (giảng viên: chỉ ASSIGNED).
    /// </summary>
    Task<List<TrainingSession>> ListSessionsAsync(
        IReadOnlyCollection<Guid>? userIds, SessionOutcome? outcome, bool endedOnly, bool traineesOnly, int limit, EnrollmentType? mode = null, CancellationToken ct = default);
    /// <summary>Số phiên của học viên (vai trò TRAINEE) ở trạng thái <paramref name="outcome"/>.</summary>
    Task<int> CountTraineeSessionsAsync(IReadOnlyCollection<Guid>? userIds, SessionOutcome outcome, EnrollmentType? mode = null, CancellationToken ct = default);
    /// <summary>Giảng viên phụ trách lớp; null = không có lớp.</summary>
    Task<Guid?> GetClassInstructorIdAsync(Guid classId, CancellationToken ct = default);
    /// <summary>Tên lớp (mọi trạng thái); null = không có lớp.</summary>
    Task<string?> GetClassNameAsync(Guid classId, CancellationToken ct = default);
    /// <summary>Enrollment của người dùng kèm phiên bản, bài và kịch bản các stage.</summary>
    Task<List<ExerciseEnrollment>> ListEnrollmentsWithVersionAsync(Guid userId, CancellationToken ct = default);

    Task<int> CountActiveUsersAsync(CancellationToken ct = default);
    /// <summary>Số bài có phiên bản mới nhất ở trạng thái <paramref name="status"/>; <paramref name="ownerId"/> null = mọi tác giả.</summary>
    Task<int> CountLatestVersionsAsync(VersionStatus status, Guid? ownerId, CancellationToken ct = default, Guid? excludeOwnerId = null);
    /// <summary>Lớp ACTIVE; <paramref name="instructorId"/> null = mọi lớp.</summary>
    Task<int> CountActiveClassesAsync(Guid? instructorId, CancellationToken ct = default);
    /// <summary>Bài giao OPEN; <paramref name="instructorId"/> null = mọi lớp.</summary>
    Task<int> CountOpenAssignmentsAsync(Guid? instructorId, CancellationToken ct = default);
}

public interface IClassRepository
{
    /// <summary>Lớp theo mã (không phân biệt hoa thường), mọi trạng thái, kèm giảng viên.</summary>
    Task<TrainingClass?> GetByCodeAsync(string code, CancellationToken ct = default);
    /// <summary>Lớp (đang theo dõi) kèm giảng viên.</summary>
    Task<TrainingClass?> GetClassAsync(Guid classId, CancellationToken ct = default);
    Task<(IReadOnlyList<TrainingClass> Items, int Total)> ListClassesAsync(
        Guid? instructorId, ClassStatus? status, string? q, int page, int pageSize, CancellationToken ct = default, Guid? courseId = null);
    Task<Dictionary<Guid, ClassCounts>> ClassCountsAsync(IReadOnlyCollection<Guid> classIds, CancellationToken ct = default);
    /// <summary>Mã đã có ở bất kỳ lớp nào (kể cả đã archive — cột class_code là duy nhất toàn bảng).</summary>
    Task<bool> ClassCodeExistsAsync(string code, CancellationToken ct = default);
    Task<bool> ClassNameInUseAsync(Guid instructorId, string name, Guid? exceptClassId, CancellationToken ct = default);
    void Add(TrainingClass trainingClass);

    // ───────────── khoá học (hội đồng 12/12)
    Task<Course?> GetCourseAsync(Guid courseId, CancellationToken ct = default);
    /// <summary>Khoá học theo trạng thái / tên hoặc mã chứa <paramref name="q"/>; khoá đang mở trước, mới tạo trước.</summary>
    Task<List<Course>> ListCoursesAsync(CourseStatus? status, string? q, CancellationToken ct = default);
    Task<bool> CourseCodeInUseAsync(string code, Guid? exceptCourseId, CancellationToken ct = default);
    Task<bool> CourseNameInUseAsync(string name, Guid? exceptCourseId, CancellationToken ct = default);
    Task<Dictionary<Guid, CourseCounts>> CourseCountsAsync(IReadOnlyCollection<Guid> courseIds, CancellationToken ct = default);
    /// <summary>Lớp của khoá (kèm giảng viên), <paramref name="instructorId"/> khác null thì chỉ lớp của giảng viên đó.</summary>
    Task<List<TrainingClass>> ListCourseClassesAsync(Guid courseId, Guid? instructorId, CancellationToken ct = default);
    void Add(Course course);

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
    /// <summary>Số học viên có lượt ĐẠT bài giao từ <paramref name="since"/> (lúc lớp giao bài) — enrollment ASSIGNED dùng chung giữa các lớp.</summary>
    /// <summary>Số học viên đạt bài giao này: phiên gắn đúng bài giao, phiên cũ chưa gắn bài giao thì tính từ lúc giao.</summary>
    Task<int> CountPassedAsync(ClassExercise assignment, IReadOnlyCollection<Guid> userIds, CancellationToken ct = default);
    Task<List<SessionAttempt>> ListAttemptsAsync(IReadOnlyCollection<Guid> enrollmentIds, CancellationToken ct = default);
}

public interface IRefreshTokenRepository
{
    /// <summary>Kèm User.</summary>
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default);
    /// <summary>Thu hồi mọi phiên còn hiệu lực của người dùng (đăng xuất mọi nơi / phát hiện token bị đánh cắp).</summary>
    Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken ct = default);
    /// <summary>Thu hồi các phiên còn hiệu lực của người dùng thuộc các client cho trước (vd. launcher + simulator).</summary>
    Task RevokeForClientsAsync(Guid userId, IReadOnlyCollection<string> clients, DateTimeOffset now, CancellationToken ct = default);
    /// <summary>Phiên còn ít nhất một refresh token chưa thu hồi, chưa hết hạn (đăng xuất / thu hồi → false).</summary>
    Task<bool> IsSessionActiveAsync(Guid userId, Guid sessionId, DateTimeOffset now, CancellationToken ct = default);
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
    /// <summary>W-15: lịch sử bản phát hành (mới nhất trước) kèm người phát hành; <paramref name="app"/> null = mọi ứng dụng.
    /// <paramref name="trash"/> = chỉ bản trong thùng rác; bản đã xoá vĩnh viễn không bao giờ có.</summary>
    Task<(IReadOnlyList<Release> Items, int Total)> ListAsync(ReleaseApp? app, bool trash, int page, int pageSize, CancellationToken ct = default);
    /// <summary>Bản (đang theo dõi) kèm người phát hành.</summary>
    Task<Release?> GetAsync(Guid id, CancellationToken ct = default);
    /// <summary>Các bản đang PUBLISHED của ứng dụng (đang theo dõi) — thường chỉ một.</summary>
    Task<List<Release>> ListPublishedAsync(ReleaseApp app, CancellationToken ct = default);
    /// <summary>Bản SUPERSEDED mới nhất của ứng dụng phát hành trước <paramref name="before"/>, không trong thùng rác (đang theo dõi, kèm người phát hành) — đích rollback.</summary>
    Task<Release?> GetPreviousAsync(ReleaseApp app, DateTimeOffset before, CancellationToken ct = default);
    /// <summary>Cộng 1 lượt tải cho bản có đúng phiên bản + tên file (UPDATE nguyên tử, không đọc trước). false = không có bản đó.</summary>
    Task<bool> AddDownloadAsync(ReleaseApp app, string version, string fileName, CancellationToken ct = default);
    /// <summary>Tổng lượt tải mọi bản của ứng dụng (kể cả bản đã thay / thu hồi).</summary>
    Task<long> CountDownloadsAsync(ReleaseApp app, CancellationToken ct = default);
}

/// <summary>Ảnh trang + mục lục giáo trình (tab Tham chiếu giáo trình). "Hiện hành" = lần ban hành nạp gần nhất của giáo trình.</summary>
public interface IManualRepository
{
    /// <summary>Một bản giáo trình (syllabi = mã + lần ban hành + sửa đổi + ngày, Duy 27/11).</summary>
    Task<Syllabus?> GetSyllabusAsync(Guid syllabusId, CancellationToken ct = default);
    Task<List<Syllabus>> ListSyllabiAsync(CancellationToken ct = default);
    /// <summary>Bản giáo trình theo mã + lần ban hành + sửa đổi (đang theo dõi).</summary>
    Task<Syllabus?> FindSyllabusAsync(string code, string issue, string revision, CancellationToken ct = default);
    void Add(Syllabus syllabus);
    /// <summary>Ảnh đã nạp của bản giáo trình (chỉ đọc); <paramref name="withDetails"/> kèm trang, mục lục, câu trích.</summary>
    Task<ManualEdition?> GetCurrentAsync(Guid syllabusId, bool withDetails, CancellationToken ct = default);
    /// <summary>Ảnh đã nạp của mọi bản giáo trình (chỉ đọc).</summary>
    Task<List<ManualEdition>> ListCurrentAsync(bool withDetails, CancellationToken ct = default);
    /// <summary>Mọi lần nạp ảnh của bản giáo trình (đang theo dõi, kèm trang) — nạp lại thì xoá các bản này.</summary>
    Task<List<ManualEdition>> ListBySyllabusAsync(Guid syllabusId, CancellationToken ct = default);
    void Add(ManualEdition edition);
    void Remove(ManualEdition edition);
    /// <summary>Số kịch bản đang dùng (ACTIVE) theo từng bản giáo trình.</summary>
    Task<Dictionary<Guid, int>> CountActiveScenariosAsync(CancellationToken ct = default);
    /// <summary>Xe / thiết bị gán cho các bản giáo trình (chỉ đọc, kèm xe).</summary>
    Task<List<VehicleSyllabus>> ListVehicleLinksAsync(CancellationToken ct = default);
    /// <summary>Đặt lại xe / thiết bị của một bản giáo trình (thêm / bỏ liên kết, chưa lưu).</summary>
    Task SetVehiclesAsync(Guid syllabusId, IReadOnlyCollection<Guid> vehicleIds, CancellationToken ct = default);
    /// <summary>Xe / thiết bị theo id, không gồm cái trong thùng rác (chỉ đọc).</summary>
    Task<List<Vehicle>> ListVehiclesAsync(IReadOnlyCollection<Guid> vehicleIds, CancellationToken ct = default);
    /// <summary>Kịch bản kèm giáo trình, mục tiêu, bước (chỉ đọc).</summary>
    Task<List<Scenario>> ListScenariosWithStepsAsync(IReadOnlyCollection<Guid> scenarioIds, CancellationToken ct = default);
}

/// <summary>Lưu mọi thay đổi Postgres trong một giao dịch — BLL gọi một lần ở cuối mỗi nghiệp vụ.</summary>
public interface IUnitOfWork
{
    /// <summary>Ném <see cref="ConcurrencyConflictException"/> khi dòng đã bị người khác sửa (row_version / xmin lệch).</summary>
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

/// <summary>Vi phạm khoá duy nhất (hai yêu cầu cùng ghi một khoá, ví dụ gửi lại cùng sessionId đồng thời).</summary>
public sealed class UniqueViolationException(Exception inner) : Exception("Khoá duy nhất đã tồn tại", inner);

/// <summary>Sửa đồng thời: BLL đổi thành CONCURRENT_EDIT (409) mà không phải biết EF Core.</summary>
public sealed class ConcurrencyConflictException(Exception inner) : Exception("Dữ liệu đã bị người khác sửa", inner);
