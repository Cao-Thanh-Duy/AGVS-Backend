using AGVS.DAL;

using Microsoft.Extensions.DependencyInjection;

namespace AGVS.BLL.Modules.Seed;

public static class DatabaseInitializer
{
    /// <summary>
    /// Áp migration Postgres, tạo index Mongo, rồi seed dữ liệu demo (nếu Seed:Enabled).
    /// API gọi hàm này lúc khởi động khi Database:MigrateOnStartup = true — chỉ bật ở Development.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await services.MigrateDatabasesAsync(ct);
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<DevSeedService>().SeedAsync(ct);
    }
}
