namespace AGVS.DAL.Entities;

/// <summary>Khoá chính Guid v7 (tăng dần theo thời gian → index Postgres gọn hơn Guid ngẫu nhiên) + mốc thời gian.</summary>
public abstract class BaseEntity : Entity
{
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
}

/// <summary>Chỉ có khoá chính Guid v7 — dùng cho bảng mà Physical ERD v7.0 không có created_at / updated_at.</summary>
public abstract class Entity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
}
