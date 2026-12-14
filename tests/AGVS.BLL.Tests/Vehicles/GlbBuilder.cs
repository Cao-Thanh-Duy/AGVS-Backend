using System.Buffers.Binary;
using System.Text;
using System.Text.Json.Nodes;

namespace AGVS.BLL.Tests.Vehicles;

/// <summary>Dựng GLB tối thiểu: mỗi mảnh là một hộp 1 × 1 × 1 m, 12 tam giác (chỉ khai báo số đếm, GlbReader không đọc đỉnh).</summary>
internal sealed class GlbBuilder
{
    private readonly JsonArray _nodes = [];
    private readonly JsonArray _roots = [];
    private readonly JsonArray _animations = [];
    private readonly JsonArray _images = [];
    private readonly JsonArray _views = [];
    private readonly List<byte> _bin = [];
    public JsonObject Root { get; }

    public GlbBuilder(params string[] meshNodes)
    {
        Root = new JsonObject
        {
            ["asset"] = new JsonObject { ["version"] = "2.0" },
            ["scene"] = 0,
            ["scenes"] = new JsonArray(new JsonObject { ["nodes"] = _roots }),
            ["nodes"] = _nodes,
            ["meshes"] = new JsonArray(new JsonObject
            {
                ["primitives"] = new JsonArray(new JsonObject { ["attributes"] = new JsonObject { ["POSITION"] = 0 }, ["indices"] = 1 }),
            }),
            ["accessors"] = new JsonArray(
                new JsonObject { ["count"] = 24, ["min"] = new JsonArray(-0.5, -0.5, -0.5), ["max"] = new JsonArray(0.5, 0.5, 0.5) },
                new JsonObject { ["count"] = 36 },
                new JsonObject { ["count"] = 2, ["min"] = new JsonArray(0), ["max"] = new JsonArray(2.5) }),
            ["bufferViews"] = _views,
            ["images"] = _images,
            ["animations"] = _animations,
        };
        foreach (var name in meshNodes) Node(name);
    }

    public GlbBuilder Node(string? name, JsonObject? extra = null, bool root = true)
    {
        var node = extra ?? [];
        if (name is not null) node["name"] = name;
        if (!node.ContainsKey("children")) node["mesh"] = 0;
        if (root) _roots.Add(_nodes.Count);
        _nodes.Add((JsonNode)node);
        return this;
    }

    public GlbBuilder Clip(string name)
    {
        _animations.Add((JsonNode)new JsonObject { ["name"] = name, ["samplers"] = new JsonArray(new JsonObject { ["input"] = 2, ["output"] = 0 }) });
        return this;
    }

    public GlbBuilder Image(byte[] bytes, string mime)
    {
        _views.Add((JsonNode)new JsonObject { ["byteOffset"] = _bin.Count, ["byteLength"] = bytes.Length });
        _images.Add((JsonNode)new JsonObject { ["name"] = "son", ["mimeType"] = mime, ["bufferView"] = _views.Count - 1 });
        _bin.AddRange(bytes);
        return this;
    }

    public byte[] Build()
    {
        var json = Encoding.UTF8.GetBytes(Root.ToJsonString());
        var file = new byte[12 + 8 + json.Length + 8 + _bin.Count];
        BinaryPrimitives.WriteUInt32LittleEndian(file, 0x46546C67);
        BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(4), 2);
        BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(8), (uint)file.Length);
        BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(12), (uint)json.Length);
        BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(16), 0x4E4F534A);
        json.CopyTo(file, 20);
        BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(20 + json.Length), (uint)_bin.Count);
        BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(24 + json.Length), 0x004E4942);
        _bin.ToArray().CopyTo(file, 28 + json.Length);
        return file;
    }

    public static byte[] Png(int width, int height)
    {
        var png = new byte[33];
        byte[] magic = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        magic.CopyTo(png, 0);
        BinaryPrimitives.WriteInt32BigEndian(png.AsSpan(16), width);
        BinaryPrimitives.WriteInt32BigEndian(png.AsSpan(20), height);
        return png;
    }
}
