using System.Buffers.Binary;
using System.Globalization;
using System.Numerics;
using System.Text.Json;

namespace AGVS.BLL.Modules.Vehicles;

public sealed record GlbNode(string Name, string? Parent, bool HasMesh);

public sealed record GlbClip(string Name, double DurationSec);

public sealed record GlbBounds(IReadOnlyList<double> Min, IReadOnlyList<double> Max);

/// <summary>Kết quả đọc GLB. <c>Errors</c> khác rỗng thì không nhận file, các phần còn lại có thể thiếu.</summary>
public sealed record GlbInfo(
    IReadOnlyList<string> Errors, IReadOnlyList<string> Warnings, IReadOnlyList<GlbNode> Nodes, IReadOnlyList<GlbClip> Clips,
    GlbBounds Bounds, int TriangleCount)
{
    /// <summary>Bộ phận đọc từ node P_ (quy ước clip trạng thái); rỗng khi model không theo quy ước.</summary>
    public IReadOnlyList<GlbPart> Parts { get; init; } = [];
}

/// <summary>
/// Đọc và kiểm GLB 2.0 mà không cần thư viện 3D: chỉ đọc phần JSON, kích thước ảnh và số đếm; không giải nén lưới. Giới hạn theo thứ Unity
/// (glTFast) nạp được lúc chạy, thử trên bản build Windows 14/12: PNG / JPEG / Draco được, WebP / KTX2 / Meshopt không.
/// </summary>
public static partial class GlbReader
{
    private const int MaxNodes = 5_000;
    private const int MaxNameLength = 120;

    private static readonly string[] SupportedRequired =
    [
        "KHR_draco_mesh_compression", "KHR_mesh_quantization", "KHR_texture_transform", "KHR_lights_punctual", "KHR_materials_unlit",
    ];

    public static GlbInfo Read(byte[] file, int maxTriangles, int maxTextureSize)
    {
        var errors = new List<string>();
        var warnings = new List<string>();
        var nodes = new List<GlbNode>();
        var clips = new List<GlbClip>();
        var bounds = new GlbBounds([0, 0, 0], [0, 0, 0]);
        long triangles = 0;
        IReadOnlyList<GlbPart> parts = [];

        if (Split(file) is not var (json, bin) || json.Length == 0)
            return new GlbInfo(["File không phải GLB 2.0. Trong Blender chọn Export → glTF 2.0, Format = glTF Binary (.glb)"], [], [], [], bounds, 0);
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (Str(Prop(root, "asset"), "version") is not { } version || !version.StartsWith("2.", StringComparison.Ordinal))
                errors.Add("Chỉ nhận glTF phiên bản 2");
            CheckExtensions(root, errors);
            CheckBuffers(root, errors);
            CheckImages(root, bin, maxTextureSize, errors);
            ReadScene(root, errors, nodes, ref triangles, ref bounds);
            ReadClips(root, errors, clips);
            parts = ReadParts(root, errors, warnings);
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException or ArgumentException or IndexOutOfRangeException)
        {
            return new GlbInfo(["File GLB bị hỏng, xuất lại từ phần mềm 3D rồi tải lên"], [], [], [], new GlbBounds([0, 0, 0], [0, 0, 0]), 0);
        }

        if (triangles == 0 && errors.Count == 0) errors.Add("Model không có hình khối nào");
        if (triangles > maxTriangles)
            errors.Add($"Model có {Num(triangles)} tam giác, tối đa {Num(maxTriangles)}. Giảm lưới trong Blender (Decimate) rồi xuất lại");

        var meshNodes = nodes.Count(n => n.HasMesh);
        if (meshNodes == 1) warnings.Add("Model gộp thành một khối: chỉ xem được, không chia được bộ phận. Tách các mảnh trong phần mềm 3D nếu cần bộ phận");
        var size = Enumerable.Range(0, 3).Max(i => bounds.Max[i] - bounds.Min[i]);
        if (errors.Count == 0 && size is > 60 or < 0.1)
            warnings.Add($"Cạnh dài nhất là {size.ToString("0.###", CultureInfo.GetCultureInfo("vi-VN"))} m, kiểm tra lại đơn vị khi xuất (phải là mét)");
        return new GlbInfo(errors, warnings, nodes, clips, bounds, (int)Math.Min(triangles, int.MaxValue)) { Parts = parts };
    }

