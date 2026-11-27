using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.DocumentLayoutAnalysis.WordExtractor;
using UglyToad.PdfPig.Outline;

namespace AGVS.BLL.Modules.Manuals;

/// <summary>Khung tỉ lệ 0 – 1 của trang (Web vẽ đè lên ảnh). Page = số thứ tự trang trong PDF, từ 1.</summary>
public sealed record PdfBox(int Page, double X, double Y, double W, double H);

/// <summary>Một dòng chữ trên trang, toạ độ điểm PDF gốc trên-trái.</summary>
public sealed record PdfLine(string Text, double X0, double Y0, double X1, double Y1, double Size, bool Bold);

public sealed record PdfSection(string Code, string? ParentCode, string Title, int Level, int StartPage, int EndPage, PdfBox? TitleBox);

/// <summary>Kết quả đọc PDF giáo trình: mã, lần ban hành, số trang in, mục lục, các dòng chữ từng trang (để tìm câu trích).</summary>
public sealed class PdfManual
{
    public required string Code { get; init; }
    public required string Issue { get; init; }
    public required string Revision { get; init; }
    public DateOnly? IssueDate { get; init; }
    public required int PageCount { get; init; }
    public required IReadOnlyDictionary<int, string> Labels { get; init; }
    public required IReadOnlyDictionary<int, PdfBox> LabelBoxes { get; init; }
    public required IReadOnlyList<PdfSection> Sections { get; init; }
    /// <summary>Dòng chữ theo trang (chỉ số = trang − 1) và cỡ trang (điểm PDF).</summary>
    public required IReadOnlyList<IReadOnlyList<PdfLine>> Lines { get; init; }
    public required IReadOnlyList<(double Width, double Height)> Sizes { get; init; }

    public PdfBox Rel(int page, PdfLine l)
    {
        var (w, h) = Sizes[page - 1];
        return new PdfBox(page, Math.Round(l.X0 / w, 4), Math.Round(l.Y0 / h, 4), Math.Round((l.X1 - l.X0) / w, 4), Math.Round((l.Y1 - l.Y0) / h, 4));
    }
}

/// <summary>
/// Đọc PDF giáo trình VJC-VJAA (M-095, M-096) bằng PdfPig (Apache-2.0) — chuyển từ <c>tools/manuals/build_manuals.py</c> (PyMuPDF AGPL
/// không đưa vào sản phẩm). Đầu mỗi trang có khung "Ban hành / Sửa đổi: 03/00 · ngày" và "Trang: 8-21"; chương + mục cấp 2 lấy từ bookmark,
/// mục sâu hơn (8.5.3…) dò theo dòng tiêu đề đậm trong thân trang. M-095 đánh số lại trong phụ lục nên mục ở đó mang mã "PL3:3.5".
/// </summary>
public static partial class ManualPdfReader
{
    /// <summary>Phần trên của trang là khung đầu trang (tên công ty, mã giáo trình, "Trang: X-Y").</summary>
    public const double HeaderBottom = 0.17;
    private const double LabelBottom = 0.22;

    [GeneratedRegex(@"^(\d+(?:\.\d+)+)\.?\s+(\S.*)$")]
    private static partial Regex CodeLine();

    [GeneratedRegex(@"^CHƯƠNG\s+(\d+)\s*:?\s*(.*)$", RegexOptions.IgnoreCase)]
    private static partial Regex Chapter();

    [GeneratedRegex(@"^(?:\d+(?:\.\d+)*\s+)?PHỤ LỤC\s+(\d+)\s*:?\s*(.*)$", RegexOptions.IgnoreCase)]
    private static partial Regex Appendix();

    [GeneratedRegex(@"Trang\s*:\s*(\d+\s*-\s*\d+)")]
    private static partial Regex PageLabel();

    [GeneratedRegex(@"VJC-VJAA-M-\d{3}")]
    private static partial Regex MetaCode();

