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

using Microsoft.AspNetCore.HttpOverrides;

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

// Chống dò mật khẩu theo địa chỉ IP. Cả phòng học (20 – 40 máy) thường ra Internet chung một IP nên ngưỡng phải đủ
// cho cả lớp đăng nhập đầu giờ; dò mật khẩu một tài khoản đã bị chặn riêng bằng khoá 5 lần sai / 15 phút (BR-01).
// Đổi vé mở Unity có giới hạn riêng (vé ngẫu nhiên, dùng một lần, sống 60 giây) để không ăn chung lượt với đăng nhập.
var loginPerMinute = builder.Configuration.GetValue("RateLimit:LoginPerMinute", 60);
var ticketPerMinute = builder.Configuration.GetValue("RateLimit:TicketPerMinute", 120);
builder.Services.AddRateLimiter(o =>
{
    o.AddPolicy(AuthEndpoints.LoginRateLimit, ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = loginPerMinute, Window = TimeSpan.FromMinutes(1) }));
    o.AddPolicy(AuthEndpoints.TicketRateLimit, ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = ticketPerMinute, Window = TimeSpan.FromMinutes(1) }));
    o.OnRejected = (ctx, _) => new ValueTask(ExceptionMiddleware.WriteAsync(
        ctx.HttpContext,
        StatusCodes.Status429TooManyRequests,
        new ErrorResponse(ErrorCodes.RateLimited, "Thử quá nhiều lần, vui lòng đợi 1 phút", [])));
});

// Sau reverse proxy (VPS): lấy IP thật của người gọi từ X-Forwarded-For để rate limit đăng nhập tính theo từng người,
// không gộp cả nhóm vào IP của proxy. Chỉ tin proxy trong các dải ReverseProxy:KnownNetworks (mạng nội bộ docker).
var proxyNetworks = builder.Configuration.GetSection("ReverseProxy:KnownNetworks").Get<string[]>() ?? [];
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
    o.ForwardLimit = 1;
    o.KnownIPNetworks.Clear();
    o.KnownProxies.Clear();
    foreach (var cidr in proxyNetworks) o.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(cidr));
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
if (proxyNetworks.Length > 0) app.UseForwardedHeaders();
// Log request đứng NGOÀI ExceptionMiddleware: lỗi nghiệp vụ (400/401/404…) được ghi đúng mã đã trả,
// không thành "responded 500" kèm stack trace như khi đứng trong.
app.UseSerilogRequestLogging();
app.UseMiddleware<ExceptionMiddleware>();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<PasswordChangeGate>(); // BR-05: mật khẩu tạm chỉ được đổi mật khẩu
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
api.MapCourseEndpoints();
api.MapSessionEndpoints();
api.MapClientContentEndpoints();
api.MapResultEndpoints();
api.MapManualEndpoints();
api.MapVehicleAuthoringEndpoints();

app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

await app.RunAsync();

/// <summary>Cho test tích hợp (WebApplicationFactory) truy cập được Program.</summary>
public partial class Program;