    /// <summary>Tách phần JSON và BIN của GLB; null khi sai khung file.</summary>
    private static (ReadOnlyMemory<byte> Json, ReadOnlyMemory<byte> Bin)? Split(byte[] file)
    {
        if (file.Length < 20 || BinaryPrimitives.ReadUInt32LittleEndian(file) != 0x46546C67
            || BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan(4)) != 2 || BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan(8)) != file.Length)
            return null;
        ReadOnlyMemory<byte> json = default, bin = default;
        long at = 12;
        while (at + 8 <= file.Length)
        {
            var length = BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan((int)at));
            var type = BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan((int)at + 4));
            at += 8;
            if (at + length > file.Length) return null;
            if (type == 0x4E4F534A && json.IsEmpty) json = file.AsMemory((int)at, (int)length);
            else if (type == 0x004E4942 && bin.IsEmpty) bin = file.AsMemory((int)at, (int)length);
            at += length;
        }
        return json.IsEmpty ? null : (json, bin);
    }

    private static void CheckExtensions(JsonElement root, List<string> errors)
    {
        var used = Names(root, "extensionsUsed").ToHashSet(StringComparer.Ordinal);
        if (used.Contains("EXT_texture_webp"))
            errors.Add("Ảnh trong model là WebP, bản mô phỏng không đọc được. Xuất lại từ Blender: mục Material → Images chọn Automatic (PNG / JPEG)");
        foreach (var name in Names(root, "extensionsRequired"))
            if (name != "EXT_texture_webp" && !SupportedRequired.Contains(name) && !name.StartsWith("KHR_materials_", StringComparison.Ordinal))
                errors.Add($"Model dùng phần mở rộng {name} mà bản mô phỏng không đọc được. Tắt phần này khi xuất (nén lưới thì dùng Draco)");
    }

    private static void CheckBuffers(JsonElement root, List<string> errors)
    {
        // Phải trọn trong một file: trỏ ra ngoài thì Unity nạp thiếu, và máy chủ không mở đường dẫn do file tải lên chỉ định
        if (Items(root, "buffers").Any(b => b.TryGetProperty("uri", out _)) || Items(root, "images").Any(i => i.TryGetProperty("uri", out _)))
            errors.Add("Model trỏ tới file bên ngoài. Xuất dạng glTF Binary (.glb) để mọi thứ nằm trong một file");
    }

    private static void CheckImages(JsonElement root, ReadOnlyMemory<byte> bin, int maxSize, List<string> errors)
    {
        var views = Items(root, "bufferViews").ToList();
        foreach (var (image, i) in Items(root, "images").Select((x, i) => (x, i)))
        {
            if (Int(image, "bufferView") is not { } v || v < 0 || v >= views.Count) continue; // ảnh uri đã báo ở CheckBuffers
            var start = Int(views[v], "byteOffset") ?? 0;
            var length = Int(views[v], "byteLength") ?? 0;
            if (start < 0 || length < 0 || (long)start + length > bin.Length) throw new FormatException("bufferView ngoài BIN");
            var name = Str(image, "name") is { Length: > 0 } n ? n : $"#{i + 1}";
            if (ImageSize(bin.Span.Slice(start, length)) is not var (w, h))
            {
                if (Str(image, "mimeType") != "image/webp" || errors.Count == 0) errors.Add($"Ảnh {name} không phải PNG hoặc JPEG");
            }
            else if (w > maxSize || h > maxSize)
                errors.Add($"Ảnh {name} có kích thước {w} × {h}, tối đa {maxSize} × {maxSize} điểm ảnh");
        }
    }

    /// <summary>Kích thước PNG / JPEG đọc từ chính nội dung (không tin mimeType khai trong file); null khi là dạng khác.</summary>
    public static (int Width, int Height)? ImageSize(ReadOnlySpan<byte> data)
    {
        if (data.Length >= 24 && data[..8].SequenceEqual((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
            return (BinaryPrimitives.ReadInt32BigEndian(data[16..]), BinaryPrimitives.ReadInt32BigEndian(data[20..]));
        if (data.Length < 4 || data[0] != 0xFF || data[1] != 0xD8) return null;
        for (var at = 2; at + 9 < data.Length;)
        {
            if (data[at] != 0xFF) return null;
            var marker = data[at + 1];
            if (marker == 0xFF) { at++; continue; }
            // SOF0 – SOF15 trừ DHT (C4), JPG (C8), DAC (CC)
            if (marker is >= 0xC0 and <= 0xCF and not 0xC4 and not 0xC8 and not 0xCC)
                return (BinaryPrimitives.ReadUInt16BigEndian(data[(at + 7)..]), BinaryPrimitives.ReadUInt16BigEndian(data[(at + 5)..]));
            at += 2 + BinaryPrimitives.ReadUInt16BigEndian(data[(at + 2)..]);
        }
        return null;
    }

    private static void ReadScene(JsonElement root, List<string> errors, List<GlbNode> result, ref long triangles, ref GlbBounds bounds)
    {
        var nodes = Items(root, "nodes").ToList();
        var meshes = Items(root, "meshes").ToList();
        var accessors = Items(root, "accessors").ToList();
        var scenes = Items(root, "scenes").ToList();
        if (nodes.Count > MaxNodes)
        {
            errors.Add($"Model có {Num(nodes.Count)} mảnh, tối đa {Num(MaxNodes)}");
            return;
        }
        if (scenes.Count == 0)
        {
            errors.Add("Model không có cảnh (scene) nào");
            return;
        }

        var seen = new bool[nodes.Count];
        var names = new HashSet<string>(StringComparer.Ordinal);
        var min = new Vector3(float.MaxValue);
        var max = new Vector3(float.MinValue);
        // Duyệt bằng ngăn xếp, không đệ quy: file cố ý lồng sâu hoặc vòng tròn không làm tràn bộ nhớ
        var stack = new Stack<(int Index, string? Parent, Matrix4x4 World)>();
        foreach (var r in Ints(scenes[Int(root, "scene") ?? 0], "nodes").Reverse()) stack.Push((r, null, Matrix4x4.Identity));
        while (stack.TryPop(out var item))
        {
            if (item.Index < 0 || item.Index >= nodes.Count || seen[item.Index]) throw new FormatException("Cây node sai");
            seen[item.Index] = true;
            var node = nodes[item.Index];
            var name = Str(node, "name");
            if (string.IsNullOrWhiteSpace(name)) errors.Add($"Có mảnh không tên (số {item.Index}). Đặt tên cho mọi mảnh trong phần mềm 3D");
            else if (name.Length > MaxNameLength || name.Contains('/', StringComparison.Ordinal)) errors.Add($"Tên mảnh \"{Short(name)}\" không hợp lệ: tối đa {MaxNameLength} ký tự, không có dấu /");
            else if (!names.Add(name)) errors.Add($"Trùng tên mảnh \"{name}\". Mỗi mảnh phải có tên riêng");

            var world = Local(node) * item.World;
            var meshIndex = Int(node, "mesh");
            result.Add(new GlbNode(name ?? "", item.Parent, meshIndex is not null));
            if (meshIndex is { } m)
            {
                foreach (var primitive in Items(meshes[m], "primitives"))
                {
                    var position = accessors[Int(Prop(primitive, "attributes"), "POSITION") ?? throw new FormatException("Thiếu POSITION")];
                    long count = Int(primitive, "indices") is { } ix ? Int(accessors[ix], "count") ?? 0 : Int(position, "count") ?? 0;
                    triangles += (Int(primitive, "mode") ?? 4) switch { 4 => count / 3, 5 or 6 => Math.Max(0, count - 2), _ => 0 };
                    if (Vector(position, "min") is { } lo && Vector(position, "max") is { } hi)
                        for (var c = 0; c < 8; c++)
                        {
                            var p = Vector3.Transform(new Vector3((c & 1) == 0 ? lo.X : hi.X, (c & 2) == 0 ? lo.Y : hi.Y, (c & 4) == 0 ? lo.Z : hi.Z), world);
                            min = Vector3.Min(min, p);
                            max = Vector3.Max(max, p);
                        }
                }
            }
            foreach (var child in Ints(node, "children").Reverse()) stack.Push((child, name, world));
            if (errors.Count > 20) return; // đủ để người dùng sửa, không liệt kê vô tận
        }
        if (min.X <= max.X) bounds = new GlbBounds([Round(min.X), Round(min.Y), Round(min.Z)], [Round(max.X), Round(max.Y), Round(max.Z)]);
    }

    private static void ReadClips(JsonElement root, List<string> errors, List<GlbClip> clips)
    {
        var accessors = Items(root, "accessors").ToList();
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var animation in Items(root, "animations"))
        {
            var name = Str(animation, "name");
            if (string.IsNullOrWhiteSpace(name) || name.Length > MaxNameLength) errors.Add("Có animation không tên hoặc tên quá dài. Đặt tên cho từng animation trong phần mềm 3D");
            else if (!names.Add(name)) errors.Add($"Trùng tên animation \"{name}\"");
            else
                clips.Add(new GlbClip(name, Math.Round(Items(animation, "samplers")
                    .Select(s => accessors[Int(s, "input") ?? throw new FormatException("Thiếu input")])
                    .Select(a => a.TryGetProperty("max", out var max) && max.GetArrayLength() > 0 ? max[0].GetDouble() : 0).DefaultIfEmpty(0).Max(), 3)));
        }
    }

    /// <summary>glTF ghi ma trận theo cột với vector cột, trùng thứ tự bộ nhớ với Matrix4x4 (vector hàng) nên chép thẳng được.</summary>
    private static Matrix4x4 Local(JsonElement node)
    {
        if (node.TryGetProperty("matrix", out var m))
        {
            var v = m.EnumerateArray().Select(x => x.GetSingle()).ToArray();
            return new Matrix4x4(v[0], v[1], v[2], v[3], v[4], v[5], v[6], v[7], v[8], v[9], v[10], v[11], v[12], v[13], v[14], v[15]);
        }
        var scale = Vector(node, "scale") ?? Vector3.One;
        var translation = Vector(node, "translation") ?? Vector3.Zero;
        var rotation = node.TryGetProperty("rotation", out var r)
            ? new Quaternion(r[0].GetSingle(), r[1].GetSingle(), r[2].GetSingle(), r[3].GetSingle()) : Quaternion.Identity;
        return Matrix4x4.CreateScale(scale) * Matrix4x4.CreateFromQuaternion(rotation) * Matrix4x4.CreateTranslation(translation);
    }

    private static JsonElement Prop(JsonElement e, string name) => e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) ? v : default;

    private static IEnumerable<JsonElement> Items(JsonElement e, string name) =>
        Prop(e, name) is { ValueKind: JsonValueKind.Array } a ? a.EnumerateArray() : [];

    private static IEnumerable<string> Names(JsonElement e, string name) => Items(e, name).Select(x => x.GetString() ?? "");

    private static IEnumerable<int> Ints(JsonElement e, string name) => Items(e, name).Select(x => x.GetInt32());

    private static string? Str(JsonElement e, string name) => Prop(e, name) is { ValueKind: JsonValueKind.String } v ? v.GetString() : null;

    private static int? Int(JsonElement e, string name) => Prop(e, name) is { ValueKind: JsonValueKind.Number } v ? v.GetInt32() : null;

    private static Vector3? Vector(JsonElement e, string name) =>
        Prop(e, name) is { ValueKind: JsonValueKind.Array } a && a.GetArrayLength() >= 3 ? new Vector3(a[0].GetSingle(), a[1].GetSingle(), a[2].GetSingle()) : null;

    private static double Round(float v) => float.IsFinite(v) ? Math.Round(v, 4) : throw new FormatException("Toạ độ không hợp lệ");

    private static string Num(long n) => n.ToString("#,0", CultureInfo.GetCultureInfo("vi-VN"));

    private static string Short(string s) => s.Length <= 40 ? s : s[..40] + "…";
}
