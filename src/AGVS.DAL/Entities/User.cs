namespace AGVS.DAL.Entities;

/// <summary>Tài khoản đăng nhập của mọi vai trò.</summary>
public class User : BaseEntity
{
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public required string FullName { get; set; }
    public string? Email { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>Tài khoản mới / mật khẩu tạm → phải đổi mật khẩu trước khi làm việc khác (BR-05).</summary>
    public bool MustChangePassword { get; set; }

    /// <summary>Lớp của học viên (chỉ Trainee có).</summary>
    public Guid? ClassId { get; set; }
    public TrainingClass? Class { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
