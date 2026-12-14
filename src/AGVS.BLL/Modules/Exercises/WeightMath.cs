using System.Globalization;
using System.Text.Json;

using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Exercises;

/// <summary>
/// Trọng số chấm điểm (nhận xét hội đồng 12/12). Điểm trừ thật = điểm trừ của quy tắc × hệ số nhóm lỗi (làm tròn, tối đa 100);
/// điểm bài = trung bình có trọng số của các giai đoạn. Hệ số nhóm chụp vào phiên bản bài lúc lưu (<see cref="ExerciseVersion.GroupWeights"/>),
/// nên bài đã duyệt / đang giao không đổi luật khi Training Manager chỉnh (BR-20).
/// </summary>
public static class WeightMath
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = null };

    public static short Weighted(short penalty, decimal weight) =>
        (short)Math.Min(100m, Math.Round(penalty * weight, MidpointRounding.AwayFromZero));

    /// <summary>Hệ số của nhóm; nhóm không có trong bản chụp (bài cũ, dòng cấu hình) là 1.</summary>
    public static decimal Of(IReadOnlyDictionary<string, decimal> weights, string? group) =>
        group is not null && weights.TryGetValue(group, out var w) ? w : 1m;

    public static IReadOnlyDictionary<string, decimal> Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new Dictionary<string, decimal>();
        return JsonSerializer.Deserialize<Dictionary<string, decimal>>(json, Json) ?? [];
    }

    /// <summary>Bản chụp hệ số nhóm lỗi (bỏ dòng STAGE), khoá theo thứ tự để so sánh được.</summary>
    public static string Snapshot(IEnumerable<ScoringWeight> rows) =>
        JsonSerializer.Serialize(rows.Where(r => r.Key != MistakeGroups.Stage).OrderBy(r => r.Key, StringComparer.Ordinal)
            .ToDictionary(r => r.Key, r => r.Value), Json);

    /// <summary>Hai bản chụp cùng hệ số (thiếu = 1).</summary>
    public static bool Same(string? a, string? b)
    {
        var x = Read(a);
        var y = Read(b);
        return x.Keys.Union(y.Keys).All(k => Of(x, k) == Of(y, k));
    }

    public static string Format(decimal w) => w.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ',');
}
