using L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;

namespace L4D2PlayStats.Hub.Web.Infrastructure.BackgroundServices;

public class ClipBackgroundService(IServiceProvider serviceProvider, ILogger<ClipBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(AppConsts.ClipPrepareIntervalInSeconds));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = serviceProvider.CreateScope();

                var clipService = scope.ServiceProvider.GetRequiredService<IClipService>();
                var prepared = await clipService.PrepareAsync(stoppingToken);

                if (prepared > 0)
                    logger.LogInformation("Prepared {Clips} clips", prepared);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Could not prepare the clips");
            }
        }
    }
}
