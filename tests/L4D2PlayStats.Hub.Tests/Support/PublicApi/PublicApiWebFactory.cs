using Microsoft.AspNetCore.Hosting;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Support.PublicApi;

public class PublicApiWebFactory(int requestsPerMinute) : HubWebFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.UseSetting(WebConsts.PublicApiRequestsPerMinuteSetting, requestsPerMinute.ToString());
    }
}
