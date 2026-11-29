using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;

namespace L4D2PlayStats.Hub.Web.Infrastructure.BackgroundServices;

public class BanReportBackgroundService(IServiceProvider serviceProvider, ILogger<BanReportBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(AppConsts.BanReportRefreshIntervalInSeconds));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = serviceProvider.CreateScope();

                var closed = await scope.ServiceProvider.GetRequiredService<IBanReportService>().RefreshAsync(stoppingToken);

                if (closed > 0)
                    logger.LogInformation("Closed {Reports} ban requests", closed);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Could not refresh the ban requests");
            }
        }
    }
}
