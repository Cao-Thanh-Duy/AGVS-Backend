using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

using AGVS.BLL.Common;

namespace AGVS.BLL.Modules.Vehicles;

public sealed record ParamOptionDto(string Value, string Label);

/// <summary>Một ô nhập của kiểu chuyển động (action_types.param_schema). Web sinh form từ đây, máy chủ kiểm giá trị theo đây.</summary>
public sealed record ActionParamDto(
    string Key, string Label, string Type, bool Required = false, double? Min = null, double? Max = null, string? Unit = null,
    IReadOnlyList<ParamOptionDto>? Options = null, string? DefaultValue = null);

/// <summary>Giá trị tham số dạng có kiểu cho Unity (JsonUtility không đọc được object tuỳ ý): chỉ trường đúng kiểu có giá trị.</summary>
public sealed record ClientMotionParamDto(string Key, double Number, string Text, bool Flag, IReadOnlyList<double> Vector);

public static partial class MotionParams
{
    private const double VectorLimit = 1_000;

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex ColorPattern();

    /// <summary>
    /// Kiểm giá trị gửi lên theo param_schema, điền giá trị mặc định, trả jsonb để lưu. Khoá lạ báo lỗi (gõ sai tên khoá mà im lặng thì chuyển
    /// động chạy bằng giá trị mặc định, rất khó thấy).
    /// </summary>
    public static string Normalize(IReadOnlyList<ActionParamDto> schema, JsonElement? input, IReadOnlyCollection<string> clips, string field, List<ErrorDetail> errors,
        IReadOnlyCollection<string>? stateParts = null)
    {
        var result = new JsonObject();
        var given = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        if (input is { ValueKind: JsonValueKind.Object } o)
            foreach (var p in o.EnumerateObject()) given[p.Name] = p.Value;
        foreach (var unknown in given.Keys.Where(k => schema.All(s => s.Key != k)))
            errors.Add(new ErrorDetail($"{field}.{unknown}", "Kiểu chuyển động này không có tham số này"));

        foreach (var p in schema)
        {
            var at = $"{field}.{p.Key}";
            var has = given.TryGetValue(p.Key, out var value) && value.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined)
                && !(value.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(value.GetString()));
            if (!has)
            {
                if (p.Required) errors.Add(new ErrorDetail(at, $"Nhập {Lower(p.Label)}"));
                else if (p.DefaultValue is { } d) result[p.Key] = Default(p.Type, d);
                continue;
            }
            var (node, error) = Check(p, value, clips, stateParts ?? []);
            if (error is not null) errors.Add(new ErrorDetail(at, error));
            else result[p.Key] = node;
        }
        return result.ToJsonString();
    }

    private static (JsonNode? Node, string? Error) Check(ActionParamDto p, JsonElement v, IReadOnlyCollection<string> clips, IReadOnlyCollection<string> stateParts)
    {
        switch (p.Type)
        {
            case "NUMBER":
                if (v.ValueKind != JsonValueKind.Number || !double.IsFinite(v.GetDouble())) return (null, $"{p.Label} phải là số");
                var n = v.GetDouble();
                if (n < p.Min || n > p.Max) return (null, $"{p.Label} phải từ {Num(p.Min)} đến {Num(p.Max)}{(p.Unit is null ? "" : " " + p.Unit)}");
                return (JsonValue.Create(n), null);
            case "VECTOR3":
                if (ReadVector(v) is not { } vector) return (null, $"{p.Label} phải gồm 3 số, mỗi số trong khoảng ±{VectorLimit:0}");
                if (p.Required && vector.All(x => Math.Abs(x) < 1e-6)) return (null, $"{p.Label} không được bằng 0 cả ba chiều");
                return (new JsonArray([.. vector.Select(x => (JsonNode)x)]), null);
            case "BOOLEAN":
                return v.ValueKind is JsonValueKind.True or JsonValueKind.False ? (JsonValue.Create(v.GetBoolean()), null) : (null, $"{p.Label} phải là có hoặc không");
        }
        if (v.ValueKind != JsonValueKind.String) return (null, $"{p.Label} phải là chữ");
        var text = v.GetString()!.Trim();
        return p.Type switch
        {
            "CHOICE" when p.Options?.Any(x => x.Value == text) != true => (null, $"{p.Label}: chọn một giá trị trong danh sách"),
            "COLOR" when !ColorPattern().IsMatch(text) => (null, $"{p.Label} phải có dạng #RRGGBB"),
            "CLIP" when !clips.Contains(text) => (null, $"Model không có animation \"{text}\""),
            "COMPONENT" when !stateParts.Contains(text) => (null, $"{p.Label}: chọn bộ phận có clip trạng thái trong model"),
            "TEXT" when text.Length > (p.Max ?? 200) => (null, $"{p.Label} tối đa {Num(p.Max ?? 200)} ký tự"),
            _ => (JsonValue.Create(text), null),
        };
    }

    /// <summary>[x,y,z] hữu hạn trong ±1000 m; null khi sai dạng.</summary>
    public static double[]? ReadVector(JsonElement v)
    {
        if (v.ValueKind != JsonValueKind.Array || v.GetArrayLength() != 3) return null;
        var values = new double[3];
        for (var i = 0; i < 3; i++)
        {
            if (v[i].ValueKind != JsonValueKind.Number) return null;
            values[i] = v[i].GetDouble();
        }
        return IsVector(values) ? values : null;
    }

    public static bool IsVector(IReadOnlyList<double>? v) => v is { Count: 3 } && v.All(x => double.IsFinite(x) && Math.Abs(x) <= VectorLimit);

    public static IReadOnlyList<ClientMotionParamDto> ForClient(string json) =>
        JsonNode.Parse(json) is not JsonObject o ? [] : [.. o.Where(p => p.Value is not null).Select(p => p.Value switch
        {
            JsonArray a => new ClientMotionParamDto(p.Key, 0, "", false, [.. a.Select(x => x!.GetValue<double>())]),
            JsonValue v when v.TryGetValue<bool>(out var flag) => new ClientMotionParamDto(p.Key, 0, "", flag, []),
            JsonValue v when v.TryGetValue<string>(out var text) => new ClientMotionParamDto(p.Key, 0, text, false, []),
            _ => new ClientMotionParamDto(p.Key, p.Value!.GetValue<double>(), "", false, []),
        })];

    private static JsonNode? Default(string type, string value) => type switch
    {
        "NUMBER" => JsonValue.Create(double.Parse(value, CultureInfo.InvariantCulture)),
        "BOOLEAN" => JsonValue.Create(value == "true"),
        _ => JsonValue.Create(value),
    };

    private static string Num(double? d) => d is { } v ? v.ToString("0.####", CultureInfo.GetCultureInfo("vi-VN")) : "";

    private static string Lower(string label) => label.Length == 0 ? label : char.ToLowerInvariant(label[0]) + label[1..];
}
