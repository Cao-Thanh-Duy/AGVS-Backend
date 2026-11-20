using AGVS.BLL.Modules.Auth;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AGVS.BLL.Modules.Seed;

public sealed class BootstrapOptions
{
    public const string Section = "Bootstrap";
    /// <summary>Tên đăng nhập Administrator đầu tiên của môi trường thật (VPS).</summary>
    public string AdminUsername { get; set; } = "admin";
    /// <summary>Mật khẩu tạm của Administrator đầu tiên. Trống = không tạo. Chỉ đặt bằng biến môi trường.</summary>
    public string AdminPassword { get; set; } = "";
}

/// <summary>
/// Môi trường thật không bật seed demo nên chưa có ai đăng nhập được Portal. Khi CSDL chưa có Administrator ACTIVE
/// nào và có Bootstrap:AdminPassword, tạo một Administrator dùng mật khẩu đó làm mật khẩu tạm (phải đổi ở lần đăng
/// nhập đầu — BR-05). Đã có Administrator thì không làm gì, nên để biến môi trường lại cũng an toàn.
/// </summary>
public sealed class BootstrapAdminService(
    IUserRepository users,
    IUnitOfWork uow,
    IPasswordHasher hasher,
    IOptions<BootstrapOptions> options,
    ILogger<BootstrapAdminService> logger)
{
    public async Task SeedAsync(CancellationToken ct = default)
    {
        var opt = options.Value;
        if (string.IsNullOrWhiteSpace(opt.AdminPassword)) return;
        if (await users.CountActiveAdminsAsync(ct) > 0) return;

        var username = opt.AdminUsername.Trim().ToLowerInvariant();
        if (await users.GetByUsernameAsync(username, ct) is not null)
        {
            logger.LogWarning("Bootstrap: đã có tài khoản {Username} nhưng không phải Administrator ACTIVE — bỏ qua", username);
            return;
        }

        users.Add(new User
        {
            Username = username,
            FullName = "Quản trị hệ thống",
            Role = UserRole.Admin,
            PasswordHash = hasher.Hash(opt.AdminPassword),
            MustChangePassword = true,
        });
        await uow.SaveChangesAsync(ct);
        logger.LogInformation("Bootstrap: đã tạo Administrator {Username}, phải đổi mật khẩu ở lần đăng nhập đầu", username);
    }
}
