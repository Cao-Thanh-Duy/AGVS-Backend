using AGVS.BLL.Modules.Results;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Tests.Results;

// Duy 28/11: giao bài có chọn cách lấy điểm khi học viên làm nhiều lượt.
public class AttemptStatsTests
{
    private static readonly DateTimeOffset T0 = new(2026, 11, 28, 8, 0, 0, TimeSpan.Zero);
    private static readonly Guid E = Guid.NewGuid();

    private static SessionAttempt A(int minute, short? score, SessionOutcome outcome, bool late = false) =>
        new(E, Guid.NewGuid(), T0.AddMinutes(minute), T0.AddMinutes(minute + 5), score, outcome, late, false);

    // 3 lượt: 90 đạt, 60 chưa đạt, 70 chưa đạt (ngưỡng 80)
    private static readonly SessionAttempt[] Three =
        [A(0, 90, SessionOutcome.Passed), A(10, 60, SessionOutcome.Failed), A(20, 70, SessionOutcome.Failed)];

    [Fact]
    public void Diem_cao_nhat_lay_90_va_dat()
    {
        var s = AttemptStats.Of(Three, ScoringMethod.Best, 80);
        Assert.Equal((3, (int?)90, EnrollmentStatus.Passed), (s.Count, (int?)s.BestScore, s.Status));
        Assert.Equal(Three[0].SessionId, s.BestSessionId);
    }

    [Fact]
    public void Luot_gan_nhat_lay_70_va_chua_dat()
    {
        var s = AttemptStats.Of(Three, ScoringMethod.Latest, 80);
        Assert.Equal((3, (int?)70, EnrollmentStatus.NotPassed), (s.Count, (int?)s.BestScore, s.Status));
        Assert.Equal(Three[2].SessionId, s.BestSessionId);
    }

    [Fact]
    public void Luot_dau_lay_90_va_dat()
    {
        var s = AttemptStats.Of(Three, ScoringMethod.First, 80);
        Assert.Equal(((int?)90, EnrollmentStatus.Passed), ((int?)s.BestScore, s.Status));
    }

    [Fact]
    public void Trung_binh_73_duoi_nguong_thi_chua_dat_du_co_luot_dat()
    {
        var s = AttemptStats.Of(Three, ScoringMethod.Average, 80);
        Assert.Equal((3, (int?)73, EnrollmentStatus.NotPassed), (s.Count, (int?)s.BestScore, s.Status));
    }

    [Fact]
    public void Trung_binh_bo_luot_khong_co_diem_va_dat_khi_du_nguong()
    {
        var s = AttemptStats.Of([A(0, 80, SessionOutcome.Passed), A(10, null, SessionOutcome.Aborted), A(20, 90, SessionOutcome.Passed)],
            ScoringMethod.Average, 80);
        Assert.Equal((3, (int?)85, EnrollmentStatus.Passed), (s.Count, (int?)s.BestScore, s.Status));
    }

    [Fact]
    public void Bai_giao_dung_cach_lay_diem_cua_bai_giao()
    {
        var assignment = new ClassExercise { CreatedAt = T0.AddDays(-1), ScoringMethod = ScoringMethod.Latest };
        var s = AttemptStats.Of(Three, assignment);
        Assert.Equal((int?)70, (int?)s.BestScore);
    }
}
