namespace AGVS.DAL.Entities;

/// <summary>Giáo trình (syllabi): M-095 (F4D), M-096 (F16D) — nguồn trích dẫn của bước và quy tắc.</summary>
public class Syllabus : Entity
{
    public required string Code { get; set; }
    public required string Title { get; set; }
    public required string Issue { get; set; }
    public required string Revision { get; set; }
    public DateOnly IssueDate { get; set; }
}

/// <summary>
/// Xe / thiết bị dùng một bản giáo trình (Duy 20/12, lệch ERD v7.0 có chủ ý): chọn khi nạp PDF, sửa ở trang Giáo trình. Một bản giáo trình
/// dùng cho nhiều xe, một xe có thể theo nhiều giáo trình.
/// </summary>
public class VehicleSyllabus
{
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public Guid SyllabusId { get; set; }
    public Syllabus Syllabus { get; set; } = null!;
}

/// <summary>Bản đồ sân đỗ (maps): tuyến, vị trí đỗ, điểm xuất phát, vùng tốc độ — mỗi cột là jsonb (SRS 3.11.8, 3.5.4).</summary>
public class ApronMap : Entity
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string Routes { get; set; } = "[]";
    public string Stands { get; set; } = "[]";
    public string StartPoints { get; set; } = "[]";
    /// <summary>Giới hạn tốc độ theo vùng và theo xe (SRS 3.5.4 lưu tại đây).</summary>
    public string SpeedZones { get; set; } = "[]";
}

/// <summary>
/// Kịch bản định sẵn (scenarios): 31 kịch bản S01-F4D-… / S01-F16D-… do đội phát triển seed (BR-09).
/// Thực thể tham gia đặt sẵn, không cấu hình được (BR-35).
/// </summary>
public class Scenario : Entity
{
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public Guid MapId { get; set; }
    public ApronMap Map { get; set; } = null!;
    public Guid SyllabusId { get; set; }
    public Syllabus Syllabus { get; set; } = null!;
    /// <summary>Mã mới chốt 09/11/2026, ví dụ S07-F16D-PushbackA320 (ERD ghi varchar(8) cho mã cũ T-01; nới 32).</summary>
    public required string Code { get; set; }
    public required string Name { get; set; }
    public ExerciseGroup ExerciseGroup { get; set; }
    public required string Description { get; set; }
    public string? ManualSection { get; set; }
    public string? ManualPages { get; set; }
    /// <summary>jsonb: tàu bay, xe khác, nhân viên đặt sẵn — chỉ đọc.</summary>
    public string ApronTraffic { get; set; } = "[]";
    /// <summary>jsonb: sự cố trong danh mục được phép chèn + trigger mặc định (BR-10).</summary>
    public string FaultOptions { get; set; } = "[]";
    /// <summary>jsonb: loại lỗi chấm được trong kịch bản — bắt buộc / tuỳ chọn / theo điều kiện (BE-RULES, lệch ERD có chủ ý).</summary>
    public string RuleOptions { get; set; } = "[]";
    /// <summary>jsonb: trạng thái đầu / cuối theo nhánh (vị trí, máy, móc, chèn…) — sinh từ Unity, dùng kiểm tra bài nhiều giai đoạn có liền mạch không (GĐ2, lệch ERD có chủ ý).</summary>
    public string StateVariants { get; set; } = "[]";
    public string? CompletionTolerances { get; set; }
    /// <summary>
    /// Thời gian ước tính làm xong kịch bản (phút), gồm cả xử lý sự cố bất ngờ trong kịch bản (Duy 07/12, lệch ERD có chủ ý).
    /// Giai đoạn của bài tập dùng số này làm thời gian của giai đoạn: quá thì Unity ghi lỗi STAGE_OVERTIME (Nặng 10); giới hạn
    /// cả bài (exercise_versions.time_limit_min) không được nhỏ hơn tổng các giai đoạn.
    /// </summary>
    public short EstimatedMinutes { get; set; } = 5;
    public CatalogStatus Status { get; set; } = CatalogStatus.Active;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public uint RowVersion { get; set; }

    public ICollection<ScenarioObjective> Objectives { get; set; } = [];
}

/// <summary>Mục tiêu của kịch bản theo thứ tự; mỗi mục tiêu có các bước.</summary>
public class ScenarioObjective : Entity
{
    public Guid ScenarioId { get; set; }
    public Scenario Scenario { get; set; } = null!;
    public short ObjectiveOrder { get; set; }
    /// <summary>INSPECT, START_UP, DRIVE, COUPLE, TOW, CONNECT_TOWBAR, PUSHBACK, PARK, SHUTDOWN…</summary>
    public required string ObjectiveType { get; set; }
    public string Parameters { get; set; } = "{}";
    public ICollection<ScenarioStep> Steps { get; set; } = [];
}

