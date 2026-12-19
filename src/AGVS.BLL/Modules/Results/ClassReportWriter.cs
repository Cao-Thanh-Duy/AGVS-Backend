using System.Globalization;
using System.Text;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Results.Dtos;

using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace AGVS.BLL.Modules.Results;

/// <summary>Bản tổng kết lớp (hội đồng 12/12): ô tổng, bảng học viên có xếp loại, bảng bài giao. CSV thêm điểm từng bài của từng học viên.</summary>
internal static class ClassReportWriter
{
    public static string Label(ProficiencyLevel? level) => level switch
    {
        ProficiencyLevel.Excellent => "Giỏi",
        ProficiencyLevel.Good => "Khá",
        ProficiencyLevel.Average => "Trung bình",
        ProficiencyLevel.NeedsPractice => "Cần luyện thêm",
        _ => "Chưa xếp loại",
    };

    public static string TimeLabel(TimeRating? rating) => rating switch
    {
        TimeRating.Fast => "Nhanh",
        TimeRating.OnTime => "Đúng giờ",
        TimeRating.Slow => "Chậm",
        _ => "",
    };

    /// <summary>"49,2% · Nhanh"; không có thời gian thì "–".</summary>
    public static string Time(decimal? pct, TimeRating? rating) => pct is null ? "–" : rating is null ? Text(pct, "%") : $"{Text(pct, "%")} · {TimeLabel(rating)}";

    public static string Number(decimal? n) => n?.ToString("0.#", CultureInfo.InvariantCulture) ?? "";
    public static string Text(decimal? n, string unit = "") => n is null ? "–" : n.Value.ToString("0.#", CultureInfo.GetCultureInfo("vi-VN")) + unit;

    public static byte[] Csv(ClassProgressDto p)
    {
        var csv = new StringBuilder().AppendRow(["username", "fullName", "attempted", "passed", "assigned", "averageScore", "timePct", "timeRating", "level",
            .. p.Exercises.Select(e => $"{e.ExerciseName} v{e.VersionNumber} (x{e.Weight})")]);
        foreach (var t in p.Trainees)
            csv.AppendRow([t.Username, t.FullName, t.AttemptedCount.ToString(CultureInfo.InvariantCulture), t.PassedCount.ToString(CultureInfo.InvariantCulture),
                t.AssignedCount.ToString(CultureInfo.InvariantCulture), Number(t.AverageScore), Number(t.TimePct), TimeLabel(t.TimeRating), Label(t.Level),
                .. t.Cells.Select(c => c.Score?.ToString(CultureInfo.InvariantCulture) ?? "")]);
        return CsvText.ToBytes(csv);
    }

    public static byte[] Pdf(ClassProgressDto p, DateTimeOffset generatedAt)
    {
        PdfFonts.EnsureRegistered();
        using var document = new PdfDocument();
        document.Info.Title = $"Tổng kết lớp {p.ClassName}";
        var sheet = new ReportSheet(document);
        var s = p.Summary;
        sheet.Line($"Tổng kết lớp {p.ClassName}", 16, true, 24);
        sheet.Line($"Tạo lúc {generatedAt.ToOffset(TimeSpan.FromHours(7)):dd/MM/yyyy HH:mm}", 8, false, 18);
        sheet.Line($"{s.TraineeCount} học viên · {s.AssignmentCount} bài giao · {s.FinishedTrainees} học viên làm hết bài · {s.PassedTrainees} đạt hết bài · điểm trung bình {Text(s.AverageScore)}", 9, false, 15);
        sheet.Line($"Xếp loại: Giỏi {s.Levels.Excellent} · Khá {s.Levels.Good} · Trung bình {s.Levels.Average} · Cần luyện thêm {s.Levels.NeedsPractice} · Chưa xếp loại {s.Levels.Unrated}", 9, false, 22);

        sheet.Table("Học viên",
            [("STT", 30), ("Tài khoản", 92), ("Họ tên", 110), ("Đã làm", 42), ("Đạt", 34), ("Điểm TB", 50), ("Thời gian", 80), ("Xếp loại", 0)],
            [.. p.Trainees.Select((t, i) => new[]
            {
                (i + 1).ToString(CultureInfo.InvariantCulture), t.Username, t.FullName, $"{t.AttemptedCount}/{t.AssignedCount}",
                t.PassedCount.ToString(CultureInfo.InvariantCulture), Text(t.AverageScore), Time(t.TimePct, t.TimeRating), Label(t.Level),
            })], "Lớp chưa có học viên.");
        sheet.Table("Bài giao",
            [("Bài", 245), ("Trọng số", 55), ("Đã làm", 60), ("Đạt", 60), ("Điểm TB", 0)],
            [.. p.Exercises.Select(e => new[]
            {
                $"{e.ExerciseName} · v{e.VersionNumber}", $"×{e.Weight}", $"{e.AttemptedCount}/{s.TraineeCount}", $"{e.PassedCount}/{s.TraineeCount}", Text(e.AverageScore),
            })], "Chưa giao bài nào.");
        sheet.Line("Điểm TB theo trọng số bài giao, bài quá hạn chưa làm tính 0. Xếp loại theo điểm TB.", 8, false, 12);
        sheet.Line("Thời gian = % so với thời gian ước tính, xếp riêng: Nhanh, Đúng giờ, Chậm.", 8, false, 12);
        return sheet.Finish();
    }
}
