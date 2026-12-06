namespace AGVS.DAL.Entities;

/// <summary>
/// Refresh token xoay vòng: chỉ lưu SHA-256 của token (lộ CSDL cũng không dùng được token).
/// Dùng lại token đã bị thay → coi như bị đánh cắp, thu hồi mọi phiên của người dùng (xem AuthService).
/// </summary>
public class RefreshToken : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public required string TokenHash { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public string? ReplacedByHash { get; set; }
    /// <summary>"launcher" | "portal" | "simulator" — để biết phiên nào thuộc ứng dụng nào.</summary>
    public required string Client { get; set; }

    /// <summary>Phiên đăng nhập (sid trong JWT); token Unity dùng chung sid với phiên Launcher đã xin vé.</summary>
    public Guid SessionId { get; set; }

    /// <summary>Lúc đăng nhập — giữ nguyên qua mọi lần xoay vòng; quá 8 giờ thì không refresh được (BR-02).</summary>
    public DateTimeOffset SessionStartedAt { get; set; }

    public bool IsActive(DateTimeOffset now) => RevokedAt is null && ExpiresAt > now;
}
