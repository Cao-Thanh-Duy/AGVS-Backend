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
    public void Pushback_hoan_chinh_noi_lien_toi_luc_chay_ve_bai()
    {
        var (_, stages) = Practices().Single(p => p.Code == "EX03-F16D-PushbackHoanChinh");
        var r = StageContinuity.Check(Chain(stages));
        // S06 TIẾN → S07 → S09 THÁO → S05 VỀ khớp; S05 VỀ → S04 còn hở tới khi có kịch bản cất cần về bãi (GĐ5, G-12)
        Assert.Equal([true, true, true, false], r.Select(c => c.Matches));
    }
}
