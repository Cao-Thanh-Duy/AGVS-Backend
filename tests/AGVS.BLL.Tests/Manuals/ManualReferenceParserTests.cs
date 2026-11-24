using System.Text.RegularExpressions;

using AGVS.BLL.Modules.Manuals;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests.Manuals;

/// <summary>Tách chuỗi tham chiếu giáo trình: mọi chuỗi đang seed phải ra mục hợp lệ, không rơi mất mục nào.</summary>
public class ManualReferenceParserTests
{
    private const string M095 = "VJC-VJAA-M-095";
    private const string M096 = "VJC-VJAA-M-096";
    private static readonly Regex ValidCode = new(@"^(PL\d+:)?\d+(\.\d+)*$");

    [Fact]
    public void Tach_muc_buoc_ghi_chu_va_muc_sau_dau_cham_phay_dung_giao_trinh_truoc()
    {
        var r = ManualReferenceParser.Parse("M-096 §8.5.3 bước 13 – 17; §8.6 lưu ý", M095);
        Assert.Collection(r.Refs,
            a => Assert.Equal((M096, "8.5.3", (string?)null, "bước 13 – 17"), (a.SyllabusCode, a.Code, a.EndCode, a.Note)),
            b => Assert.Equal((M096, "8.6", "lưu ý"), (b.SyllabusCode, b.Code, b.Note)));
        Assert.Empty(r.OtherSources);
    }

    [Fact]
    public void Muc_cua_kich_ban_khoang_muc_chuong_phu_luc_trang_in()
    {
        var bare = ManualReferenceParser.Parse("2.5.2 – 2.5.4, 7", M096).Refs;
        Assert.Equal(("2.5.2", "2.5.4"), (bare[0].Code, bare[0].EndCode));
        Assert.Equal("7", bare[1].Code);

        var ch = ManualReferenceParser.Parse("M-096 ch.10, tr.10-1; SRS BR-13", null);
        Assert.Equal("10", ch.Refs.Single().Code);
        Assert.Equal(["10-1"], ch.Refs.Single().PageLabels);
        Assert.Equal(["SRS BR-13"], ch.OtherSources);

        var pl = ManualReferenceParser.Parse("M-095 Phụ lục 1 §1.3.5; Phụ lục 3 §3.6", null).Refs;
        Assert.Equal(["PL1:1.3.5", "PL3:3.6"], pl.Select(x => x.Code));

        var zone = ManualReferenceParser.Parse("M-095 §5.2.2 b) (tr. 5-10)", null).Refs.Single();
        Assert.Equal(("5.2.2", "b)"), (zone.Code, zone.Note));
        Assert.Equal(["5-10"], zone.PageLabels);
    }

    [Fact]
    public void Khong_co_giao_trinh_thi_la_nguon_khac()
    {
        var r = ManualReferenceParser.Parse("Đề xuất nhóm; giá trị thử nghiệm", M096);
        Assert.Empty(r.Refs);
        Assert.Equal(2, r.OtherSources.Count);
        Assert.Empty(ManualReferenceParser.Parse("   ", M096).Refs);
    }

    [Fact]
    public void Moi_chuoi_seed_co_ma_giao_trinh_deu_ra_muc_hop_le()
    {
        var syllabusOf = ReferenceData.Scenarios.ToDictionary(s => s.Id, s => ReferenceData.Syllabi.Single(x => x.Id == s.SyllabusId).Code);
        var objectiveScenario = ReferenceData.ScenarioObjectives.ToDictionary(o => o.Id, o => o.ScenarioId);
        var texts = ReferenceData.Scenarios.Where(s => s.ManualSection is not null).Select(s => (s.ManualSection!, syllabusOf[s.Id]))
            .Concat(ReferenceData.ScenarioSteps.Where(s => s.ManualReference is not null)
                .Select(s => (s.ManualReference!, syllabusOf[objectiveScenario[s.ObjectiveId]])))
            .ToList();
        Assert.NotEmpty(texts);
        foreach (var (text, syllabus) in texts)
        {
            var r = ManualReferenceParser.Parse(text, syllabus);
            // chuỗi có "§", "mục", số mục hoặc "ch." phải ra ít nhất một mục, mọi mã đúng dạng
            if (Regex.IsMatch(text, @"§|\bch\.|^\s*\d")) Assert.True(r.Refs.Count > 0, text);
            Assert.All(r.Refs, x => Assert.Matches(ValidCode, x.Code));
            Assert.All(r.Refs, x => Assert.True(x.SyllabusCode is M095 or M096, text));
        }
    }

    [Theory]
    [InlineData("8.5.3", "8.5")]
    [InlineData("8", null)]
    [InlineData("PL3:3.5", "PL3:3")]
    [InlineData("PL3:3", "PL3")]
    public void Muc_cha(string code, string? parent) => Assert.Equal(parent, ManualReferenceParser.ParentOf(code));

    [Theory]
    [InlineData("8.5.3", null, "§8.5.3")]
    [InlineData("10", null, "Chương 10")]
    [InlineData("PL3:3.5", null, "Phụ lục 3 §3.5")]
    [InlineData("2.5.2", "2.5.4", "§2.5.2 – 2.5.4")]
    public void Cach_ghi_tren_giao_dien(string code, string? end, string expected) => Assert.Equal(expected, ManualReferenceParser.Display(code, end));
}
