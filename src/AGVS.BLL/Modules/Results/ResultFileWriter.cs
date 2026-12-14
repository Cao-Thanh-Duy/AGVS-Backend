using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Results.Dtos;
using AGVS.DAL.Entities;

using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace AGVS.BLL.Modules.Results;

/// <summary>Ghi kết quả học viên ra CSV hoặc PDF (SRS 3.13.2). File chứa đúng các dòng đã lọc, cùng thứ tự với danh sách.</summary>
internal static class ResultFileWriter
{
    private static readonly string[] Columns =
        ["className", "traineeUsername", "traineeName", "exerciseName", "status", "attemptCount", "bestScore", "late", "lastAttemptAt", "frequentMistakes"];

    /// <summary>Cột Lớp của dòng tự luyện ngoài lớp (Học quy trình, Luyện tập).</summary>
    private const string SelfPractice = "Tự luyện";

    public static byte[] Csv(IReadOnlyList<TraineeResultDto> rows)
    {
        var csv = new StringBuilder().AppendRow(Columns);
        foreach (var r in rows)
            csv.AppendRow(
            [
                r.ClassName ?? SelfPractice, r.TraineeUsername, r.TraineeName, r.ExerciseName, Code(r.Status), r.AttemptCount.ToString(CultureInfo.InvariantCulture),
                r.BestScore?.ToString(CultureInfo.InvariantCulture) ?? "", r.Late ? "true" : "false",
                r.LastAttemptAt?.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture) ?? "", string.Join("; ", r.FrequentMistakes),
            ]);
        return CsvText.ToBytes(csv);
    }

    private static string Code(EnrollmentStatus status) => JsonNamingPolicy.SnakeCaseUpper.ConvertName(status.ToString());

    private static string Label(EnrollmentStatus status) => status switch
    {
        EnrollmentStatus.NotStarted => "Chưa làm",
        EnrollmentStatus.Passed => "Đạt",
        EnrollmentStatus.NotPassed => "Chưa đạt",
        EnrollmentStatus.Completed => "Hoàn thành",
        _ => status.ToString(),
    };

    // ───────────────────────────── PDF (A4 ngang, bảng có tiêu đề lặp lại mỗi trang)

    private const double Margin = 36, RowHeight = 16, HeaderHeight = 20;
    private static readonly (string Title, double Width)[] PdfColumns =
    [
        ("Lớp", 80), ("Tài khoản", 70), ("Học viên", 110), ("Bài", 128), ("Trạng thái", 60), ("Lượt", 34), ("Điểm cao nhất", 74),
        ("Trễ", 28), ("Lần làm gần nhất", 86), ("Lỗi hay gặp", 100),
    ];

    public static byte[] Pdf(IReadOnlyList<TraineeResultDto> rows, string subtitle, DateTimeOffset generatedAt)
    {
        PdfFonts.EnsureRegistered();
        using var document = new PdfDocument();
        document.Info.Title = "Kết quả học viên";
        var title = new XFont(PdfFonts.Family, 14, XFontStyleEx.Bold);
        var bold = new XFont(PdfFonts.Family, 8, XFontStyleEx.Bold);
        var text = new XFont(PdfFonts.Family, 8, XFontStyleEx.Regular);
        var small = new XFont(PdfFonts.Family, 7, XFontStyleEx.Regular);
        var line = new XPen(XColors.LightGray, 0.5);

        var index = 0;
        var pageNumber = 0;
        do
        {
            var page = document.AddPage();
            page.Width = XUnit.FromMillimeter(297);
            page.Height = XUnit.FromMillimeter(210);
            using var gfx = XGraphics.FromPdfPage(page);
            pageNumber++;
            var y = Margin;
            if (pageNumber == 1)
            {
                gfx.DrawString("Kết quả học viên", title, XBrushes.Black, new XPoint(Margin, y + 14));
                y += 22;
                gfx.DrawString(subtitle, small, XBrushes.DimGray, new XPoint(Margin, y + 8));
                y += 12;
                gfx.DrawString($"Tạo lúc {generatedAt.UtcDateTime:yyyy-MM-dd HH:mm} UTC · {rows.Count} dòng", small, XBrushes.DimGray, new XPoint(Margin, y + 8));
                y += 16;
            }

            // Dòng tiêu đề bảng
            var x = Margin;
            gfx.DrawRectangle(XBrushes.WhiteSmoke, Margin, y, PdfColumns.Sum(c => c.Width), HeaderHeight);
            foreach (var (name, width) in PdfColumns)
            {
                gfx.DrawString(Fit(gfx, name, bold, width - 6), bold, XBrushes.Black, new XPoint(x + 3, y + 13));
                x += width;
            }
            y += HeaderHeight;

            var bottom = page.Height.Point - Margin - 14;
            for (; index < rows.Count && y + RowHeight <= bottom; index++)
            {
                var r = rows[index];
                string[] cells =
                [
                    r.ClassName ?? SelfPractice, r.TraineeUsername, r.TraineeName, r.ExerciseName, Label(r.Status), r.AttemptCount.ToString(CultureInfo.InvariantCulture),
                    r.BestScore?.ToString(CultureInfo.InvariantCulture) ?? "–", r.Late ? "Có" : "",
                    r.LastAttemptAt?.UtcDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) ?? "–", string.Join(", ", r.FrequentMistakes),
                ];
                x = Margin;
                for (var c = 0; c < cells.Length; c++)
                {
                    gfx.DrawString(Fit(gfx, cells[c], text, PdfColumns[c].Width - 6), text, XBrushes.Black, new XPoint(x + 3, y + 11));
                    x += PdfColumns[c].Width;
                }
                y += RowHeight;
                gfx.DrawLine(line, Margin, y, x, y);
            }
            if (rows.Count == 0) gfx.DrawString("Không có kết quả phù hợp bộ lọc.", text, XBrushes.DimGray, new XPoint(Margin, y + 14));
            gfx.DrawString($"Trang {pageNumber}", small, XBrushes.DimGray, new XPoint(page.Width.Point - Margin - 30, page.Height.Point - Margin + 4));
        }
        while (index < rows.Count);

        using var stream = new MemoryStream();
        document.Save(stream, false);
        return stream.ToArray();
    }

    /// <summary>Cắt chữ vừa ô, thêm dấu "…" (PDFsharp không tự xuống dòng).</summary>
    internal static string Fit(XGraphics gfx, string value, XFont font, double width)
    {
        if (gfx.MeasureString(value, font).Width <= width) return value;
        var cut = value.Length;
        while (cut > 0 && gfx.MeasureString(value[..cut] + "…", font).Width > width) cut--;
        return value[..cut] + "…";
    }
}

/// <summary>Font Be Vietnam Pro nhúng trong BLL (SIL OFL 1.1) — server Linux không có font hệ thống có dấu tiếng Việt.</summary>
internal sealed class PdfFonts : IFontResolver
{
    public const string Family = "Be Vietnam Pro";
    private static readonly Lock Gate = new();
    private static bool _registered;

    public static void EnsureRegistered()
    {
        lock (Gate)
        {
            if (_registered) return;
            // Chỉ đặt khi chưa có bộ phân giải nào (PDFsharp không cho đặt lại sau khi đã dùng font)
            GlobalFontSettings.FontResolver ??= new PdfFonts();
            _registered = true;
        }
    }

    public FontResolverInfo? ResolveTypeface(string familyName, bool bold, bool italic) =>
        new(bold ? "BeVietnamPro-Bold" : "BeVietnamPro-Regular");

    public byte[]? GetFont(string faceName)
    {
        var assembly = typeof(PdfFonts).Assembly;
        var name = assembly.GetManifestResourceNames().FirstOrDefault(n => n.EndsWith(faceName + ".ttf", StringComparison.Ordinal));
        if (name is null) return null;
        using var stream = assembly.GetManifestResourceStream(name)!;
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }
}
