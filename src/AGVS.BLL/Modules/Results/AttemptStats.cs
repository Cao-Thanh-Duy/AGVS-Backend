using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Modules.Results;

/// <summary>
/// Số liệu của các lượt đã kết thúc tính lại từ phiên, chỉ lấy lượt bắt đầu từ <c>since</c> trở đi. Enrollment ASSIGNED dùng chung
/// theo học viên × phiên bản bài (BR-27), nên bài từng giao ở lớp khác mà học viên đã làm sẽ mang lượt cũ sang lớp mới — dòng của một
/// lớp chỉ tính lượt từ lúc lớp đó giao bài (Duy 27/11: học viên mới vào lớp, bài mới giao mà đã có điểm và lượt làm).
/// </summary>
public sealed record AttemptStats(
    int Count, int? BestScore, EnrollmentStatus Status, bool Late, DateTimeOffset? LastAttemptAt, Guid? BestSessionId, Guid? LastSessionId)
{
    public static readonly AttemptStats None = new(0, null, EnrollmentStatus.NotStarted, false, null, null, null);

    public static AttemptStats Of(IEnumerable<SessionAttempt> attempts, DateTimeOffset? since = null)
    {
        var list = attempts.Where(a => since is null || a.StartedAt >= since).OrderBy(a => a.StartedAt).ToList();
        if (list.Count == 0) return None;
        var best = Best(list);
        var status = list.Any(a => a.Outcome == SessionOutcome.Passed) ? EnrollmentStatus.Passed
            : list.Any(a => a.Outcome == SessionOutcome.Completed) ? EnrollmentStatus.Completed
            : EnrollmentStatus.NotPassed;
        var last = list[^1];
        return new AttemptStats(list.Count, best?.Score, status, best?.Late ?? false, last.EndedAt ?? last.StartedAt, best?.SessionId, last.SessionId);
    }

    /// <summary>Lượt tính điểm: điểm cao nhất (BR-27), bằng điểm thì lượt sau; không lượt nào có điểm thì lượt cuối.</summary>
    public static SessionAttempt? Best(IReadOnlyList<SessionAttempt> attempts) =>
        attempts.Where(a => a.Score.HasValue).OrderByDescending(a => a.Score).ThenByDescending(a => a.StartedAt).FirstOrDefault()
        ?? attempts.LastOrDefault();
}
