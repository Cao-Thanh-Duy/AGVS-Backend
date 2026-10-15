namespace AGVS.DAL.Entities;

/// <summary>Khoá chính Guid v7 (tăng dần theo thời gian → index Postgres gọn hơn Guid ngẫu nhiên) + mốc thời gian.</summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
}
