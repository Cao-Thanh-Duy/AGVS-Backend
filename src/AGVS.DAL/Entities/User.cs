namespace AGVS.DAL.Entities;

/// <summary>Tài khoản đăng nhập của mọi vai trò.</summary>
public class User : BaseEntity
{
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public required string FullName { get; set; }
    public string? Email { get; set; }
    public UserRole Role { get; set; }
    /// <summary>users.status: ACTIVE / INACTIVE.</summary>
    public UserStatus Status { get; set; } = UserStatus.Active;

    public bool IsActive
    {
        get => Status == UserStatus.Active;
        set => Status = value ? UserStatus.Active : UserStatus.Inactive;
    }

    /// <summary>Tài khoản mới / mật khẩu tạm → phải đổi mật khẩu trước khi làm việc khác (BR-05).</summary>
    public bool MustChangePassword { get; set; }

    /// <summary>BR-01: số lần sai mật khẩu trong cửa sổ 15 phút tính từ FailedLoginWindowStart (đếm chung Portal + Launcher).</summary>
    public int FailedLoginCount { get; set; }
    public DateTimeOffset? FailedLoginWindowStart { get; set; }
    public DateTimeOffset? LockedUntil { get; set; }

    /// <summary>Mật khẩu tạm (Admin cấp, BR-05) chỉ dùng được đến mốc này; null = không giới hạn (mật khẩu thường).</summary>
    public DateTimeOffset? TempPasswordExpiresAt { get; set; }

    /// <summary>JWT phát hành trước mốc này bị từ chối (đổi mật khẩu, đổi vai trò, vô hiệu hoá).</summary>
    public DateTimeOffset? TokenValidAfter { get; set; }

    /// <summary>BR-43: phiên Launcher duy nhất còn hiệu lực; token Launcher/Unity mang sid khác → AUTH_SESSION_REPLACED.</summary>
    public Guid? LauncherSessionId { get; set; }
    public DateTimeOffset? LauncherSessionStartedAt { get; set; }

    public DateTimeOffset? LastLoginAt { get; set; }

    /// <summary>Khoá tương tranh (cột hệ thống xmin của Postgres) — sửa đồng thời → CONCURRENT_EDIT.</summary>
    public uint RowVersion { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
