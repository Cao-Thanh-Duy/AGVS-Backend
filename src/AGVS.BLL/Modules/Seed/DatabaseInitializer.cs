using AGVS.DAL;

using Microsoft.Extensions.DependencyInjection;

namespace AGVS.BLL.Modules.Seed;

public static class DatabaseInitializer
{
    /// <summary>
    /// Áp migration Postgres rồi seed: tài khoản nhóm, bài định sẵn, bộ phận xe, dữ liệu demo (Seed:Enabled).
    /// API gọi hàm này lúc khởi động khi Database:MigrateOnStartup = true (Development, và VPS qua biến môi trường).
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await services.MigrateDatabasesAsync(ct);
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<DevSeedService>().SeedAsync(ct);
        await scope.ServiceProvider.GetRequiredService<BootstrapAdminService>().SeedAsync(ct);
        // sau seed demo: tài khoản hệ thống của bài định sẵn không được làm "đã có người dùng" trước khi tạo tài khoản demo
        await scope.ServiceProvider.GetRequiredService<ContentSeedService>().SeedAsync(ct);
        await scope.ServiceProvider.GetRequiredService<VehicleComponentSeedService>().SeedAsync(ct);
        // dữ liệu demo cần bài định sẵn (ContentSeedService) — chạy sau cùng, mỗi bước tự mở scope riêng
        await scope.ServiceProvider.GetRequiredService<DemoDataService>().SeedAsync(ct);
        // CSDL demo đã có học viên nhưng chưa có lượt làm (vd. sau khi xoá lượt chấm theo luật cũ) → nạp lại lượt làm
        await scope.ServiceProvider.GetRequiredService<DemoDataService>().RefillSessionsAsync(ct);
    }
}
