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
    /// <summary>Bật tạo dữ liệu demo khi CSDL trống. CHỈ bật ở Development.</summary>
    public bool Enabled { get; set; }
    /// <summary>Mật khẩu chung của 4 tài khoản demo (đặt trong appsettings.Development.json).</summary>
    public string DemoPassword { get; set; } = "";
    /// <summary>Tên đăng nhập + email từng tài khoản demo (VPS đặt bằng biến môi trường Seed__Admin__Username…).</summary>
    public DemoAccountOptions Admin { get; set; } = new() { Username = "admin" };
    public DemoAccountOptions Manager { get; set; } = new() { Username = "manager" };
    public DemoAccountOptions Instructor { get; set; } = new() { Username = "instructor" };
    public DemoAccountOptions Trainee { get; set; } = new() { Username = "trainee" };
}

public sealed class DemoAccountOptions
{
    /// <summary>BR-04: 4–32 ký tự, chỉ chữ, số, dấu chấm, gạch dưới (không có @).</summary>
    public string Username { get; set; } = "";
    /// <summary>Email; trống = không đặt.</summary>
    public string? Email { get; set; }
}

/// <summary>
/// Dữ liệu demo cho máy dev: 4 tài khoản theo 4 vai trò, 1 lớp, 1 bản Launcher (để trang tải của Web chạy thật).
/// Chỉ chạy khi chưa có người dùng nào → chạy lại an toàn. Xe + kịch bản đi theo migration (DAL ReferenceData).
/// </summary>
public sealed class DevSeedService(
    IUserRepository users,
    IClassRepository classes,
    IReleaseRepository releases,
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
            throw new InvalidOperationException("Seed:DemoPassword trống — đặt trong appsettings.Development.json");

        // cấu hình sai (tên có @, email lạ, trùng tên) thì dừng khởi động với lỗi rõ — không tạo tài khoản sai luật BR-04
        var accounts = new[] { (opt.Admin, "Admin"), (opt.Manager, "Manager"), (opt.Instructor, "Instructor"), (opt.Trainee, "Trainee") };
        foreach (var (account, key) in accounts)
        {
            if (!AccountRules.UsernamePattern().IsMatch(account.Username.Trim()))
                throw new InvalidOperationException($"Seed:{key}:Username \"{account.Username}\" sai luật: 4–32 ký tự, chỉ chữ, số, dấu chấm, gạch dưới");
            if (!string.IsNullOrWhiteSpace(account.Email) && !AccountRules.EmailPattern().IsMatch(account.Email.Trim()))
                throw new InvalidOperationException($"Seed:{key}:Email \"{account.Email}\" không phải email hợp lệ");
        }
        if (accounts.Select(a => AccountRules.NormalizeUsername(a.Item1.Username)).Distinct().Count() != accounts.Length)
            throw new InvalidOperationException("Seed: 4 tài khoản demo phải khác tên đăng nhập");

        var adminUsername = AccountRules.NormalizeUsername(opt.Admin.Username);
        User? admin = null;
        if (!await users.AnyAsync(ct))
        {
            var hash = hasher.Hash(opt.DemoPassword);
            var instructor = NewUser(opt.Instructor, "Trần Thị Bình", UserRole.Instructor, hash);
            var k18 = new TrainingClass { Code = "K18A01", Name = "Lớp vận hành xe mặt đất K18-01", Instructor = instructor };
            classes.Add(k18);

            admin = NewUser(opt.Admin, "Quản trị hệ thống", UserRole.Admin, hash);
            users.Add(admin);
            var manager = NewUser(opt.Manager, "Lê Văn Cường", UserRole.TrainingManager, hash);
            users.Add(manager);
            users.Add(instructor);
            var trainee = NewUser(opt.Trainee, "Nguyễn Văn An", UserRole.Trainee, hash);
            users.Add(trainee);
            logger.LogInformation("Seed: đã tạo 4 tài khoản demo ({Admin}, {Manager}, {Instructor}, {Trainee}) và lớp K18-01",
                admin.Username, manager.Username, instructor.Username, trainee.Username);
        }

        if (!await releases.AnyAsync(ct))
        {
            // client_releases.published_by bắt buộc (Physical ERD v7.0)
            admin ??= await users.GetByUsernameAsync(adminUsername, ct);
            if (admin is null) { await uow.SaveChangesAsync(ct); return; }
            releases.Add(new Release
            {
                App = ReleaseApp.Launcher,
                Version = "0.1.0",
                FileName = "AGVS-Launcher_0.1.0_x64-setup.exe",
                DownloadUrl = "https://example.com/downloads/AGVS-Launcher_0.1.0_x64-setup.exe",
                SizeBytes = 8_912_345,
                Sha256 = "3f2a9c4e1b7d8a06c5e4f3b2a1908f7e6d5c4b3a2918f7e6d5c4b3a2918f7e6d",
                ReleasedAt = clock.GetUtcNow(),
                PublishedBy = admin,
                Notes = ["Đăng nhập bằng tài khoản do Instructor cấp", "Tự kiểm tra và tải bản mô phỏng mới nhất"],
            });
            logger.LogInformation("Seed: đã tạo bản Launcher mẫu 0.1.0");
        }

        await uow.SaveChangesAsync(ct);
    }

    private static User NewUser(DemoAccountOptions account, string fullName, UserRole role, string hash) => new()
    {
        Username = AccountRules.NormalizeUsername(account.Username),
        Email = string.IsNullOrWhiteSpace(account.Email) ? null : AccountRules.NormalizeEmail(account.Email),
        FullName = fullName,
        Role = role,
        PasswordHash = hash,
    };
}
