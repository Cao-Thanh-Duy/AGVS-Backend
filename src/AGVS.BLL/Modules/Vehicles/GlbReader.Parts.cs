using System.Text.Json;
using System.Text.RegularExpressions;

namespace AGVS.BLL.Modules.Vehicles;

/// <summary>Bộ phận đọc từ node <c>P_&lt;mã&gt;</c> của model theo quy ước clip trạng thái.</summary>
/// <param name="Node">Tên node P_ trong file.</param>
/// <param name="Meshes">Tên các mảnh (node có lưới) thuộc bộ phận.</param>
/// <param name="Clip">Clip trạng thái cùng tên mã; null khi bộ phận không chuyển động bằng clip.</param>
public sealed record GlbPart(
    string Code, string Name, string? ParentCode, string Kind, string Node, IReadOnlyList<string> Meshes, GlbClip? Clip, string? Axis,
    string? Color);

public static partial class GlbReader
{
    public const string PartPrefix = "P_";
    public const int MaxPartDepth = 3;

    /// <summary>Loại bộ phận: nhãn, động từ bật / tắt (null khi không có hoạt động).</summary>
    public static readonly IReadOnlyDictionary<string, (string Label, string? On, string? Off)> PartKinds =
        new Dictionary<string, (string, string?, string?)>(StringComparer.Ordinal)
        {
            ["door"] = ("Cửa", "Mở", "Đóng"),
            ["lever"] = ("Cần, tay gạt", "Nâng", "Hạ"),
            ["pin"] = ("Chốt", "Rút", "Cài"),
            ["light"] = ("Đèn", "Bật", "Tắt"),
            ["wheel"] = ("Bánh xe", "Quay", "Dừng"),
            ["group"] = ("Nhóm", null, null),
            ["static"] = ("Cố định", null, null),
        };

    private static readonly string[] ClipKinds = ["door", "lever", "pin"];

    [GeneratedRegex("^[a-z0-9_]{2,32}$")]
    private static partial Regex PartCode();

    /// <summary>
    /// Đọc cây bộ phận: bộ phận cha = node P_ gần nhất phía trên, mảnh thuộc node P_ gần nhất phía trên nó; clip trạng thái tên = mã bộ phận,
    /// chỉ động vào node trong bộ phận, bắt đầu ở giây 0. Model không có node P_ thì không có bộ phận, không lỗi.
    /// </summary>
    private static List<GlbPart> ReadParts(JsonElement root, List<string> errors, List<string> warnings)
    {
        var nodes = Items(root, "nodes").ToList();
        var names = nodes.Select((n, i) => Str(n, "name") ?? $"node {i}").ToList();
        var parent = new Dictionary<int, int>();
        for (var i = 0; i < nodes.Count; i++)
            foreach (var c in Ints(nodes[i], "children"))
                if (c >= 0 && c < nodes.Count) parent.TryAdd(c, i);

        var parts = new SortedDictionary<int, Draft>();
        var codes = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var i = 0; i < nodes.Count; i++)
        {
            if (!names[i].StartsWith(PartPrefix, StringComparison.Ordinal)) continue;
            var code = names[i][PartPrefix.Length..];
            var meta = Prop(Prop(nodes[i], "extras"), "agvs");
            if (!PartCode().IsMatch(code)) errors.Add($"{Short(names[i])}: mã chỉ gồm chữ thường không dấu, số, gạch dưới (2–32 ký tự)");
            if (!codes.TryAdd(code, i)) errors.Add($"{Short(names[i])}: trùng mã với một bộ phận khác");
            var name = Str(meta, "name")?.Trim();
            if (string.IsNullOrEmpty(name)) warnings.Add($"{Short(names[i])}: chưa có tên (extras agvs.name), tạm dùng mã");
            var kind = Str(meta, "kind") ?? "static";
            if (!PartKinds.ContainsKey(kind)) errors.Add($"{Short(names[i])}: loại \"{Short(kind)}\" không có trong danh sách");
            parts[i] = new Draft(code, string.IsNullOrEmpty(name) ? code : name, kind, names[i], Str(meta, "axis"), Str(meta, "color"));
        }
        if (parts.Count == 0) return [];

