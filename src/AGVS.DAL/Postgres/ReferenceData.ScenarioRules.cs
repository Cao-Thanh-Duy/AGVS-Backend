using System.Text.Json;

namespace AGVS.DAL.Postgres;

// Quy tắc chấm điểm theo kịch bản (BE-RULES, Duy 24/11). Nguồn: lỗi mà bài học Unity thật sự ghi (MistakeTypes.* trong
// AGVS-Simulation .../Scripts/Runtime/Scenarios/*Lesson*.cs, cộng bài "bản 2" của S01 / S03 / S04 F16D và DollyTowSession),
// rà 24/11/2026. Unity đổi lỗi của bài học thì rà lại bằng tools/scenario-rules/scan.cjs rồi sửa bảng này.
//   REQUIRED     luôn có trong stage, người soạn chỉ chỉnh điểm trừ.
//   OPTIONAL     người soạn thêm / bỏ được.
//   CONDITIONAL  chỉ dùng được khi stage có điều kiện: NIGHT_OR_WEATHER (đêm, mưa, sương — phải bật đèn pha) hoặc FAULT (có sự cố).
// Loại lỗi không có trong bảng của kịch bản thì không gắn vào stage được (bài học Unity không bao giờ ghi lỗi đó).
// COLLISION_CRITICAL bắt buộc ở mọi kịch bản (BR-16, BR-23). TIME_LIMIT là quy tắc của cả bài (hết giờ → MSG-41), không nằm ở đây.
public static partial class ReferenceData
{
    private const string Cc = "COLLISION_CRITICAL", Col = "COLLISION", Over = "OVERSPEED", Off = "OFF_ROUTE", Order = "STEP_ORDER",
        Missing = "STEP_MISSING", Stop = "STOP_POSITION", Brake = "PARKING_BRAKE", Tow = "TOW_ANGLE", Chain = "CHAIN_UNSTABLE",
        Signal = "SIGNAL_IGNORED", Defect = "DEFECT_NOT_REPORTED", Lights = "LIGHTS", Emergency = "EMERGENCY_TIMEOUT";
    // Loại lỗi Nguy hiểm riêng (Duy 09/12, contract.45): Unity ghi khi lỗi thường ở mức Nghiêm trọng (MistakeTypes.Resolve) — bắt buộc ở mọi
    // kịch bản bài học Unity có thể ghi, như COLLISION_CRITICAL; score_rules critical 100 / 100 / 100
    private const string TowLimit = "TOW_ANGLE_LIMIT", Jack = "CHAIN_JACKKNIFE", Under = "UNDER_AIRCRAFT", Pin = "HITCH_PIN_MISSING",
        StopFail = "STOP_POSITION_FAIL", Seat = "LEAVE_SEAT_RUNNING", Unsafe = "UNSAFE_OPERATION";

    /// <summary>Mã quy tắc của cả bài, không gắn theo kịch bản.</summary>
    public const string TimeLimitRule = "TIME_LIMIT";

    /// <summary>Quá thời gian ước tính của giai đoạn (Duy 07/12): mọi giai đoạn đều chấm được, như TIME_LIMIT.</summary>
    public const string ScenarioOvertimeRule = "STAGE_OVERTIME";

    /// <summary>Ra ngoài khu vực hoạt động quá 10 giây (Thái An 08/12): chí mạng, 0 điểm; Unity tự ghi ở mọi bài lái, không cần gắn vào giai đoạn.</summary>
    public const string OutOfBoundsRule = "OUT_OF_BOUNDS";

    private sealed record RuleSet(string[] Required, string[] Optional, bool LightsAtNight = true);

