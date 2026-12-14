using System.Text.Encodings.Web;
using System.Text.Json;

namespace AGVS.BLL.Modules.Vehicles;

/// <summary>Đọc / ghi các cột jsonb của phương tiện tự thêm (Agent-Rules 01 §8: cột jsonb là string trong C#).</summary>
internal static class VehicleJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static string Write<T>(T value) => JsonSerializer.Serialize(value, Options);

    public static IReadOnlyList<T> ReadList<T>(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<T>>(json, Options) ?? [];

    public static T? Read<T>(string? json) where T : class =>
        string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<T>(json, Options);
}
