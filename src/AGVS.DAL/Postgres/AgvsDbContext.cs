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
    public DbSet<RoleDefinition> Roles => Set<RoleDefinition>();
    public DbSet<TrainingClass> Classes => Set<TrainingClass>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<LaunchTicket> LaunchTickets => Set<LaunchTicket>();
    public DbSet<Release> Releases => Set<Release>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // Danh mục
    public DbSet<Syllabus> Syllabi => Set<Syllabus>();
    public DbSet<VehicleSyllabus> VehicleSyllabi => Set<VehicleSyllabus>();
    public DbSet<ApronMap> Maps => Set<ApronMap>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleComponent> VehicleComponents => Set<VehicleComponent>();
    public DbSet<VehicleType> VehicleTypes => Set<VehicleType>();
    public DbSet<VehicleModel> VehicleModels => Set<VehicleModel>();
    public DbSet<ActionType> ActionTypes => Set<ActionType>();
    public DbSet<ComponentAction> ComponentActions => Set<ComponentAction>();
    public DbSet<ActionStep> ActionSteps => Set<ActionStep>();
    public DbSet<StepMotion> StepMotions => Set<StepMotion>();
    public DbSet<Scenario> Scenarios => Set<Scenario>();
    public DbSet<ScenarioObjective> ScenarioObjectives => Set<ScenarioObjective>();
    public DbSet<ScenarioStep> ScenarioSteps => Set<ScenarioStep>();
    public DbSet<WeatherPreset> WeatherPresets => Set<WeatherPreset>();
    public DbSet<ScoreRule> ScoreRules => Set<ScoreRule>();
    public DbSet<ScoringWeight> ScoringWeights => Set<ScoringWeight>();
    public DbSet<ManualEdition> ManualEditions => Set<ManualEdition>();
    public DbSet<ManualPage> ManualPages => Set<ManualPage>();
    public DbSet<ManualSection> ManualSections => Set<ManualSection>();
    public DbSet<ManualQuote> ManualQuotes => Set<ManualQuote>();

    // Bài tập
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<ExerciseVersion> ExerciseVersions => Set<ExerciseVersion>();
    public DbSet<ExerciseStage> ExerciseStages => Set<ExerciseStage>();
    public DbSet<EvaluationRule> EvaluationRules => Set<EvaluationRule>();

    // Lớp, giao bài, phiên tập
    public DbSet<ClassMember> ClassMembers => Set<ClassMember>();
    public DbSet<ClassExercise> ClassExercises => Set<ClassExercise>();
    public DbSet<ExerciseEnrollment> ExerciseEnrollments => Set<ExerciseEnrollment>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<SessionTelemetry> SessionTelemetry => Set<SessionTelemetry>();
    public DbSet<SessionStage> SessionStages => Set<SessionStage>();
    public DbSet<SessionStepProgress> SessionStepProgress => Set<SessionStepProgress>();
    public DbSet<ViolationEvent> ViolationEvents => Set<ViolationEvent>();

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
