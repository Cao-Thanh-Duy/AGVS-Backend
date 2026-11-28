using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Exercises.Dtos;

namespace AGVS.BLL.Modules.Exercises;

/// <summary>
/// Bài nhiều giai đoạn có liền mạch không (GĐ2, Duy 28/11): trạng thái cuối giai đoạn trước phải khớp trạng thái đầu giai đoạn sau
/// (cùng chỗ đỗ, người học, máy, phanh tay, số, móc, chèn). Chỉ cảnh báo — Unity tự chuyển cảnh khi không khớp, bài vẫn lưu / nộp được.
/// Hàm thuần: trạng thái lấy từ <c>scenarios.state_variants</c> (sinh từ bảng ScenarioStates của Unity).
/// </summary>
public static class StageContinuity
{
    /// <summary>Một giai đoạn của bài: nhánh tác giả chọn (null = chưa chọn) và các nhánh của kịch bản.</summary>
    public sealed record Stage(int StageNumber, string? Branch, IReadOnlyList<ScenarioStateVariantDto> Variants);

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper) },
    };

    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    /// <summary>jsonb state_variants → DTO; dữ liệu trống / hỏng thì rỗng (kịch bản chưa có bảng trạng thái).</summary>
    public static IReadOnlyList<ScenarioStateVariantDto> Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return [];
        try
        {
            return JsonSerializer.Deserialize<List<ScenarioStateVariantDto>>(json, Json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Nhánh có tên của kịch bản (bỏ nhánh rỗng của kịch bản một cách làm).</summary>
    public static IReadOnlyList<string> Branches(IReadOnlyList<ScenarioStateVariantDto> variants) =>
        [.. variants.Select(v => v.Branch).Where(b => b.Length > 0).Distinct()];

    /// <summary>
    /// So từng cặp giai đoạn liền nhau. Giai đoạn chưa chọn nhánh thì chọn nhánh khớp nhất — chọn cho cả chuỗi một lần
    /// (nhánh giai đoạn 2 dùng cho cả cặp 1 → 2 lẫn 2 → 3), ít chỗ lệch nhất; bằng nhau thì lấy nhánh đứng trước.
    /// Kịch bản chưa có bảng trạng thái thì bỏ qua cặp đó.
    /// </summary>
    public static IReadOnlyList<StageContinuityDto> Check(IReadOnlyList<Stage> stages)
    {
        var ordered = stages.OrderBy(s => s.StageNumber).ToList();
        if (ordered.Count < 2) return [];
        var options = ordered.Select(Options).ToList();

        // cost[i][k]: ít chỗ lệch nhất của chuỗi 0..i khi giai đoạn i dùng phương án k
        var cost = new List<int[]> { new int[options[0].Count] };
        var from = new List<int[]> { new int[options[0].Count] };
        for (var i = 1; i < ordered.Count; i++)
        {
            var c = new int[options[i].Count];
            var f = new int[options[i].Count];
            for (var k = 0; k < options[i].Count; k++)
            {
                c[k] = int.MaxValue;
                for (var u = 0; u < options[i - 1].Count; u++)
                {
                    var total = cost[i - 1][u] + Count(options[i - 1][u], options[i][k]);
                    if (total < c[k]) { c[k] = total; f[k] = u; }
                }
            }
            cost.Add(c);
            from.Add(f);
        }

        var pick = new int[ordered.Count];
        var last = cost[^1];
        for (var k = 1; k < last.Length; k++)
            if (last[k] < last[pick[^1]]) pick[^1] = k;
        for (var i = ordered.Count - 1; i > 0; i--) pick[i - 1] = from[i][pick[i]];

        var result = new List<StageContinuityDto>();
        for (var i = 1; i < ordered.Count; i++)
        {
            var a = options[i - 1][pick[i - 1]];
            var b = options[i][pick[i]];
            if (a is null || b is null) continue;
            var diffs = Differences(a.End, b.Start, ordered[i - 1].StageNumber, ordered[i].StageNumber);
            result.Add(new StageContinuityDto(ordered[i - 1].StageNumber, ordered[i].StageNumber, diffs.Count == 0, diffs,
                NullIfEmpty(a.Branch), NullIfEmpty(b.Branch)));
        }
        return result;
    }

    /// <summary>Các chỗ lệch giữa cuối giai đoạn trước và đầu giai đoạn sau, câu tiếng Việt cho Web.</summary>
    public static IReadOnlyList<string> Differences(ScenarioStateDto end, ScenarioStateDto start, int fromStage, int toStage)
    {
        var list = new List<string>();
        void Add(string what, string endValue, string startValue) =>
            list.Add($"{what}: giai đoạn {fromStage} kết thúc {endValue}, giai đoạn {toStage} bắt đầu {startValue}");

        if (end.Position != start.Position)
        {
            var gap = Gap(end.Spot, start.Spot);
            Add("Vị trí", $"ở {Place(end)}", $"ở {Place(start)}{gap}");
        }
        if (end.Player != start.Player) Add("Người học", Player(end.Player), Player(start.Player));
        if (end.EngineRunning != start.EngineRunning) Add("Động cơ", Engine(end.EngineRunning), Engine(start.EngineRunning));
        else if (end.Powered != start.Powered) Add("Nguồn điện", Power(end.Powered), Power(start.Powered));
        if (end.ParkingBrake != start.ParkingBrake) Add("Phanh tay", Brake(end.ParkingBrake), Brake(start.ParkingBrake));
        if (!string.Equals(end.Gear, start.Gear, StringComparison.OrdinalIgnoreCase)) Add("Số", $"ở số {end.Gear}", $"ở số {start.Gear}");
        if (end.Hitch != start.Hitch) Add("Móc kéo", Hitch(end.Hitch), Hitch(start.Hitch));
        else if (end.TowbarWheelsUp != start.TowbarWheelsUp) Add("Bánh đỡ cần kéo", Wheels(end.TowbarWheelsUp), Wheels(start.TowbarWheelsUp));
        if (end.Chocked != start.Chocked) Add("Chèn bánh", Chock(end.Chocked), Chock(start.Chocked));
        return list;
    }

    private static List<ScenarioStateVariantDto?> Options(Stage s)
    {
        if (s.Variants.Count == 0) return [null];
        if (!string.IsNullOrWhiteSpace(s.Branch) && s.Variants.FirstOrDefault(v => v.Branch == s.Branch.Trim()) is { } chosen) return [chosen];
        return [.. s.Variants];
    }

    private static int Count(ScenarioStateVariantDto? a, ScenarioStateVariantDto? b) =>
        a is null || b is null ? 0 : Differences(a.End, b.Start, 0, 0).Count;

    private static string? NullIfEmpty(string s) => s.Length == 0 ? null : s;

    private static string Place(ScenarioStateDto s) => string.IsNullOrWhiteSpace(s.PositionNote) ? s.Position : $"{s.PositionNote} ({s.Position})";

    /// <summary>Khoảng cách khi hai chỗ đo theo cùng một vật (cùng là xe / moóc / tàu bay).</summary>
    private static string Gap(SpotDto? a, SpotDto? b)
    {
        if (a is null || b is null || a.Reference != b.Reference) return "";
        var dx = (double)(a.X - b.X);
        var dz = (double)(a.Z - b.Z);
        var metres = Math.Sqrt(dx * dx + dz * dz);
        var parts = new List<string>();
        if (metres >= 0.05) parts.Add($"cách {metres.ToString("0.#", Vi)} m");
        if (a.Yaw is { } ya && b.Yaw is { } yb)
        {
            var turn = Math.Abs((((double)(ya - yb) % 360) + 540) % 360 - 180);
            if (turn >= 1) parts.Add($"lệch hướng {turn.ToString("0", Vi)}°");
        }
        return parts.Count == 0 ? "" : $" — {string.Join(", ", parts)}";
    }

    private static string Player(PlayerPosition p) => p == PlayerPosition.InCab ? "người học trong cabin" : "người học dưới đất";
    private static string Engine(bool on) => on ? "máy đang nổ" : "máy tắt";
    private static string Power(bool on) => on ? "có điện" : "chưa có điện";
    private static string Brake(bool on) => on ? "đã cài phanh tay" : "chưa cài phanh tay";
    private static string Wheels(bool up) => up ? "đã thu bánh đỡ" : "bánh đỡ chạm đất";
    private static string Chock(bool on) => on ? "đã chèn bánh" : "chưa chèn bánh";

    private static string Hitch(HitchState h) => h switch
    {
        HitchState.None => "không kéo gì",
        HitchState.DollyEmpty => "kéo dolly rỗng",
        HitchState.DollyUld => "kéo dolly có ULD",
        HitchState.CargoTrailer => "kéo moóc hàng",
        HitchState.GpuTrailer => "kéo moóc GPU",
        HitchState.TowbarRearHitch => "cần kéo ở móc sau",
        HitchState.TowbarFrontHitch => "cần kéo ở móc trước",
        HitchState.AircraftFrontHitch => "đã nối tàu bay (móc trước)",
        HitchState.AircraftRearHitch => "đã nối tàu bay (móc sau)",
        HitchState.TowbarOnGround => "cần kéo đặt trên bánh đỡ, chưa nối",
        _ => h.ToString(),
    };
}