        Draft? Nearest(int i)
        {
            for (var guard = 0; parent.TryGetValue(i, out var p) && guard < MaxNodes; guard++, i = p)
                if (parts.TryGetValue(p, out var d)) return d;
            return null;
        }
        bool Inside(int node, int partNode)
        {
            for (var guard = 0; guard <= MaxNodes; guard++)
            {
                if (node == partNode) return true;
                if (!parent.TryGetValue(node, out node)) return false;
            }
            return false;
        }

        foreach (var (i, part) in parts) part.Parent = Nearest(i);
        var unassigned = new List<string>();
        for (var i = 0; i < nodes.Count; i++)
        {
            if (Int(nodes[i], "mesh") is null) continue;
            var owner = parts.GetValueOrDefault(i) ?? Nearest(i);
            if (owner is null) unassigned.Add(names[i]);
            else owner.Meshes.Add(names[i]);
        }
        if (unassigned.Count > 0)
            warnings.Add($"{unassigned.Count} mảnh chưa thuộc bộ phận nào: {string.Join(", ", unassigned.Take(6).Select(Short))}{(unassigned.Count > 6 ? "…" : "")}");
        foreach (var part in parts.Values)
        {
            var depth = 1;
            for (var p = part.Parent; p is not null && depth <= MaxPartDepth; p = p.Parent) depth++;
            if (depth > MaxPartDepth) errors.Add($"P_{part.Code}: cây bộ phận sâu quá {MaxPartDepth} cấp");
        }

        var accessors = Items(root, "accessors").ToList();
        foreach (var animation in Items(root, "animations"))
        {
            var clipName = Str(animation, "name") ?? "";
            if (!codes.TryGetValue(clipName, out var node))
            {
                warnings.Add($"Clip \"{Short(clipName)}\" không trùng mã bộ phận nào nên bị bỏ qua");
                continue;
            }
            var part = parts[node];
            if (Items(animation, "channels").Any(c => Int(Prop(c, "target"), "node") is not { } t || !Inside(t, node)))
                errors.Add($"Clip \"{Short(clipName)}\" làm động mảnh ngoài bộ phận {Short(part.Name)}");
            var inputs = Items(animation, "samplers").Select(s => accessors[Int(s, "input") ?? throw new FormatException("Thiếu input")]).ToList();
            var start = inputs.Select(a => Bound(a, "min")).DefaultIfEmpty(0).Min();
            var end = inputs.Select(a => Bound(a, "max")).DefaultIfEmpty(0).Max();
            if (start != 0) errors.Add($"Clip \"{Short(clipName)}\" phải bắt đầu ở giây 0 (đang {Math.Round(start, 3)})");
            if (!(end > 0)) errors.Add($"Clip \"{Short(clipName)}\" không có độ dài");
            part.Clip = new GlbClip(clipName, Math.Round(end, 3));
        }
        foreach (var part in parts.Values)
        {
            if (ClipKinds.Contains(part.Kind) && part.Clip is null)
                errors.Add($"{Short(part.Name)}: loại {PartKinds[part.Kind].Label.ToLowerInvariant()} cần clip \"{part.Code}\"");
            if (part.Kind == "wheel" && part.Axis is not ("x" or "y" or "z"))
                errors.Add($"{Short(part.Name)}: bánh xe cần agvs.axis là x, y hoặc z");
        }

        return [.. parts.Values.Select(p => new GlbPart(p.Code, p.Name, p.Parent?.Code, p.Kind, p.Node, p.Meshes, p.Clip, p.Axis, p.Color))];
    }

    private static double Bound(JsonElement accessor, string name) =>
        accessor.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array && v.GetArrayLength() > 0 ? v[0].GetDouble() : 0;

    private sealed class Draft(string code, string name, string kind, string node, string? axis, string? color)
    {
        public string Code { get; } = code;
        public string Name { get; } = name;
        public string Kind { get; } = kind;
        public string Node { get; } = node;
        public string? Axis { get; } = axis;
        public string? Color { get; } = color;
        public Draft? Parent { get; set; }
        public List<string> Meshes { get; } = [];
        public GlbClip? Clip { get; set; }
    }
}
