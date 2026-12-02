using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core;

[TestClass]
public class GameServerDescriptionTests
{
    [TestMethod]
    public async Task AServerKeepsItsDescriptionTrimmedWithItsLineBreaks()
    {
        using var hub = new TestHub();

        var credentials = await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().CreateAsync("Zone", "200.100.50.1:27015"));

        await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().SetDescriptionAsync(credentials.Server.Id, "  For those who play seriously.\r\nCounts for the ranking.  "));

        var server = await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().FindAsync(credentials.Server.Id));

        Assert.AreEqual("For those who play seriously.\nCounts for the ranking.", server!.Description);
    }

    [TestMethod]
    public async Task ABlankDescriptionIsRemoved()
    {
        using var hub = new TestHub();

        var credentials = await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().CreateAsync("Zone", "200.100.50.1:27015"));

        await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().SetDescriptionAsync(credentials.Server.Id, "Casual"));
        await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().SetDescriptionAsync(credentials.Server.Id, " \r\n "));

        var server = await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().FindAsync(credentials.Server.Id));
        var unknown = await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().SetDescriptionAsync(credentials.Server.Id + 100, "Casual"));

        Assert.IsNull(server!.Description);
        Assert.IsNull(unknown);
    }

    [TestMethod]
    public async Task ChangingTheDescriptionRefreshesTheCachedPages()
    {
        using var hub = new TestHub();

        var credentials = await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().CreateAsync("Zone", "200.100.50.1:27015"));
        var hubState = hub.Scope().ServiceProvider.GetRequiredService<HubState>();
        var before = hubState.DataVersion;

        await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().SetDescriptionAsync(credentials.Server.Id, "Casual"));

        Assert.IsTrue(hubState.DataVersion > before);
    }

    [TestMethod]
    public async Task ChangingTheOtherDetailsKeepsTheDescription()
    {
        using var hub = new TestHub();

        var credentials = await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().CreateAsync("Zone", "200.100.50.1:27015"));

        await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().SetDescriptionAsync(credentials.Server.Id, "Casual"));
        await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(credentials.Server.Id, "Zone 2", "200.100.50.2:27015", true));
        await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().SetAlternativeAddressAsync(credentials.Server.Id, "server.example.com"));

        var server = await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().FindAsync(credentials.Server.Id));

        Assert.AreEqual("Zone 2", server!.Name);
        Assert.AreEqual("Casual", server.Description);
    }
}
