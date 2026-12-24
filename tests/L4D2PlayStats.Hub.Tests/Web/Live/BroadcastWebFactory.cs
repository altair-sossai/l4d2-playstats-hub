using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Web.Live;

public class BroadcastWebFactory : HubWebFactory
{
    public RecordingHttpMessageHandler Google { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.ConfigureServices(services => services.AddHttpClient(WebConsts.YouTubeHttpClient).ConfigurePrimaryHttpMessageHandler(() => Google));
    }

    public HttpClient ProgramClient(string token)
    {
        var client = Client();

        client.DefaultRequestHeaders.TryAddWithoutValidation(WebConsts.AuthorizationHeader, token);

        return client;
    }
}
