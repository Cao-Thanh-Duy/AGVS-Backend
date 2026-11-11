using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

using AGVS.API.Auth;
using AGVS.API.Endpoints;
using AGVS.API.Jobs;
using AGVS.API.Middleware;
using AGVS.API.OpenApi;
using AGVS.BLL;
using AGVS.BLL.Common;
using AGVS.BLL.Modules.Seed;

using Scalar.AspNetCore;

using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration).Enrich.FromLogContext());

// --- Lớp dưới: BLL (tự đăng ký DAL) ---
builder.Services.AddBll(builder.Configuration);

// --- Hạ tầng HTTP ---
// Enum JSON dạng UPPER_SNAKE (TRAINING_MANAGER…) theo hợp đồng 0.3
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(
    new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper)));
builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddHostedService<StaleSessionJob>(); // BR-41: đóng phiên mất heartbeat > 10 phút
builder.Services.AddOpenApi(o => o.AddDocumentTransformer<BearerSecurityTransformer>());

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

// Chống dò mật khẩu: tối đa 10 lần đăng nhập / phút / địa chỉ IP
builder.Services.AddRateLimiter(o =>
{
    o.AddPolicy(AuthEndpoints.LoginRateLimit, ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
    o.OnRejected = (ctx, _) => new ValueTask(ExceptionMiddleware.WriteAsync(
        ctx.HttpContext,
        StatusCodes.Status429TooManyRequests,
        new ErrorResponse(ErrorCodes.RateLimited, "Thử quá nhiều lần, vui lòng đợi 1 phút", [])));
});

builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("Postgres")!, name: "postgres");

var app = builder.Build();

// --- Khởi tạo CSDL (Development: tự migrate + seed demo) ---
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await app.Services.InitializeDatabaseAsync();
}

// --- Pipeline ---
app.UseMiddleware<ExceptionMiddleware>();
app.UseSerilogRequestLogging();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi(); // /openapi/v1.json — Web/Launcher sinh type TS từ đây (npm run gen:api)
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference(o => o.WithTitle("AGVS API"));
}

var api = app.MapGroup("/api/v1");
app.MapHealthEndpoints(api);
api.MapAuthEndpoints();
api.MapMeEndpoints();
api.MapReleaseEndpoints();
api.MapUserEndpoints();
api.MapCatalogEndpoints();
api.MapSettingsEndpoints();
api.MapExerciseEndpoints();
api.MapAuditEndpoints();
api.MapClassEndpoints();
api.MapSessionEndpoints();
api.MapClientContentEndpoints();
api.MapResultEndpoints();

app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

await app.RunAsync();

/// <summary>Cho test tích hợp (WebApplicationFactory) truy cập được Program.</summary>
public partial class Program;
