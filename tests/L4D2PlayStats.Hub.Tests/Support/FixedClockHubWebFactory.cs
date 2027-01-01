using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace L4D2PlayStats.Hub.Tests.Support;

// With the clock of the machine, a test that needs a match in the season of today fails on the day a season starts
public class FixedClockHubWebFactory : HubWebFactory
{
    public static readonly DateTime Now = new(2026, 11, 15, 12, 0, 0, DateTimeKind.Utc);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.ConfigureServices(services =>
        {
            var clock = new FakeClock
            {
                UtcNow = Now
            };

            services.RemoveAll<IClock>();
            services.AddSingleton<IClock>(clock);
        });
    }
}
