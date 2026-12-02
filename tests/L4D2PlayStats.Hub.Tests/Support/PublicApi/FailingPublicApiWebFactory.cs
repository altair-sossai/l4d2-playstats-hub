using L4D2PlayStats.Hub.Core.Modules.Campaigns.Queries.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace L4D2PlayStats.Hub.Tests.Support.PublicApi;

public class FailingPublicApiWebFactory : HubWebFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ICampaignQuery>();
            services.AddScoped<ICampaignQuery, FailingCampaignQuery>();
        });
    }
}
