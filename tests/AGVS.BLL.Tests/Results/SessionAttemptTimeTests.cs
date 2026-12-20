using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Tests.Results;

public sealed class SessionAttemptTimeTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 19, 9, 0, 0, TimeSpan.Zero);

    // UI issue #02 (20/12): lượt bị ngắt 0:17 từng hiện "Nhanh · 4%"
    [Fact]
    public void Luot_bi_ngat_khong_co_phan_tram_thoi_gian()
    {
        var aborted = new SessionAttempt(Guid.NewGuid(), Guid.NewGuid(), Start, Start.AddSeconds(17), 0, SessionOutcome.Aborted, false, false, EstimatedMinutes: 7);
        Assert.Null(aborted.TimePct);

        var done = aborted with { Outcome = SessionOutcome.Passed, EndedAt = Start.AddMinutes(7) };
        Assert.Equal(100m, done.TimePct);
    }
}
