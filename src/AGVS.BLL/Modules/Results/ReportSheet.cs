using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace AGVS.BLL.Modules.Results;

/// <summary>Bản PDF dạng bảng (tổng kết lớp, khoá): ghi lần lượt từ trên xuống, hết trang A4 đứng thì sang trang và lặp lại tiêu đề bảng.</summary>
internal sealed class ReportSheet(PdfDocument document)
{
    private const double Margin = 40, RowHeight = 17, HeaderHeight = 20;
    private readonly XFont _cell = new(PdfFonts.Family, 8, XFontStyleEx.Regular), _head = new(PdfFonts.Family, 8, XFontStyleEx.Bold);
    private readonly XPen _rule = new(XColors.LightGray, 0.5);
    private XGraphics? _gfx;
    private double _y, _width, _bottom;
    private int _page;

    private XGraphics Need(double height)
    {
        if (_gfx is not null && _y + height <= _bottom) return _gfx;
        _gfx?.Dispose();
        var page = document.AddPage();
        (page.Width, page.Height) = (XUnit.FromMillimeter(210), XUnit.FromMillimeter(297));
        _gfx = XGraphics.FromPdfPage(page);
        (_y, _width, _bottom) = (Margin, page.Width.Point - 2 * Margin, page.Height.Point - Margin - 14);
        _gfx.DrawString($"Trang {++_page}", _cell, XBrushes.DimGray, new XPoint(page.Width.Point - Margin - 30, page.Height.Point - Margin + 4));
        return _gfx;
    }

    public void Line(string text, double size, bool bold, double height)
    {
        var font = new XFont(PdfFonts.Family, size, bold ? XFontStyleEx.Bold : XFontStyleEx.Regular);
        var gfx = Need(height);
        gfx.DrawString(ResultFileWriter.Fit(gfx, text, font, _width), font, XBrushes.Black, new XPoint(Margin, _y + size));
        _y += height;
    }

    /// <param name="columns">Cột rộng 0 = phần còn lại của dòng.</param>
    public void Table(string title, (string Title, double Width)[] columns, IReadOnlyList<string[]> rows, string empty)
    {
        Need(HeaderHeight + RowHeight + 18);
        Line(title, 11, true, 18);
        var widths = columns.Select(c => c.Width > 0 ? c.Width : _width - columns.Sum(x => x.Width)).ToArray();
        Header();
        if (rows.Count == 0) Line(empty, 8, false, RowHeight);
        foreach (var row in rows)
        {
            var page = _page;
            Need(RowHeight);
            if (page != _page) Header();
            var gfx = _gfx!;
            Cells(gfx, row, _cell, 12);
            _y += RowHeight;
            gfx.DrawLine(_rule, Margin, _y, Margin + _width, _y);
        }
        _y += 16;

        void Header()
        {
            _gfx!.DrawRectangle(XBrushes.WhiteSmoke, Margin, _y, _width, HeaderHeight);
            Cells(_gfx, [.. columns.Select(c => c.Title)], _head, 13);
            _y += HeaderHeight;
        }

        void Cells(XGraphics gfx, string[] cells, XFont font, double baseline)
        {
            var x = Margin;
            for (var i = 0; i < cells.Length; i++)
            {
                gfx.DrawString(ResultFileWriter.Fit(gfx, cells[i], font, widths[i] - 6), font, XBrushes.Black, new XPoint(x + 3, _y + baseline));
                x += widths[i];
            }
        }
    }

    public byte[] Finish()
    {
        _gfx?.Dispose();
        using var stream = new MemoryStream();
        document.Save(stream, false);
        return stream.ToArray();
    }
}
