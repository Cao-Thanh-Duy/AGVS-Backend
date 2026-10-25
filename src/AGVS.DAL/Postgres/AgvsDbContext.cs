using AGVS.DAL.Entities;

using Microsoft.EntityFrameworkCore;

namespace AGVS.DAL.Postgres;

/// <summary>
/// CSDL nghiệp vụ (PostgreSQL). Tên bảng/cột snake_case (UseSnakeCaseNamingConvention ở DalServiceCollection).
/// Cấu hình từng bảng nằm trong Configurations/ — thêm bảng mới: tạo entity + IEntityTypeConfiguration + migration.
/// </summary>
public class AgvsDbContext(DbContextOptions<AgvsDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<TrainingClass> Classes => Set<TrainingClass>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<LaunchTicket> LaunchTickets => Set<LaunchTicket>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Scenario> Scenarios => Set<Scenario>();
    public DbSet<ScoringParameter> ScoringParameters => Set<ScoringParameter>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<Attempt> Attempts => Set<Attempt>();
    public DbSet<Release> Releases => Set<Release>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgvsDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Enum lưu dạng chữ ("Trainee", "Night"…) → đọc CSDL hiểu ngay, thêm giá trị mới không lệch số
        configurationBuilder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(32);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified) entry.Entity.UpdatedAt = now;
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
