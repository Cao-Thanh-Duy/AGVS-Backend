namespace AGVS.DAL.Entities;

/// <summary>
/// Vé mở Simulation Client (SRS 3.8.2): Launcher xin, truyền qua dòng lệnh, Unity đổi lấy token riêng.
/// Chỉ lưu SHA-256; dùng đúng một lần, sống 60 giây; gắn với phiên Launcher đã xin nó (SessionId).
/// </summary>
public class LaunchTicket : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public required string TicketHash { get; set; }
    public Guid SessionId { get; set; }
    public DateTimeOffset SessionStartedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
}
