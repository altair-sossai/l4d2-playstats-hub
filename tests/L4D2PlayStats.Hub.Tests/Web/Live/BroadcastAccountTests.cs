using System.Net;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Web.Live;

[TestClass]
public class BroadcastAccountTests
{
    private const long Broadcast = 76561198000000009;
    private const string AccountsApi = "/api/broadcast-accounts";

    [TestMethod]
    public async Task TheAdministratorSavesAndClearsTheBroadcastAccountOnItsTabOfTheServerPage()
    {
        using var factory = new LiveWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";
        var broadcastTab = $"{serverPage}?tab={WebConsts.ServerBroadcastTab}";

        using var administrator = factory.Client(HubWebFactory.Administrator);

        var saved = await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast", Account($" https://steamcommunity.com/profiles/{Broadcast} "));
        var afterSave = await FindAsync(factory, credentials.Server.Id);
        var page = await administrator.GetStringAsync(broadcastTab);

        await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast", Account(""));

        var afterClear = await FindAsync(factory, credentials.Server.Id);

        Assert.AreEqual(broadcastTab, saved.Headers.Location!.OriginalString);
        Assert.AreEqual(Broadcast, afterSave);
        Assert.Contains($"name=\"account\" value=\"{Broadcast}\"", page);
        Assert.IsNull(afterClear);
    }

    [TestMethod]
    public async Task ATextThatIsNotASteamAccountIsRefusedAsTheBroadcastAccount()
    {
        using var factory = new LiveWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetBroadcastAccountAsync(credentials.Server.Id, Broadcast));

        using var administrator = factory.Client(HubWebFactory.Administrator);

        var refused = await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast", Account("the broadcast"));
        var page = await administrator.GetStringAsync(refused.Headers.Location!.OriginalString);

        Assert.Contains(WebConsts.InvalidSteamIdMessage, page);
        Assert.AreEqual(Broadcast, await FindAsync(factory, credentials.Server.Id));
    }

    [TestMethod]
    public async Task SavingTheDetailsOfTheServerKeepsItsBroadcastAccount()
    {
        using var factory = new LiveWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetBroadcastAccountAsync(credentials.Server.Id, Broadcast));

        using var administrator = factory.Client(HubWebFactory.Administrator);

        var saved = await HubWebFactory.PostFormAsync(administrator, serverPage, serverPage, new Dictionary<string, string> { ["Name"] = "Renamed", ["Enabled"] = "true" });

        Assert.AreEqual($"{serverPage}?tab={WebConsts.ServerDetailsTab}", saved.Headers.Location!.OriginalString);
        Assert.AreEqual(Broadcast, await FindAsync(factory, credentials.Server.Id));
    }

    [TestMethod]
    public async Task EachGameServerReadsItsOwnBroadcastAccount()
    {
        using var factory = new LiveWebFactory();

        await factory.CompleteSetupAsync();

        var first = await factory.CreateServerAsync();
        var second = await factory.CreateServerAsync("Second");

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetBroadcastAccountAsync(first.Server.Id, Broadcast));

        using var firstServer = factory.ServerClient(first);
        using var secondServer = factory.ServerClient(second);
        using var anonymous = factory.Client();

        var withoutToken = await anonymous.GetAsync(AccountsApi);

        Assert.AreEqual($$"""{"accounts":["{{Broadcast}}"]}""", await firstServer.GetStringAsync(AccountsApi));
        Assert.AreEqual("""{"accounts":[]}""", await secondServer.GetStringAsync(AccountsApi));
        Assert.AreEqual(HttpStatusCode.Unauthorized, withoutToken.StatusCode);
    }

    private static Dictionary<string, string> Account(string account)
    {
        return new Dictionary<string, string>
        {
            ["account"] = account
        };
    }

    private static Task<long?> FindAsync(HubWebFactory factory, int id)
    {
        return factory.RunAsync(async services => (await services.GetRequiredService<IGameServerService>().FindAsync(id))?.BroadcastCommunityId);
    }
}
