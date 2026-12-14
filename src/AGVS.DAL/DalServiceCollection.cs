using AGVS.DAL.Postgres;
using AGVS.DAL.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AGVS.DAL;

public static class DalServiceCollection
{
    /// <summary>Đăng ký Postgres (EF Core) và repository. Gọi từ AGVS.BLL (API không gọi trực tiếp).</summary>
    public static IServiceCollection AddDal(this IServiceCollection services, IConfiguration configuration)
    {
        var postgres = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:Postgres — xem appsettings.json");

        services.AddDbContext<AgvsDbContext>(o => o
            .UseNpgsql(postgres, npg => npg.MigrationsHistoryTable("__ef_migrations_history"))
            .UseSnakeCaseNamingConvention());

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IClassRepository, ClassRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IResultRepository, ResultRepository>();
        services.AddScoped<ICatalogRepository, CatalogRepository>();
        services.AddScoped<IVehicleAuthoringRepository, VehicleAuthoringRepository>();
        services.AddScoped<ISettingsRepository, SettingsRepository>();
        services.AddScoped<IExerciseRepository, ExerciseRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ILaunchTicketRepository, LaunchTicketRepository>();
        services.AddScoped<IReleaseRepository, ReleaseRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IManualRepository, ManualRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }

    /// <summary>Áp migration Postgres. Chỉ gọi khi cấu hình Database:MigrateOnStartup = true.</summary>
    public static async Task MigrateDatabasesAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AgvsDbContext>().Database.MigrateAsync(ct);
    }
}
