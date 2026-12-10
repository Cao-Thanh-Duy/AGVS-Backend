using AGVS.BLL.Modules.Exercises.Dtos;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Exercises;

/// <summary>
/// Mẫu quy tắc chấm cho từng loại lỗi (BE-RULES): sự kiện, cách phát hiện, mức độ, lời nhắc. Dùng cho bài định sẵn và trả kèm
/// <c>ruleOptions</c> của kịch bản để Web dựng quy tắc mặc định; điểm trừ lấy mặc định của score_rules (BR-24).
/// </summary>
public static class RuleTemplates
{
    public sealed record Template(string TriggerEvent, DetectionMethod Detection, Severity Severity, string Feedback);

    private static readonly Dictionary<string, Template> Templates = new(StringComparer.Ordinal)
    {
        ["COLLISION_CRITICAL"] = new("AIRCRAFT_OR_PERSON_COLLISION", DetectionMethod.Contact, Severity.Critical, "Va chạm với tàu bay hoặc người — bài kết thúc."),
        ["COLLISION"] = new("OBSTACLE_COLLISION", DetectionMethod.Contact, Severity.Major, "Va chạm với vật cản hoặc thiết bị."),
        ["OVERSPEED"] = new("SPEED_ABOVE_LIMIT", DetectionMethod.Threshold, Severity.Major, "Vượt quá giới hạn tốc độ."),
        ["OFF_ROUTE"] = new("ROUTE_DEVIATION", DetectionMethod.Zone, Severity.Major, "Ra khỏi tuyến được giao."),
        ["STEP_MISSING"] = new("STEP_SKIPPED", DetectionMethod.Step, Severity.Major, "Bỏ sót bước bắt buộc."),
        ["STEP_ORDER"] = new("STEP_OUT_OF_ORDER", DetectionMethod.Step, Severity.Minor, "Làm sai thứ tự các bước."),
        ["STOP_POSITION"] = new("STOP_OUTSIDE_TARGET", DetectionMethod.Position, Severity.Major, "Dừng sai vị trí chỉ định."),
        ["LIGHTS"] = new("LIGHTS_OFF", DetectionMethod.Duration, Severity.Major, "Chưa bật đèn khi trời tối, mưa hoặc sương mù."),
        ["PARKING_BRAKE"] = new("PARKING_BRAKE_MISUSE", DetectionMethod.Step, Severity.Minor, "Sai thao tác phanh tay."),
        ["CHAIN_UNSTABLE"] = new("CHAIN_JACKKNIFE", DetectionMethod.Threshold, Severity.Major, "Đoàn kéo gập góc, mất ổn định."),
        ["TOW_ANGLE"] = new("TOW_ANGLE_EXCEEDED", DetectionMethod.Threshold, Severity.Major, "Góc kéo vượt giới hạn."),
        ["SIGNAL_IGNORED"] = new("SIGNAL_IGNORED", DetectionMethod.Step, Severity.Major, "Không làm theo tín hiệu / hiệu lệnh."),
        ["DEFECT_NOT_REPORTED"] = new("DEFECT_NOT_REPORTED", DetectionMethod.Step, Severity.Major, "Không báo hư hỏng phát hiện được."),
        ["EMERGENCY_TIMEOUT"] = new("EMERGENCY_TIMEOUT", DetectionMethod.ReactionTime, Severity.Major, "Xử lý sự cố quá chậm."),
        ["TIME_LIMIT"] = new("TIME_LIMIT_EXCEEDED", DetectionMethod.Duration, Severity.Critical, "Hết thời gian làm bài (MSG-41)."),
        ["STAGE_OVERTIME"] = new("STAGE_TIME_EXCEEDED", DetectionMethod.Duration, Severity.Major, "Quá thời gian ước tính của giai đoạn."),
        ["OUT_OF_BOUNDS"] = new("OUT_OF_OPERATING_AREA", DetectionMethod.Duration, Severity.Critical, "Ra ngoài khu vực hoạt động quá 10 giây — bài kết thúc."),
        // Duy 09/12 (contract.45): loại lỗi Nguy hiểm riêng, đánh rớt bài
        ["TOW_ANGLE_LIMIT"] = new("TOW_ANGLE_LIMIT_EXCEEDED", DetectionMethod.Threshold, Severity.Critical, "Gãy cần kéo hoặc góc càng mũi vượt giới hạn — bài kết thúc."),
        ["CHAIN_JACKKNIFE"] = new("CHAIN_JACKKNIFE", DetectionMethod.Threshold, Severity.Critical, "Đoàn moóc / dolly gập góc, gãy móc — bài kết thúc."),
        ["UNDER_AIRCRAFT"] = new("UNDER_AIRCRAFT", DetectionMethod.Zone, Severity.Critical, "Đi dưới thân, cánh hoặc động cơ tàu bay — bài kết thúc."),
        ["HITCH_PIN_MISSING"] = new("HITCH_PIN_MISSING", DetectionMethod.Step, Severity.Critical, "Cho xe chạy khi chốt chặn móc kéo chưa cài — bài kết thúc."),
        ["STOP_POSITION_FAIL"] = new("STOP_POSITION_FAILED", DetectionMethod.Position, Severity.Critical, "Đỗ sai chỗ chỉ định quá thời gian cho phép — bài kết thúc."),
        ["LEAVE_SEAT_RUNNING"] = new("LEAVE_SEAT_ENGINE_RUNNING", DetectionMethod.Step, Severity.Critical, "Rời ghế lái khi máy còn nổ — bài kết thúc."),
        ["UNSAFE_OPERATION"] = new("UNSAFE_OPERATION", DetectionMethod.Step, Severity.Critical, "Thao tác nguy hiểm sai quy trình an toàn — bài kết thúc."),
    };

    public static Template For(string ruleKey) =>
        Templates.TryGetValue(ruleKey, out var t) ? t : new(ruleKey, DetectionMethod.Step, Severity.Major, ruleKey);

    /// <summary>Quy tắc MISTAKE theo mẫu; OVERSPEED nhận ngưỡng km/h, giữ 2 giây như Unity.</summary>
    public static EvaluationRuleDto Build(string ruleKey, int penalty, string source, decimal? speedKmh = null, bool? critical = null)
    {
        var t = For(ruleKey);
        var overspeed = ruleKey == "OVERSPEED";
        var feedback = overspeed && speedKmh is { } s ? $"Vượt quá giới hạn {s:0.#} km/h." : t.Feedback;
        return new EvaluationRuleDto(RuleKind.Mistake, ruleKey, t.TriggerEvent, t.Detection,
            overspeed ? speedKmh : null, overspeed ? 2 : null, null, null, SeverityScale.Of(penalty, critical ?? ruleKey == "COLLISION_CRITICAL"), penalty, feedback,
            ruleKey == "COLLISION_CRITICAL" ? "SRS BR-16" : source);
    }
}
