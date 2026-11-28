using AGVS.BLL.Modules.Exercises;
using AGVS.BLL.Modules.Seed;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests.Seed;

// GĐ4: bài luyện tập định sẵn ghi rõ nhánh cho kịch bản nhiều cách làm — nhánh phải có trong bảng trạng thái của kịch bản
public class ContentSeedBranchTests
{
    private static IReadOnlyList<(string Code, IReadOnlyList<(string Scenario, string? Branch)> Stages)> Practices() => ContentSeedService.PracticeChains;

    private static StageContinuity.Stage[] Chain(IReadOnlyList<(string Scenario, string? Branch)> stages) =>
        [.. stages.Select((s, i) => new StageContinuity.Stage(i + 1, s.Branch, StageContinuity.Read(ReferenceData.ScenarioStateVariants[s.Scenario])))];

    [Fact]
    public void Kich_ban_nhieu_cach_lam_trong_bai_dinh_san_deu_ghi_nhanh_hop_le()
    {
        foreach (var (code, stages) in Practices())
            foreach (var s in stages)
            {
                var branches = StageContinuity.Branches(StageContinuity.Read(ReferenceData.ScenarioStateVariants[s.Scenario]));
                if (branches.Count == 0) Assert.True(s.Branch is null, $"{code} {s.Scenario}: kịch bản một cách làm không ghi nhánh");
                else Assert.True(s.Branch is not null && branches.Contains(s.Branch), $"{code} {s.Scenario}: nhánh '{s.Branch}' không có trong {string.Join(", ", branches)}");
            }
    }

    [Fact]
    public void Ca_10_bai_dinh_san_lien_mach_moi_cap_giai_doan()
    {
        // GĐ6 (plan mục 4b): sau khi chèn kịch bản nối, bài nhiều giai đoạn nào cũng khớp mọi cặp — Portal hiện "Liền mạch"
        Assert.Equal(10, Practices().Count);
        foreach (var (code, stages) in Practices())
            foreach (var c in StageContinuity.Check(Chain(stages)))
                Assert.True(c.Matches, $"{code}: giai đoạn {c.FromStage} → {c.ToStage} lệch: {string.Join("; ", c.Differences)}");
    }

    [Theory]
    [InlineData("EX01-F4D-LamQuenXe", "S01-F4D-KiemTraXe,S11-F4D-KhoiDongTaiBai,S03-F4D-TienLuiLai,S04-F4D-DungDoTatMay")]
    [InlineData("EX02-F4D-DollyULD", "S12-F4D-NoiDollyRaTapKet,S10-F4D-KeoDuongCongVu,S05-F4D-DollyXeNangULD,S13-F4D-RoiXeNangVeDiemCho,S10-F4D-KeoDuongCongVu,S14-F4D-TraDollyVeBai")]
    [InlineData("EX05-F4D-CaDemULD", "S01-F4D-KiemTraXe,S11-F4D-KhoiDongTaiBai,S12-F4D-NoiDollyRaTapKet,S10-F4D-KeoDuongCongVu,S05-F4D-DollyXeNangULD")]
    [InlineData("EX02-F16D-NoiCanTauBay", "S01-F16D-KiemTraXeVaCan,S02-F16D-KhoiDong,S10-F16D-LapCanTaiBai,S05-F16D-ChayKemCan,S11-F16D-ChuyenCanMocTruoc,S06-F16D-TiepCanNoiCan")]
    [InlineData("EX03-F16D-PushbackHoanChinh", "S06-F16D-TiepCanNoiCan,S07-F16D-PushbackA320,S09-F16D-LapThaoCan,S05-F16D-ChayKemCan,S12-F16D-CatCanVeBai,S04-F16D-DungDoTatMay")]
    public void Bai_sua_theo_plan_dung_chuoi_kich_ban(string code, string chain)
    {
        var (_, stages) = Practices().Single(p => p.Code == code);
        Assert.Equal(chain.Split(','), stages.Select(s => s.Scenario));
    }
}