    // Lớp lồng: khởi tạo khi dùng lần đầu — Scenarios (file partial khác) gọi RuleOptions lúc khởi tạo static, thứ tự giữa các file partial không xác định
    private static class RuleTable
    {
        public static readonly Dictionary<string, RuleSet> Sets = new()
        {
            ["S01-F4D-KiemTraXe"] = new([Cc, Order, Missing, Defect, Unsafe], [Brake], LightsAtNight: false),
            ["S02-F4D-KhoiDong"] = new([Cc, Order, Missing], [Brake], LightsAtNight: false),
            ["S03-F4D-TienLuiLai"] = new([Cc, Order, Missing, Stop, StopFail, Seat], [Over, Off, Brake]),
            ["S04-F4D-DungDoTatMay"] = new([Cc, Order, Missing, Stop, StopFail, Seat], [Over, Brake]),
            ["S05-F4D-DollyXeNangULD"] = new([Cc, Order, Stop, Chain, Jack, Under, StopFail], [Col, Over, Off, Brake, Signal]),
            ["S06-F4D-XeHangBangChuyen"] = new([Cc, Order, Stop, Chain, Jack, Under, StopFail, Seat], [Col, Over, Off, Brake, Signal]),
            ["S07-F4D-RoMoocGPU"] = new([Cc, Order, Stop, Chain, Jack, Under, StopFail, Seat, Unsafe], [Over, Off, Brake, Signal]),
            ["S08-F4D-LuiDollyVaoO"] = new([Cc, Order, Missing, Stop, Chain, Jack, Seat], [Col, Over, Brake]),
            ["S09-F4D-NoiThaoRoMooc"] = new([Cc, Order, Missing, Jack, Pin, Seat], [Col, Brake, Chain]),
            ["S10-F4D-KeoDuongCongVu"] = new([Cc, Order, Stop, Chain, Jack, Under, StopFail, Seat], [Col, Over, Off, Brake]),
            ["S01-F16D-KiemTraXeVaCan"] = new([Cc, Order, Defect, Unsafe], [Brake, Missing], LightsAtNight: false),
            ["S02-F16D-KhoiDong"] = new([Cc, Order, Missing, Seat, Unsafe], [Brake], LightsAtNight: false),
            ["S03-F16D-TienLuiCheDoLai"] = new([Cc, Order, Missing, Stop, StopFail, Seat], [Col, Over, Off, Brake]),
            ["S04-F16D-DungDoTatMay"] = new([Cc, Order, Stop, StopFail, Seat, Unsafe], [Col, Over, Brake, Missing]),
            // S05: đèn xoay bắt buộc mọi lúc nên LIGHTS là tuỳ chọn thường, không theo điều kiện
            ["S05-F16D-ChayKemCan"] = new([Cc, Order, Missing, Stop, Tow, TowLimit, StopFail, Unsafe], [Col, Over, Signal, Lights], LightsAtNight: false),
            // Duy 09/12 (đồng bộ Unity): gãy cần kéo ≥ 90° ghi TOW_ANGLE Nghiêm trọng ở S06, S09 – S13-F16D; chốt móc chưa cài khi chạy ghi STEP_MISSING ở S16 / S18-F4D
            ["S06-F16D-TiepCanNoiCan"] = new([Cc, Order, Missing, TowLimit, Unsafe], [Over, Brake, Tow]),
            ["S07-F16D-PushbackA320"] = new([Cc, Order, Missing, Stop, Tow, TowLimit, StopFail, Unsafe], [Over, Off]),
            ["S08-F16D-KeoTienA320"] = new([Cc, Order, Missing, Stop, Tow, TowLimit, StopFail, Unsafe], [Over, Off]),
            ["S09-F16D-LapThaoCan"] = new([Cc, Order, Missing, Stop, TowLimit, Unsafe], [Col, Brake, Tow]),
            // S10 (GĐ5): lắp như S09 LẮP rồi chạy kèm cần như S05 — đèn xoay bắt buộc mọi lúc nên LIGHTS là tuỳ chọn thường
            ["S10-F16D-LapCanTaiBai"] = new([Cc, Order, Missing, Stop, Tow, TowLimit, Unsafe], [Col, Over, Brake, Lights], LightsAtNight: false),
            // S11 (GĐ5): xe đứng yên, người hỗ trợ chuyển cần — lỗi thứ tự / thao tác khi chưa giữ xe / va chạm
            ["S11-F16D-ChuyenCanMocTruoc"] = new([Cc, Order, TowLimit, Unsafe], [Col, Brake, Tow]),
            // S12 (GĐ5): tách cần rồi chạy không tải — quá tốc độ, dừng sai đích
            ["S12-F16D-CatCanVeBai"] = new([Cc, Order, Stop, TowLimit, Unsafe], [Col, Over, Brake, Tow]),
            // S11-F4D (GĐ5): thu chèn rồi khởi động như S02-F4D, xe đứng yên — thiếu bước thu chèn, sai thứ tự, nhả phanh tay
            ["S11-F4D-KhoiDongTaiBai"] = new([Cc, Order, Missing, Seat], [Brake], LightsAtNight: false),
            // S12-F4D (GĐ5): nối như S09-F4D rồi kéo tới ô tập kết — thêm dừng sai chỗ
            ["S12-F4D-NoiDollyRaTapKet"] = new([Cc, Order, Missing, Stop, Jack, Pin, Seat], [Col, Brake, Chain]),
            // S13-F4D (GĐ5): rời xe nâng như S05-F4D — quá 5 km/h, dưới cánh, chạy trước tín hiệu, dừng sai điểm chờ
            ["S13-F4D-RoiXeNangVeDiemCho"] = new([Cc, Order, Stop, Chain, Jack, Under, Seat, Unsafe], [Col, Over, Off, Brake, Signal]),
            // S14-F4D (GĐ5): kéo vào ô rồi tháo như S09-F4D, chạy về khung trắng — thêm dừng sai chỗ
            ["S14-F4D-TraDollyVeBai"] = new([Cc, Order, Missing, Stop, Jack, Pin, Seat], [Col, Brake, Chain]),
            // S13-F16D (GĐ5): phần THÁO như S09-F16D sau kéo tiến (cần ở móc sau), tiến ra điểm tổ bay nhìn thấy
            ["S13-F16D-ThaoCanSauKeoTien"] = new([Cc, Order, Missing, Stop, TowLimit, Unsafe], [Col, Brake, Tow]),
            // GĐ7 S15 – S18-F4D: nối / tháo moóc như S12 / S14-F4D + tuyến đường công vụ như S10-F4D (quá tốc độ vùng, ra khỏi làn, dưới cánh,
            // không nhường tàu bay ở X1, dừng trên đường công vụ, gập đoàn) — F4DTrailerRunLesson
            ["S15-F4D-NoiMoocHangRaBangChuyen"] = new([Cc, Order, Missing, Chain, Jack, Under, Pin, Seat], [Col, Over, Off, Stop, Brake]),
            ["S16-F4D-TraMoocHangVeBai"] = new([Cc, Order, Chain, Jack, Under, Pin, Seat], [Col, Over, Off, Stop, Brake, Missing]),
            ["S17-F4D-NoiGpuRaTauBay"] = new([Cc, Order, Missing, Chain, Jack, Under, Pin, Seat], [Col, Over, Off, Stop, Brake]),
            ["S18-F4D-ThaoGpuVeBai"] = new([Cc, Order, Jack, Under, Pin, Seat], [Col, Over, Off, Stop, Brake, Chain, Missing]),
        };
    }

    /// <summary>jsonb <c>scenarios.rule_options</c>: <c>[{ ruleKey, requirement, condition }]</c>; sự cố cho phép thì thêm EMERGENCY_TIMEOUT (FAULT).</summary>
    private static string RuleOptions(string code, bool hasFaults)
    {
        var set = RuleTable.Sets[code];
        var items = new List<object>();
        items.AddRange(set.Required.Select(k => new { ruleKey = k, requirement = "REQUIRED", condition = (string?)null }));
        items.AddRange(set.Optional.Select(k => new { ruleKey = k, requirement = "OPTIONAL", condition = (string?)null }));
        if (set.LightsAtNight) items.Add(new { ruleKey = Lights, requirement = "CONDITIONAL", condition = (string?)"NIGHT_OR_WEATHER" });
        if (hasFaults) items.Add(new { ruleKey = Emergency, requirement = "CONDITIONAL", condition = (string?)"FAULT" });
        return JsonSerializer.Serialize(items);
    }
}