/// <summary>Bước của mục tiêu: hướng dẫn, trích giáo trình, điều khiển được tô sáng (BR-13, BR-29).</summary>
public class ScenarioStep : Entity
{
    public Guid ObjectiveId { get; set; }
    public ScenarioObjective Objective { get; set; } = null!;
    public short StepOrder { get; set; }
    public required string Instruction { get; set; }
    public string? ManualReference { get; set; }
    public string? HighlightKey { get; set; }
    public bool Mandatory { get; set; } = true;
    /// <summary>Khoá Unity dùng để kiểm tra bước đã làm.</summary>
    public required string CheckKey { get; set; }
}

/// <summary>Preset thời tiết (SRS 3.5.2): ngày/đêm không thuộc preset mà thuộc bài.</summary>
public class WeatherPreset : Entity
{
    public required string Name { get; set; }
    public Weather Weather { get; set; }
    public WeatherIntensity? Intensity { get; set; }
    public int VisibilityM { get; set; }
    public decimal SurfaceFriction { get; set; }
    public CatalogStatus Status { get; set; } = CatalogStatus.Active;
}

/// <summary>
/// Quy tắc chấm mặc định (score_rules, SRS 3.5.3): mỗi loại lỗi một dòng + PASS_THRESHOLD, TIME_LIMIT_MIN,
/// OVERSPEED_TOLERANCE_SEC (thay cho bảng system_settings).
/// </summary>
public class ScoreRule : Entity
{
    public required string RuleKey { get; set; }
    public short DefaultValue { get; set; }
    public short MinValue { get; set; }
    public short MaxValue { get; set; }
    public bool Critical { get; set; }
    /// <summary>Nhóm lỗi (SAFETY, PROCEDURE, DRIVING, TIME — <see cref="MistakeGroups"/>); null với dòng cấu hình (ngưỡng đạt, giới hạn thời gian…). Lệch ERD có chủ ý.</summary>
    public string? GroupKey { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

/// <summary>
/// Trọng số chấm điểm do Training Manager chỉnh (nhận xét hội đồng 12/12, lệch ERD có chủ ý): hệ số nhóm lỗi (điểm trừ thật = điểm trừ
/// của quy tắc × hệ số nhóm) và dòng STAGE = trọng số giai đoạn mặc định + khoảng người soạn được chọn. Thêm nhóm / trọng số mới là thêm dòng.
/// </summary>
public class ScoringWeight : Entity
{
    public required string Key { get; set; }
    public required string Label { get; set; }
    public decimal Value { get; set; } = 1m;
    public decimal MinValue { get; set; }
    public decimal MaxValue { get; set; }
    public short DisplayOrder { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

/// <summary>Khoá nhóm lỗi và dòng trọng số giai đoạn của <see cref="ScoringWeight"/>.</summary>
public static class MistakeGroups
{
    public const string Safety = "SAFETY";
    public const string Procedure = "PROCEDURE";
    public const string Driving = "DRIVING";
    public const string Time = "TIME";
    /// <summary>Dòng trọng số giai đoạn: Value = mặc định, Min / Max = khoảng cho phép.</summary>
    public const string Stage = "STAGE";

    /// <summary>Nhóm của loại lỗi (rule_key); null = dòng cấu hình, không phải loại lỗi.</summary>
    public static string? Of(string ruleKey) => ruleKey switch
    {
        "STEP_MISSING" or "STEP_ORDER" or "PARKING_BRAKE" or "DEFECT_NOT_REPORTED" => Procedure,
        "OFF_ROUTE" or "STOP_POSITION" or "CHAIN_UNSTABLE" or "TOW_ANGLE" => Driving,
        "TIME_LIMIT" or "STAGE_OVERTIME" => Time,
        "PASS_THRESHOLD" or "TIME_LIMIT_MIN" or "OVERSPEED_TOLERANCE_SEC" => null,
        _ when ruleKey.StartsWith("LEVEL_", StringComparison.Ordinal) => null, // mốc xếp loại trình độ
        _ => Safety, // va chạm, tốc độ, đèn, tín hiệu, phản ứng sự cố, ra ngoài khu vực, các lỗi Nguy hiểm
    };
}
