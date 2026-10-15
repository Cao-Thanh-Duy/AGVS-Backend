using AGVS.DAL.Mongo;
using AGVS.DAL.Postgres;
using AGVS.DAL.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using MongoDB.Driver;

namespace AGVS.DAL;

public static class DalServiceCollection
{
    /// <summary>Đăng ký Postgres (EF Core), MongoDB và repository. Gọi từ AGVS.BLL (API không gọi trực tiếp).</summary>
    public static IServiceCollection AddDal(this IServiceCollection services, IConfiguration configuration)
    {
        var postgres = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:Postgres — xem appsettings.json");

        services.AddDbContext<AgvsDbContext>(o => o
            .UseNpgsql(postgres, npg => npg.MigrationsHistoryTable("__ef_migrations_history"))
            .UseSnakeCaseNamingConvention());

        services.Configure<MongoOptions>(configuration.GetSection(MongoOptions.Section));
        services.AddSingleton<IMongoClient>(sp => new MongoClient(sp.GetRequiredService<IOptions<MongoOptions>>().Value.ConnectionString));
        services.AddSingleton<MongoContext>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IClassRepository, ClassRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IReleaseRepository, ReleaseRepository>();
        services.AddScoped<ITelemetryStore, TelemetryStore>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }

    /// <summary>Áp migration Postgres + tạo index Mongo. Chỉ gọi khi cấu hình Database:MigrateOnStartup = true.</summary>
    public static async Task MigrateDatabasesAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AgvsDbContext>().Database.MigrateAsync(ct);
        await scope.ServiceProvider.GetRequiredService<MongoContext>().EnsureIndexesAsync(ct);
    }
}
