using AGVS.BLL.Common;
using AGVS.BLL.Modules.Auth;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AGVS.BLL.Modules.Seed;

public sealed class SeedOptions
{
    public const string Section = "Seed";
    /// <summary>Bật tạo tài khoản nhóm + dữ liệu demo khi CSDL trống (máy dev, VPS demo).</summary>
    public bool Enabled { get; set; }
    /// <summary>Mật khẩu chung của mọi tài khoản demo (máy dev: appsettings.Development.json; VPS: SEED_DEMO_PASSWORD).</summary>
    public string DemoPassword { get; set; } = "";
    /// <summary>Tắt riêng phần dữ liệu demo (lớp, bài giao, phiên tập…), chỉ giữ tài khoản nhóm.</summary>
    public bool DemoData { get; set; } = true;
}

/// <summary>Tài khoản của nhóm phát triển (Duy 27/11) — tên đăng nhập theo dạng AGVS.&lt;viết tắt họ đệm&gt;-&lt;Tên&gt;.</summary>
public static class DemoTeam
{
    public sealed record Account(string Username, string FullName, string? Email, UserRole Role);

    public static readonly Account[] Accounts =
    [
        new("AGVS.Admin", "Quản trị hệ thống", null, UserRole.Admin),
        new("AGVS.CT-Duy", "Cao Thành Duy", "caothanhduy295@gmail.com", UserRole.TrainingManager),
        new("AGVS.TM-Hoang", "Thái Minh Hoàng", "thaiminhhhoang48@gmail.com", UserRole.Instructor),
        new("AGVS.NQ-Lanh", "Nguyễn Quang Lanh", "quavipso1@gmail.com", UserRole.Trainee),
        new("AGVS.HNT-An", "Hoàng Nguyễn Thái An", "anhntse180663@fpt.edu.vn", UserRole.Trainee),
    ];

    public const string Admin = "AGVS.Admin";
    public const string Manager = "AGVS.CT-Duy";
    public const string Instructor = "AGVS.TM-Hoang";
}

/// <summary>
/// Tài khoản nhóm (5 tài khoản, mật khẩu Seed:DemoPassword, không bắt đổi mật khẩu). Chỉ chạy khi chưa có người dùng nào → chạy
/// lại an toàn. Dữ liệu demo (học viên, lớp, phiên tập…) do <see cref="DemoDataService"/> tạo sau khi có bài định sẵn.
/// </summary>
public sealed class DevSeedService(
    IUserRepository users,
    IUnitOfWork uow,
    IPasswordHasher hasher,
    IOptions<SeedOptions> options,
    TimeProvider clock,
    ILogger<DevSeedService> logger)
{
    public async Task SeedAsync(CancellationToken ct = default)
    {
        var opt = options.Value;
        if (!opt.Enabled) return;
        if (string.IsNullOrWhiteSpace(opt.DemoPassword))
            throw new InvalidOperationException("Seed:DemoPassword trống — đặt trong appsettings.Development.json hoặc SEED_DEMO_PASSWORD");
        if (await users.AnyAsync(ct)) return;

        var hash = hasher.Hash(opt.DemoPassword);
        // tài khoản nhóm tạo trước dữ liệu demo 8 tuần cho "ngày tạo" trên W-03 hợp lý
        var createdAt = clock.GetUtcNow().AddDays(-DemoDataService.SpanDays - 14);
        foreach (var a in DemoTeam.Accounts)
            users.Add(new User
            {
                Username = a.Username,
                FullName = a.FullName,
                Email = a.Email is null ? null : AccountRules.NormalizeEmail(a.Email),
                Role = a.Role,
                PasswordHash = hash,
                CreatedAt = createdAt,
            });
        await uow.SaveChangesAsync(ct);
        logger.LogInformation("Seed: đã tạo {Count} tài khoản nhóm ({Names})", DemoTeam.Accounts.Length, string.Join(", ", DemoTeam.Accounts.Select(a => a.Username)));
    }
}
