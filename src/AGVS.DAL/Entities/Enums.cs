namespace AGVS.DAL.Entities;

/// <summary>
/// 4 vai trò. Launcher/Unity: Trainee, Instructor, TrainingManager (CLIENT_ACCESS); Portal: Admin, TrainingManager,
/// Instructor. JSON dạng UPPER_SNAKE (TRAINING_MANAGER…) theo hợp đồng 0.3; CSDL và claim JWT giữ tên C#.
/// </summary>
public enum UserRole
{
    Admin,
    TrainingManager,
    Instructor,
    Trainee,
}

/// <summary>
/// BLISS-FOX F16D = xe kéo đẩy tàu bay dùng towbar; F4D = xe đầu kéo dolly. Towbar, Dolly = thiết bị kéo đẩy (không tự chạy):
/// có bộ phận + thông số để tìm hiểu như xe (Unity S-02 tab "Thiết bị kéo đẩy") nhưng không có kịch bản, tốc độ, và không tính vào
/// "còn ít nhất một xe đang dùng" (LAST_ACTIVE_VEHICLE).
/// </summary>
public enum VehicleKind
{
    TowbarTug,
    BaggageTractor,
    Towbar,
    Dolly,
    /// <summary>Phương tiện Training Manager tạo trên Portal (contract.54): loại thật nằm ở <see cref="VehicleType"/>, chỉ để Tìm hiểu xe.</summary>
    Custom,
}

/// <summary>Trạng thái phương tiện: Draft = đang soạn trên Portal, chỉ Training Manager thấy, không gửi cho Unity.</summary>
public enum VehicleStatus
{
    Draft,
    Active,
    Retired,
}

/// <summary>Model 3D có sẵn trong bản build Unity, hay file GLB tải lên từ Portal (Unity tải về lúc chạy).</summary>
public enum ModelSource
{
    BuiltIn,
    Uploaded,
}

/// <summary>Nhóm của loại phương tiện = tab ở màn chọn phương tiện của Unity (S-02).</summary>
public enum VehicleGroup
{
    Vehicle,
    Equipment,
}

/// <summary>Bộ phận chạy chính sáng màu chính, bộ phận chạy theo sáng màu phụ (MotionRole của Unity).</summary>
public enum MotionRole
{
    Primary,
    Secondary,
}

public static class VehicleKinds
{
    /// <summary>Xe lái được (có kịch bản, giới hạn tốc độ); Towbar / Dolly là thiết bị đi kèm.</summary>
    public static bool IsDrivable(this VehicleKind kind) => kind is VehicleKind.TowbarTug or VehicleKind.BaggageTractor;
}

public enum TimeOfDay
{
    Day,
    Night,
}

public enum Weather
{
    Clear,
    Rain,
    Fog,
}

/// <summary>Ứng dụng được phát hành: bộ cài Launcher (trang Web cho tải, Launcher tự cập nhật, BR-45) hoặc bản build Unity (Launcher cập nhật).</summary>
public enum ReleaseApp
{
    Launcher,
    Simulator,
}

/// <summary>Trạng thái tài khoản (users.status): chỉ ACTIVE mới đăng nhập được.</summary>
public enum UserStatus
{
    Active,
    Inactive,
}

/// <summary>Khoá học đang mở nhận lớp mới hay đã kết thúc (lớp cũ vẫn giữ nguyên).</summary>
public enum CourseStatus
{
    Active,
    Ended,
}

/// <summary>Vòng đời lớp (hội đồng 12/12): sắp mở → đang học → đã kết thúc; kết thúc nhầm thì mở lại được.</summary>
public enum ClassStatus
{
    Active,
    Archived,
    Planned,
}

public enum ReleaseStatus
{
    Published,
    Withdrawn,
    /// <summary>Đã có bản mới hơn của cùng ứng dụng thay thế (rollback phát hành lại được).</summary>
    Superseded,
}

