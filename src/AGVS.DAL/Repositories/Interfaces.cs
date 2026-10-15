using AGVS.DAL.Entities;
using AGVS.DAL.Mongo;

namespace AGVS.DAL.Repositories;

// BLL chỉ dùng các interface này — không đụng DbContext / IMongoCollection trực tiếp (AGENTS.md §5).

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    /// <summary>Tìm theo tên đăng nhập, không phân biệt hoa thường. Kèm lớp (Class).</summary>
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<bool> AnyAsync(CancellationToken ct = default);
    void Add(User user);
}

public interface IClassRepository
{
    Task<TrainingClass?> GetByCodeAsync(string code, CancellationToken ct = default);
    void Add(TrainingClass trainingClass);
}

public interface IRefreshTokenRepository
{
    /// <summary>Kèm User.</summary>
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default);
    /// <summary>Thu hồi mọi phiên còn hiệu lực của người dùng (đăng xuất mọi nơi / phát hiện token bị đánh cắp).</summary>
    Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken ct = default);
    void Add(RefreshToken token);
}

public interface IReleaseRepository
{
    Task<Release?> GetLatestAsync(ReleaseApp app, CancellationToken ct = default);
    Task<bool> AnyAsync(CancellationToken ct = default);
    void Add(Release release);
}

/// <summary>Ghi telemetry của lượt tập vào MongoDB.</summary>
public interface ITelemetryStore
{
    Task AddBatchAsync(TelemetryBatchDocument batch, CancellationToken ct = default);
    Task AddEventsAsync(IReadOnlyCollection<AttemptEventDocument> events, CancellationToken ct = default);
}

/// <summary>Lưu mọi thay đổi Postgres trong một giao dịch — BLL gọi một lần ở cuối mỗi nghiệp vụ.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
