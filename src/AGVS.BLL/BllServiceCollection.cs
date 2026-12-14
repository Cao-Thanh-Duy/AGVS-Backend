using AGVS.BLL.Common;
using AGVS.BLL.Modules.Audit;
using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Catalog;
using AGVS.BLL.Modules.Classes;
using AGVS.BLL.Modules.Client;
using AGVS.BLL.Modules.Courses;
using AGVS.BLL.Modules.Exercises;
using AGVS.BLL.Modules.Manuals;
using AGVS.BLL.Modules.Releases;
using AGVS.BLL.Modules.Results;
using AGVS.BLL.Modules.Seed;
using AGVS.BLL.Modules.Sessions;
using AGVS.BLL.Modules.Settings;
using AGVS.BLL.Modules.Users;
using AGVS.BLL.Modules.Vehicles;
using AGVS.DAL;

using FluentValidation;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AGVS.BLL;

public static class BllServiceCollection
{
    /// <summary>Đăng ký toàn bộ BLL (và DAL bên dưới). API chỉ gọi hàm này.</summary>
    public static IServiceCollection AddBll(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDal(configuration);

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.Section))
            .Validate(o => o.SigningKey.Length >= 32, "Jwt:SigningKey phải dài ít nhất 32 ký tự")
            .ValidateOnStart();
        services.Configure<SeedOptions>(configuration.GetSection(SeedOptions.Section));
        services.Configure<BootstrapOptions>(configuration.GetSection(BootstrapOptions.Section));
        services.Configure<ReleaseStorageOptions>(configuration.GetSection(ReleaseStorageOptions.Section));
        services.AddSingleton<IReleaseStorage, LocalReleaseStorage>();
        services.Configure<ManualStorageOptions>(configuration.GetSection(ManualStorageOptions.Section));
        services.AddSingleton<IManualStorage, LocalManualStorage>();
        services.Configure<VehicleModelOptions>(configuration.GetSection(VehicleModelOptions.Section));
        services.AddSingleton<IVehicleModelStorage, LocalVehicleModelStorage>();

        services.AddSingleton(TimeProvider.System);
        // Duy 09/12: đẩy thông báo đổi nội dung cho Unity đang mở (SSE /client/events)
        services.AddSingleton<AGVS.BLL.Modules.Client.IContentChangeNotifier, AGVS.BLL.Modules.Client.ContentChangeNotifier>();
        ValidationLanguage.Apply(); // thông báo lỗi kiểm tra dữ liệu tiếng Việt (Duy 09/12)
        services.AddValidatorsFromAssembly(typeof(BllServiceCollection).Assembly, includeInternalTypes: true);

        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IReleaseService, ReleaseService>();
        services.AddMemoryCache();
        services.AddScoped<IAuditTrail, AuditTrail>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IUserImportService, UserImportService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IVehicleAuthoringService, VehicleAuthoringService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<IExerciseService, ExerciseService>();
        services.AddSingleton<IClassCodeGenerator, RandomClassCodeGenerator>();
        services.AddScoped<IClassService, ClassService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IAssignmentService, AssignmentService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IClientContentService, ClientContentService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IResultService, ResultService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IManualService, ManualService>();
        services.AddScoped<DevSeedService>();
        services.AddScoped<DemoDataService>();
        services.AddScoped<BootstrapAdminService>();
        services.AddScoped<ContentSeedService>();
        services.AddScoped<IScenarioPenaltyService, ScenarioPenaltyService>();
        services.AddScoped<VehicleComponentSeedService>();
        return services;
    }
}