/// <summary>Trạng thái dữ liệu danh mục (xe, kịch bản, preset thời tiết): retire thì ẩn với học viên, lịch sử giữ nguyên.</summary>
public enum CatalogStatus
{
    Active,
    Retired,
}

/// <summary>Nhóm bài của kịch bản (SRS Table 26).</summary>
public enum ExerciseGroup
{
    VehicleCheck,
    BasicDriving,
    TrailerTransport,
    TowbarConnection,
    Pushback,
}

public enum WeatherIntensity
{
    Light,
    Moderate,
    Heavy,
}

/// <summary>LEARN = bài học 1 stage của một kịch bản; PRACTICE = 10 bài định sẵn; CUSTOM = bài giảng viên soạn.</summary>
public enum ExercisePurpose
{
    Learn,
    Practice,
    Custom,
}

public enum ExerciseStatus
{
    Active,
    Retired,
}

/// <summary>Vòng đời Exercise Version (BR-19, SDD §6.1).</summary>
public enum VersionStatus
{
    Draft,
    Pending,
    Ready,
    Published,
    Returned,
    Retired,
}

/// <summary>MISTAKE = lỗi trừ điểm (bắt buộc có score_rule); REACTION = thời gian phản ứng sự cố.</summary>
public enum RuleKind
{
    Mistake,
    Reaction,
}

/// <summary>
/// Mức độ lỗi (Duy 25/11) — suy từ điểm trừ, không chọn tay: Nhẹ 0–5, Nặng 6–10, Rất nặng 11–30, Nghiêm trọng ≥ 31 (vẫn làm tiếp);
/// Nguy hiểm = loại lỗi đánh dấu critical ở score_rules (va chạm tàu bay / người, 100 điểm) → đánh rớt bài. Thứ tự tăng dần (so sánh được);
/// tên lưu CSDL tối đa 8 ký tự (cột varchar(8)).
/// </summary>
public enum Severity
{
    Minor,
    Major,
    /// <summary>Rất nặng.</summary>
    Severe,
    /// <summary>Nghiêm trọng — trừ nhiều nhưng không đánh rớt.</summary>
    Serious,
    /// <summary>Nguy hiểm — đánh rớt bài (BR-16, BR-17).</summary>
    Critical,
}

/// <summary>Cách lấy điểm bài giao khi học viên làm nhiều lượt (Duy 28/11).</summary>
public enum ScoringMethod
{
    /// <summary>Điểm cao nhất (BR-27, mặc định).</summary>
    Best,
    /// <summary>Lượt làm gần nhất.</summary>
    Latest,
    /// <summary>Trung bình các lượt có điểm; đạt khi trung bình ≥ ngưỡng đạt của bài.</summary>
    Average,
    /// <summary>Chỉ lượt đầu tiên.</summary>
    First,
}

public enum ClassExerciseStatus
{
    Open,
    Cancelled,
    Closed,
}

/// <summary>Mọi phiên tập đều thuộc một enrollment (Agent-Rules 01 §8).</summary>
public enum EnrollmentType
{
    Learn,
    Practice,
    Assigned,
    TestRun,
    Demo,
}

public enum EnrollmentStatus
{
    NotStarted,
    Passed,
    NotPassed,
    Completed,
}

public enum SessionOutcome
{
    InProgress,
    Completed,
    Passed,
    Failed,
    Aborted,
}

public enum StageOutcome
{
    Passed,
    Failed,
}

/// <summary>Cách vào giai đoạn của bài nhiều giai đoạn (GĐ4): nối tiếp giai đoạn trước, hay bản mô phỏng đặt lại xe vì không khớp.</summary>
public enum StageEntry
{
    Continued,
    AutoTransition,
}

public enum StepState
{
    Pending,
    Completed,
    Missing,
    OutOfOrder,
    /// <summary>Phiên học: bước làm sai đã được giải thích (BR-29).</summary>
    Explained,
}