    [GeneratedRegex(@"Ban hành\s*/\s*Sửa đổi\s*:\s*(\d+)\s*/\s*(\d+)")]
    private static partial Regex MetaIssue();

    [GeneratedRegex(@"(\d{1,2})/(\d{1,2})/(\d{4})")]
    private static partial Regex MetaDate();

    [GeneratedRegex(@"^\d+\.\d+\s")]
    private static partial Regex StartsWithSubCode();

    [GeneratedRegex(@"^(mm|kg|m)\b", RegexOptions.IgnoreCase)]
    private static partial Regex UnitWord();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();

    [GeneratedRegex(@"[^0-9a-z]+")]
    private static partial Regex NonAlnum();

    public static PdfManual Read(byte[] pdf)
    {
        using var doc = PdfDocument.Open(pdf);
        var lines = new List<IReadOnlyList<PdfLine>>(doc.NumberOfPages);
        var sizes = new List<(double, double)>(doc.NumberOfPages);
        var texts = new List<string>(doc.NumberOfPages);
        foreach (var page in doc.GetPages())
        {
            lines.Add(LinesOf(page));
            sizes.Add((page.Width, page.Height));
            // chữ thô theo thứ tự luồng nội dung: khung đầu trang là bảng, đọc theo luồng ra đúng "Ban hành/ Sửa đổi: 02/00 … 30/10/2023"
            texts.Add(Spaces().Replace(page.Text.Normalize(NormalizationForm.FormC), " "));
        }

        // Mỗi trang ghi lần ban hành / sửa đổi và ngày của riêng nó (trang sửa ở 02/01 ghi 02/01, trang cũ vẫn 02/00):
        // lần của cả cuốn = lần mới nhất, ngày = ngày mới nhất của các trang thuộc lần đó
        string? code = null;
        var editions = new Dictionary<(string Issue, string Rev), SortedSet<DateOnly>>();
        foreach (var text in texts)
        {
            code ??= MetaCode().Match(text) is { Success: true } c ? c.Value : null;
            if (MetaIssue().Match(text) is not { Success: true } m) continue;
            var key = (m.Groups[1].Value.PadLeft(2, '0'), m.Groups[2].Value.PadLeft(2, '0'));
            if (!editions.TryGetValue(key, out var dates)) editions[key] = dates = [];
            var head = text.Substring(m.Index + m.Length, Math.Min(80, text.Length - m.Index - m.Length));
            if (MetaDate().Match(head) is { Success: true } d
                && DateOnly.TryParseExact($"{d.Groups[3].Value}-{int.Parse(d.Groups[2].Value, CultureInfo.InvariantCulture):00}-{int.Parse(d.Groups[1].Value, CultureInfo.InvariantCulture):00}",
                    "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                dates.Add(date);
        }
        if (code is null || editions.Count == 0)
            throw new ManualPdfException("Không đọc được mã giáo trình (VJC-VJAA-M-…) hoặc dòng \"Ban hành / Sửa đổi\" ở đầu trang");
        var latest = editions.Keys.OrderBy(k => k.Issue, StringComparer.Ordinal).ThenBy(k => k.Rev, StringComparer.Ordinal).Last();
        DateOnly? issueDate = editions[latest].Count > 0 ? editions[latest].Max : null;

        var labels = new Dictionary<int, string>();
        var labelBoxes = new Dictionary<int, PdfBox>();
        var manual = new PdfManual
        {
            Code = code,
            Issue = latest.Issue,
            Revision = latest.Rev,
            IssueDate = issueDate,
            PageCount = lines.Count,
            Labels = labels,
            LabelBoxes = labelBoxes,
            Sections = [],
            Lines = lines,
            Sizes = sizes,
        };
        for (var i = 1; i <= lines.Count; i++)
            foreach (var l in lines[i - 1])
                // tiêu đề chương dài 2 dòng đẩy dòng "Trang" xuống thấp hơn khung đầu trang thường
                if (l.Y1 < sizes[i - 1].Item2 * LabelBottom && PageLabel().Match(l.Text) is { Success: true } m)
                {
                    labels[i] = Spaces().Replace(m.Groups[1].Value, "");
                    labelBoxes[i] = manual.Rel(i, l);
                    break;
                }

        var toc = doc.TryGetBookmarks(out var bookmarks) ? Flatten(bookmarks.Roots, 1).ToList() : [];
        return new PdfManual
        {
            Code = manual.Code,
            Issue = manual.Issue,
            Revision = manual.Revision,
            IssueDate = manual.IssueDate,
            PageCount = manual.PageCount,
            Labels = labels,
            LabelBoxes = labelBoxes,
            Sections = BuildSections(manual, toc),
            Lines = lines,
            Sizes = sizes,
        };
    }

    private static IEnumerable<(int Level, string Title, int Page)> Flatten(IEnumerable<BookmarkNode> nodes, int level)
    {
        foreach (var node in nodes)
        {
            if (node is DocumentBookmarkNode d) yield return (level, node.Title, d.PageNumber);
            foreach (var child in Flatten(node.Children, level + 1)) yield return child;
        }
    }

    // ---------- dòng chữ ----------

    private sealed class Row(double x0, double y0, double x1, double y1, string text, double size, bool bold)
    {
        public double X0 = x0, Y0 = y0, X1 = x1, Y1 = y1, Size = size;
        public string Text = text;
        public bool Bold = bold;
    }

    /// <summary>
    /// Dòng của trang. Word hay tách số mục và tiêu đề thành hai mảnh cùng hàng ("3.1" | "KHỞI ĐỘNG ĐỘNG CƠ") nên mảnh cùng hàng
    /// được ghép trái → phải; chữ in đè hai lớp (Word làm đậm) bị trùng ký tự nên bỏ ký tự trùng vị trí trước khi tách từ.
    /// </summary>
    public static IReadOnlyList<PdfLine> LinesOf(Page page)
    {
        var h = page.Height;
        var letters = new List<Letter>();
        var seen = new HashSet<(string, int, int)>();
        foreach (var l in page.Letters)
            if (seen.Add((l.Value, (int)Math.Round(l.BoundingBox.Left * 2), (int)Math.Round(l.BoundingBox.Bottom * 2)))) letters.Add(l);

        // Gom từ theo đường chân chữ (baseline): các từ cùng dòng có cạnh trên lệch nhau theo cỡ / dấu tiếng Việt, nhưng chung baseline
        var words = NearestNeighbourWordExtractor.Instance.GetWords(letters)
            .Where(w => !string.IsNullOrWhiteSpace(w.Text))
            .Select(w => (Base: h - w.Letters[0].StartBaseLine.Y, Row: new Row(w.BoundingBox.Left, h - w.BoundingBox.Top, w.BoundingBox.Right, h - w.BoundingBox.Bottom, w.Text,
                w.Letters.Max(x => x.PointSize),
                w.Letters.Any(x => (x.FontName ?? "").Contains("Bold", StringComparison.OrdinalIgnoreCase) || x.FontDetails?.IsBold == true))))
            .OrderBy(x => x.Base).ThenBy(x => x.Row.X0)
            .ToList();

        var groups = new List<(double Base, List<Row> Rows)>();
        foreach (var (b, r) in words)
        {
            if (groups.Count > 0 && Math.Abs(groups[^1].Base - b) < 2.5) groups[^1].Rows.Add(r);
            else groups.Add((b, [r]));
        }
        var merged = new List<Row>();
        foreach (var (_, rows) in groups)
        {
            var ordered = rows.OrderBy(r => r.X0).ToList();
            var first = ordered[0];
            var row = new Row(first.X0, first.Y0, first.X1, first.Y1, first.Text, first.Size, first.Bold);
            foreach (var r in ordered.Skip(1))
            {
                row.X1 = Math.Max(row.X1, r.X1);
                row.Y0 = Math.Min(row.Y0, r.Y0);
                row.Y1 = Math.Max(row.Y1, r.Y1);
                row.Text += " " + r.Text;
                row.Size = Math.Max(row.Size, r.Size);
                row.Bold |= r.Bold;
            }
            merged.Add(row);
        }
        return [.. merged.Select(r => new PdfLine(Norm(r.Text), r.X0, r.Y0, r.X1, r.Y1, r.Size, r.Bold)).Where(l => l.Text.Length > 0)];
    }

    /// <summary>NFC, bỏ dấu kết hợp lạc ở đầu dòng (Word xuất PDF hay để ̉ trước số mục), gộp khoảng trắng.</summary>
    public static string Norm(string text)
    {
        text = text.Normalize(NormalizationForm.FormC);
        var start = 0;
        while (start < text.Length && (text[start] is >= '̀' and < 'Ͱ' || char.IsWhiteSpace(text[start]))) start++;
        return Spaces().Replace(text[start..], " ").Trim();
    }

    /// <summary>So khớp không dấu, không phân biệt hoa thường (tìm câu trích).</summary>
    public static string Fold(string text)
    {
        var d = text.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(d.Length);
        foreach (var ch in d)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch);
        return NonAlnum().Replace(sb.ToString().ToLowerInvariant(), " ").Trim();
    }

    // ---------- mục lục ----------

    private sealed class Sec(string code, string title, int level, int start, PdfBox? box, string? parent = null)
    {
        public string Code = code, Title = title;
        public int Level = level, Start = start, End;
        public PdfBox? Box = box;
        public string? Parent = parent;
        public bool TopOfPage;
    }

    private static PdfBox? FindTitle(PdfManual m, int page, Func<string, bool> predicate)
    {
        if (page < 1 || page > m.PageCount) return null;
        var h = m.Sizes[page - 1].Height;
        PdfLine? best = null;
        foreach (var l in m.Lines[page - 1])
            if (l.Y0 >= h * HeaderBottom && predicate(l.Text) && (best is null || l.Size > best.Size)) best = l;
        return best is null ? null : m.Rel(page, best);
    }

    private static List<PdfSection> BuildSections(PdfManual m, List<(int Level, string Title, int Page)> toc)
    {
        var firstBody = toc.Count > 0 ? toc.Min(t => t.Page) : 1;
        var sections = new Dictionary<string, Sec>(StringComparer.Ordinal);
        var appendixPages = new List<(int Page, string N)>();

        foreach (var (level, rawTitle, pageNo) in toc)
        {
            var title = Norm(rawTitle);
            if (level == 1 && Chapter().Match(title) is { Success: true } ch)
            {
                var code = ch.Groups[1].Value;
                var box = FindTitle(m, pageNo, t => Regex.IsMatch(t, $@"^CHƯƠNG\s+{code}\b", RegexOptions.IgnoreCase));
                sections[code] = new Sec(code, $"Chương {code}: {Norm(ch.Groups[2].Value)}", 1, pageNo, box);
            }
            else if (level == 2 && Appendix().Match(title) is { Success: true } ap && !StartsWithSubCode().IsMatch(title))
            {
                var n = ap.Groups[1].Value;
                var code = $"PL{n}";
                var box = FindTitle(m, pageNo, t => Regex.IsMatch(t, $@"^PHỤ LỤC\s+{n}\b", RegexOptions.IgnoreCase));
                sections[code] = new Sec(code, $"Phụ lục {n}: {Norm(ap.Groups[2].Value)}", 2, pageNo, box);
                appendixPages.Add((pageNo, n));
            }
            else if (level == 2 && CodeLine().Match(title) is { Success: true } cl)
            {
                var code = cl.Groups[1].Value;
                var box = FindTitle(m, pageNo, t => t.StartsWith(code + " ", StringComparison.Ordinal) || t.StartsWith(code + ".", StringComparison.Ordinal));
                sections[code] = new Sec(code, $"{code} {Norm(cl.Groups[2].Value)}", 2, pageNo, box);
            }
        }

        appendixPages.Sort();
        for (var i = firstBody; i <= m.PageCount; i++)
        {
            var (w, h) = m.Sizes[i - 1];
            var prefix = appendixPages.Where(a => i >= a.Page).Select(a => $"PL{a.N}:").LastOrDefault() ?? "";
            if (prefix.Length > 0)
            {
                // hết vùng phụ lục khi sang chương kế tiếp (Tài liệu tham khảo)
                var after = sections.Values.Where(s => s.Level == 1 && s.Start > appendixPages[0].Page);
                if (after.Any(s => i >= s.Start)) prefix = "";
            }
            foreach (var l in m.Lines[i - 1])
            {
                if (l.X0 > w * 0.25 || l.Y0 < h * HeaderBottom) continue;
                if (CodeLine().Match(l.Text) is not { Success: true } cm || l.Text.Contains(".....", StringComparison.Ordinal)) continue;
                var number = cm.Groups[1].Value;
                var title = cm.Groups[2].Value;
                var depth = number.Count(c => c == '.') + 1;
                string code, parent;
                if (prefix.Length > 0)
                {
                    if (!number.StartsWith(prefix[2..^1] + ".", StringComparison.Ordinal)) continue;
                    code = prefix + number;
                    parent = depth > 2 ? prefix + number[..number.LastIndexOf('.')] : prefix[..^1];
                }
                else
                {
                    if (depth < 3) continue;
                    code = number;
                    parent = number[..number.LastIndexOf('.')];
                }
                // số đo kiểu "3.295 mm" hoặc mục đánh số lạc chương (lỗi của bản Word) thì bỏ
                if (sections.ContainsKey(code) || !sections.ContainsKey(parent) || UnitWord().IsMatch(title)) continue;
                if (!l.Bold && depth == 3 && prefix.Length == 0) continue;
                // mục trong phụ lục đánh số lại nằm dưới "Phụ lục n" (cấp 2) nên sâu thêm một cấp
                sections[code] = new Sec(code, $"{number} {title}", depth + (prefix.Length > 0 ? 1 : 0), i, m.Rel(i, l), parent);
            }
        }

        var ordered = sections.Values.OrderBy(s => s.Start).ThenBy(s => s.Box?.Y ?? 0).ToList();
        foreach (var s in ordered)
        {
            if (s.Parent is null && s.Level == 2)
                s.Parent = !s.Code.StartsWith("PL", StringComparison.Ordinal)
                    ? s.Code.Split('.')[0]
                    : ordered.FirstOrDefault(c => c.Level == 1 && c.Start <= s.Start && c.Title.Contains("PHỤ LỤC", StringComparison.OrdinalIgnoreCase))?.Code;
            s.TopOfPage = s.Box is not null && s.Box.Y < HeaderBottom + 0.04;
        }
        // trang cuối = trước mục kế tiếp cùng cấp hoặc cao hơn (mục kế tiếp bắt đầu giữa trang thì trang đó vẫn thuộc mục này)
        for (var idx = 0; idx < ordered.Count; idx++)
        {
            var s = ordered[idx];
            var end = m.PageCount;
            for (var j = idx + 1; j < ordered.Count; j++)
            {
                var next = ordered[j];
                if (next.Level > s.Level) continue;
                end = next.TopOfPage || next.Level == 1 ? next.Start - 1 : next.Start;
                break;
            }
            s.End = Math.Max(s.Start, end);
        }
        return [.. ordered.Select(s => new PdfSection(s.Code, s.Parent, SectionTitle(s), s.Level, s.Start, s.End, s.Box))];
    }

    /// <summary>Tiêu đề không lặp số mục ("8.5.3 Thực hiện đẩy lùi" → "Thực hiện đẩy lùi"); chương giữ "Chương 8: …".</summary>
    private static string SectionTitle(Sec s)
    {
        var local = s.Code.Split(':')[^1];
        var title = Regex.Replace(s.Title, $@"^{Regex.Escape(local)}\.?\s+", "").Trim().TrimEnd(':').Trim();
        return title.Length > 0 ? title : s.Title;
    }

    // ---------- câu trích ----------

    /// <summary>
    /// Tìm câu trích trên các trang của mục; trả khung các dòng khớp. Đoạn văn: tìm trong 1 – 4 dòng liền nhau. Ô bảng
    /// ("3. Kiểm tra / tình trạng / hoạt động"): Word tách mỗi phần một dòng → tìm từng phần, các phần phải gần nhau.
    /// </summary>
    public static IReadOnlyList<PdfBox> FindQuote(PdfManual m, IEnumerable<int> pages, string quote)
    {
        var needle = Fold(quote.Replace('/', ' '));
        if (needle.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length < 2) return [];
        var parts = quote.Split('/').Select(Fold).Where(x => x.Length > 0).ToList();
        foreach (var p in pages)
        {
            if (p < 1 || p > m.PageCount) continue;
            var h = m.Sizes[p - 1].Height;
            var lines = m.Lines[p - 1].Where(l => l.Y0 >= h * HeaderBottom).Select(l => (T: Fold(l.Text), L: l)).ToList();
            for (var i = 0; i < lines.Count; i++)
            {
                var joined = "";
                var rects = new List<PdfLine>();
                for (var j = i; j < Math.Min(lines.Count, i + 4); j++)
                {
                    joined = (joined + " " + lines[j].T).Trim();
                    rects.Add(lines[j].L);
                    if (joined.Contains(needle, StringComparison.Ordinal))
                    {
                        // câu nằm trọn trong các dòng sau → dòng i không thuộc câu, để vòng sau bắt đầu đúng chỗ
                        if (string.Join(" ", lines.Skip(i + 1).Take(j - i).Select(x => x.T)).Contains(needle, StringComparison.Ordinal)) break;
                        return [.. rects.Select(r => m.Rel(p, r))];
                    }
                    if (joined.Length > needle.Length + 120) break;
                }
            }
            if (parts.Count > 1 && FindCell(m, p, lines, parts) is { Count: > 0 } boxes) return boxes;
        }
        return [];
    }

    private static List<PdfBox> FindCell(PdfManual m, int page, List<(string T, PdfLine L)> lines, List<string> parts)
    {
        List<PdfLine> Hits(string part)
        {
            var found = lines.Where(x => x.T == part || x.T.StartsWith(part + " ", StringComparison.Ordinal) || x.T.EndsWith(" " + part, StringComparison.Ordinal))
                .Select(x => x.L).ToList();
            var bare = Regex.Replace(part, @"^\d+\.\s*", "");
            if (found.Count == 0 && bare != part)
                found = [.. lines.Where(x => x.T == bare || x.T.StartsWith(bare + " ", StringComparison.Ordinal)).Select(x => x.L)];
            return found;
        }
        var candidates = parts.Select(Hits).ToList();
        if (candidates.Any(c => c.Count == 0)) return [];
        var limit = m.Sizes[page - 1].Height * 0.12;
        foreach (var first in candidates[0])
        {
            var chosen = new List<PdfLine> { first };
            foreach (var options in candidates.Skip(1))
            {
                var near = options.Where(r => r.Y0 >= chosen[^1].Y0 - 2 && r.Y0 - chosen[^1].Y1 < limit).ToList();
                if (near.Count == 0) break;
                chosen.Add(near.MinBy(r => r.Y0)!);
            }
            if (chosen.Count == parts.Count) return [.. chosen.Select(r => m.Rel(page, r))];
        }
        return [];
    }
}

public sealed class ManualPdfException(string message) : Exception(message);
