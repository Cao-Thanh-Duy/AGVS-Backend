using AGVS.BLL.Modules.Sessions;

namespace AGVS.API.Jobs;

/// <summary>
/// Job nền đóng ABORTED (0 điểm) các phiên IN_PROGRESS không có heartbeat quá 10 phút (BR-41, SRS 3.1.4). Chạy mỗi phút;
/// bản ghi tải lên sau (BR-32) vẫn thay được kết quả này. Lỗi một vòng chỉ ghi log, vòng sau chạy lại.
/// </summary>
public sealed class StaleSessionJob(IServiceScopeFactory scopes, ILogger<StaleSessionJob> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var closed = await scope.ServiceProvider.GetRequiredService<ISessionService>().AbortStaleSessionsAsync(stoppingToken);
                if (closed > 0) logger.LogInformation("Đã đóng {Count} phiên mất heartbeat quá 10 phút", closed);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Job đóng phiên mất heartbeat gặp lỗi");
            }
        }
    }
}
