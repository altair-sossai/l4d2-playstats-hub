using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Web.Live;

public class BroadcastWebFactory : HubWebFactory
{
    public RecordingHttpMessageHandler Google { get; } = new();

    public FakeClock Clock { get; } = new();

    public LogCollector Logs { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.ConfigureServices(services =>
        {
            services.AddHttpClient(WebConsts.YouTubeHttpClient).ConfigurePrimaryHttpMessageHandler(() => Google);
            services.AddSingleton<IClock>(Clock);
            services.AddSingleton<ILoggerProvider>(Logs);
        });
    }
}
