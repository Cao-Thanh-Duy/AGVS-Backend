using System.Text.RegularExpressions;

namespace AGVS.BLL.Modules.Manuals;

/// <summary>Một mục giáo trình được trích. Code: "8.5.3", chương "10", phụ lục đánh số lại của M-095 "PL3:3.5".</summary>
/// <param name="EndCode">Mục cuối của khoảng "§2.5.2 – 2.5.4" (null nếu chỉ một mục).</param>
/// <param name="Note">Phần chi tiết sau mã mục ("bước 13 – 17", "b mục 2", "lưu ý").</param>
/// <param name="PageLabels">Trang in được ghi riêng ("tr. 8-20" → "8-20").</param>
public sealed record ManualRef(string SyllabusCode, string Code, string? EndCode, string? Note, IReadOnlyList<string> PageLabels);

/// <summary>Kết quả tách một chuỗi tham chiếu: các mục giáo trình + phần không phải giáo trình (SRS BR-14, giá trị thử nghiệm…).</summary>
public sealed record ParsedReferences(IReadOnlyList<ManualRef> Refs, IReadOnlyList<string> OtherSources);

/// <summary>
/// Tách chuỗi tham chiếu tự do của kịch bản, bước, bài tập, quy tắc chấm thành mục giáo trình. Các dạng đang có trong
/// dữ liệu: "M-096 §8.5.3 bước 13 – 17; §8.6 lưu ý", "VJC-VJAA-M-095 mục 4.1, 4.3, 4.4", "8.2.2, 8.3" (mục của kịch bản),
/// "§2.5.2 – 2.5.4", "M-096 ch.10, tr.10-1 – 10-2", "M-095 Phụ lục 3 §3.5", "SRS Table 26; M-096 §7.3".
/// Phần không ghi mã giáo trình dùng giáo trình của phần trước, hoặc <c>defaultSyllabus</c> (giáo trình của kịch bản).
/// </summary>
public static partial class ManualReferenceParser
{
    [GeneratedRegex(@"^\s*(?:VJC-VJAA-)?M-?(09[56])\b\s*")]
    private static partial Regex ManualPrefix();

    [GeneratedRegex(@"(?:Phụ\s*lục\s*(?<pl>\d+)\s*)?§\s*(?<code>\d+(?:\.\d+)*)(?:\s*[–-]\s*(?<end>\d+(?:\.\d+)+))?|\bch(?:ương|\.)\s*(?<ch>\d+)\b", RegexOptions.IgnoreCase)]
    private static partial Regex Token();

    [GeneratedRegex(@"^(?:mục\s+)?(?<list>\d+(?:\.\d+)*(?:\s*(?:,|–|-)\s*\d+(?:\.\d+)*)*)\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex BareList();

    [GeneratedRegex(@"\btr\.\s*(?<labels>\d+-\d+(?:\s*(?:[–,]|và)\s*\d+-\d+)*)", RegexOptions.IgnoreCase)]
    private static partial Regex PageHint();

    [GeneratedRegex(@"\(\s*\)")]
    private static partial Regex EmptyParens();

    [GeneratedRegex(@"\d+-\d+")]
    private static partial Regex PageLabel();

    [GeneratedRegex(@"^\s*(SRS|Đề xuất|prototype|ERD|giá trị)", RegexOptions.IgnoreCase)]
    private static partial Regex NonManual();

    public static string SyllabusCodeOf(string digits) => $"VJC-VJAA-M-{digits}";

    public static ParsedReferences Parse(string? text, string? defaultSyllabus)
    {
        var refs = new List<ManualRef>();
        var other = new List<string>();
        if (string.IsNullOrWhiteSpace(text)) return new(refs, other);
        var current = defaultSyllabus;
        foreach (var raw in text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var part = raw;
            if (NonManual().IsMatch(part))
            {
                other.Add(part);
                continue;
            }
            if (ManualPrefix().Match(part) is { Success: true } prefix)
            {
                current = SyllabusCodeOf(prefix.Groups[1].Value);
                part = part[prefix.Length..];
            }
            if (current is null)
            {
                other.Add(raw);
                continue;
            }
            if (BareList().Match(part) is { Success: true } bare)
            {
                AddBareList(refs, current, bare.Groups["list"].Value);
                continue;
            }
            var tokens = Token().Matches(part);
            if (tokens.Count == 0)
            {
                other.Add(raw);
                continue;
            }
            for (var i = 0; i < tokens.Count; i++)
            {
                var t = tokens[i];
                var tail = part[(t.Index + t.Length)..(i + 1 < tokens.Count ? tokens[i + 1].Index : part.Length)];
                var labels = PageHint().Matches(tail).SelectMany(m => PageLabel().Matches(m.Groups["labels"].Value).Select(l => l.Value)).ToList();
                var note = EmptyParens().Replace(PageHint().Replace(tail, ""), "").Trim().Trim(',', ';').Trim();
                if (note.Length == 0) note = null;
                string code;
                string? end = null;
                if (t.Groups["ch"].Success) code = t.Groups["ch"].Value;
                else
                {
                    code = t.Groups["code"].Value;
                    if (t.Groups["end"].Success) end = t.Groups["end"].Value;
                    if (t.Groups["pl"].Success)
                    {
                        code = $"PL{t.Groups["pl"].Value}:{code}";
                        if (end is not null) end = $"PL{t.Groups["pl"].Value}:{end}";
                    }
                }
                refs.Add(new ManualRef(current, code, end, note, labels));
            }
        }
        return new(refs, other);
    }

    /// <summary>"4.1, 4.3, 4.4" · "2.5.2 – 2.5.4" · "7, 12.6" (mục của kịch bản, nguồn của quy tắc chấm).</summary>
    private static void AddBareList(List<ManualRef> refs, string syllabus, string list)
    {
        foreach (var item in list.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var range = item.Split(['–', '-'], 2, StringSplitOptions.TrimEntries);
            refs.Add(new ManualRef(syllabus, range[0], range.Length > 1 ? range[1] : null, null, []));
        }
    }

    /// <summary>Mục cha: "8.5.3" → "8.5" → "8"; "PL3:3.5" → "PL3:3" → "PL3". Null khi đã ở gốc.</summary>
    public static string? ParentOf(string code)
    {
        var colon = code.IndexOf(':');
        var local = colon >= 0 ? code[(colon + 1)..] : code;
        if (local.Contains('.')) return (colon >= 0 ? code[..(colon + 1)] : "") + local[..local.LastIndexOf('.')];
        return colon >= 0 ? code[..colon] : null;
    }

    /// <summary>Cách ghi để hiện trên giao diện: "§8.5.3", "Chương 10", "Phụ lục 3 §3.5".</summary>
    public static string Display(string code, string? end = null)
    {
        static string One(string c)
        {
            if (c.StartsWith("PL", StringComparison.Ordinal))
            {
                var parts = c[2..].Split(':', 2);
                return parts.Length == 2 ? $"Phụ lục {parts[0]} §{parts[1]}" : $"Phụ lục {parts[0]}";
            }
            return c.Contains('.') ? $"§{c}" : $"Chương {c}";
        }
        return end is null ? One(code) : $"{One(code)} – {(end.Contains(':') ? end[(end.IndexOf(':') + 1)..] : end)}";
    }
}
