using System.Globalization;
using System.Text;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Results;
using AGVS.BLL.Modules.Results.Dtos;
using AGVS.DAL.Entities;

using PdfSharp.Pdf;

namespace AGVS.BLL.Modules.Courses;

/// <summary>
/// Bản tổng kết khoá học (hội đồng 12/12: báo cáo cấp khoá học): ô tổng cả khoá, bảng từng lớp, xếp loại theo lớp, rồi học viên từng lớp.
/// CSV mỗi dòng một học viên × một lớp (học viên học hai lớp có hai dòng) để lọc / gộp trong Excel.
/// </summary>
internal static class CourseReportWriter
{
    /// <summary>Một lớp trong báo cáo: dòng tổng của lớp + ma trận tiến độ (học viên) của lớp đó.</summary>
    public sealed record ClassPart(CourseReportClassDto Row, ClassProgressDto Progress);

    private static string Status(ClassStatus s) => s switch
    {
        ClassStatus.Planned => "Sắp mở",
        ClassStatus.Archived => "Đã kết thúc",
        _ => "Đang học",
    };

    private static string Status(CourseStatus s) => s == CourseStatus.Ended ? "Đã kết thúc" : "Đang mở";

    private static string N(int n) => n.ToString(CultureInfo.InvariantCulture);

    private static string Period(CourseReportDto r) => (r.StartsOn, r.EndsOn) switch
    {
        (null, null) => "chưa đặt thời gian",
        ({ } s, null) => $"từ {s:dd/MM/yyyy}",
        (null, { } e) => $"đến {e:dd/MM/yyyy}",
        ({ } s, { } e) => $"{s:dd/MM/yyyy} – {e:dd/MM/yyyy}",
    };

    private static string Levels(LevelCountsDto l) =>
        $"Giỏi {l.Excellent} · Khá {l.Good} · Trung bình {l.Average} · Cần luyện thêm {l.NeedsPractice} · Chưa xếp loại {l.Unrated}";

    public static byte[] Csv(CourseReportDto r, IReadOnlyList<ClassPart> parts)
    {
        var csv = new StringBuilder().AppendRow(["courseCode", "className", "instructor", "classStatus", "username", "fullName",
            "attempted", "passed", "assigned", "averageScore", "timePct", "timeRating", "level"]);
        foreach (var (row, p) in parts)
            foreach (var t in p.Trainees)
                csv.AppendRow([r.Code, row.Name, row.InstructorName, Status(row.Status), t.Username, t.FullName,
                    N(t.AttemptedCount), N(t.PassedCount), N(t.AssignedCount), ClassReportWriter.Number(t.AverageScore),
                    ClassReportWriter.Number(t.TimePct), ClassReportWriter.TimeLabel(t.TimeRating), ClassReportWriter.Label(t.Level)]);
        return CsvText.ToBytes(csv);
    }

    public static byte[] Pdf(CourseReportDto r, IReadOnlyList<ClassPart> parts, bool onlyOwnClasses, DateTimeOffset generatedAt)
    {
        PdfFonts.EnsureRegistered();
        using var document = new PdfDocument();
        document.Info.Title = $"Tổng kết khoá {r.Code}";
        var sheet = new ReportSheet(document);
        sheet.Line($"Tổng kết khoá {r.Code} · {r.Name}", 16, true, 24);
        sheet.Line($"{Status(r.Status)} · {Period(r)} · tạo lúc {generatedAt.ToOffset(TimeSpan.FromHours(7)):dd/MM/yyyy HH:mm}", 8, false, 14);
        if (onlyOwnClasses) sheet.Line("Bản của giảng viên: chỉ gồm các lớp do bạn phụ trách trong khoá.", 8, false, 14);
        sheet.Line($"{r.ClassCount} lớp · {r.TraineeCount} học viên · {r.AssignmentCount} bài giao · đã làm {r.AttemptedCount}/{r.CellCount} lượt giao · "
            + $"đạt {r.PassedCount} · điểm trung bình {ClassReportWriter.Text(r.AverageScore)} · {r.TraineesAllPassed} học viên đạt hết bài", 9, false, 15);
        sheet.Line($"Xếp loại cả khoá: {Levels(r.Levels)}", 9, false, 22);

        sheet.Table("Các lớp",
            [("Lớp", 100), ("Giảng viên", 88), ("Trạng thái", 54), ("Học viên", 42), ("Bài giao", 40), ("Đã làm", 48), ("Đạt", 40), ("Điểm TB", 42), ("Đạt hết bài", 0)],
            [.. parts.Select(x => new[]
            {
                x.Row.Name, x.Row.InstructorName, Status(x.Row.Status), N(x.Row.TraineeCount), N(x.Row.AssignmentCount),
                $"{x.Row.AttemptedCount}/{x.Row.CellCount}", N(x.Row.PassedCount), ClassReportWriter.Text(x.Row.AverageScore), N(x.Row.TraineesAllPassed),
            })], "Khoá chưa có lớp nào.");

        sheet.Table("Xếp loại học viên theo lớp",
            [("Lớp", 160), ("Giỏi", 55), ("Khá", 55), ("Trung bình", 70), ("Cần luyện thêm", 90), ("Chưa xếp loại", 0)],
            [.. parts.Select(x => new[]
            {
                x.Row.Name, N(x.Row.Levels.Excellent), N(x.Row.Levels.Good), N(x.Row.Levels.Average), N(x.Row.Levels.NeedsPractice), N(x.Row.Levels.Unrated),
            })], "Khoá chưa có lớp nào.");

        foreach (var (row, p) in parts)
            sheet.Table($"Lớp {row.Name} · {row.InstructorName}",
                [("STT", 30), ("Tài khoản", 92), ("Họ tên", 110), ("Đã làm", 42), ("Đạt", 34), ("Điểm TB", 50), ("Thời gian", 80), ("Xếp loại", 0)],
                [.. p.Trainees.Select((t, i) => new[]
                {
                    N(i + 1), t.Username, t.FullName, $"{t.AttemptedCount}/{t.AssignedCount}", N(t.PassedCount),
                    ClassReportWriter.Text(t.AverageScore), ClassReportWriter.Time(t.TimePct, t.TimeRating), ClassReportWriter.Label(t.Level),
                })], "Lớp chưa có học viên.");

        sheet.Line("Điểm TB theo trọng số bài giao, bài quá hạn chưa làm tính 0. Xếp loại theo điểm TB.", 8, false, 12);
        sheet.Line("Thời gian = % so với thời gian ước tính, xếp riêng: Nhanh, Đúng giờ, Chậm.", 8, false, 12);
        sheet.Line("Học viên học nhiều lớp được đếm ở từng lớp.", 8, false, 14);
        return sheet.Finish();
    }
}
