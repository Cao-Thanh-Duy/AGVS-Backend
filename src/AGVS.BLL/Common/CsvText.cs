using System.Text;

namespace AGVS.BLL.Common;

/// <summary>Ghi file CSV mở được bằng Excel: UTF-8 có BOM, dòng CRLF, ô an toàn.</summary>
public static class CsvText
{
    /// <summary>Ô CSV: bọc nháy kép khi cần, và chặn công thức Excel (ô bắt đầu bằng = + - @ bị thêm dấu nháy đơn).</summary>
    public static string Cell(string value)
    {
        if (value.Length > 0 && value[0] is '=' or '+' or '-' or '@' or '\t' or '\r') value = "'" + value;
        return value.IndexOfAny([',', '"', '\r', '\n']) >= 0 ? $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"" : value;
    }

    public static StringBuilder AppendRow(this StringBuilder csv, IEnumerable<string> cells) =>
        csv.Append(string.Join(',', cells.Select(Cell))).Append("\r\n");

    /// <summary>UTF-8 có BOM để Excel đọc đúng tiếng Việt.</summary>
    public static byte[] ToBytes(StringBuilder csv) => [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
}
