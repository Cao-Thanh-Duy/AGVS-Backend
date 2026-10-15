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

    /// <summary>Lớp của học viên (chỉ Trainee có).</summary>
    public Guid? ClassId { get; set; }
    public TrainingClass? Class { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
