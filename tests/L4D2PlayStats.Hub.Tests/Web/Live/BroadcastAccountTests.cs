using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Web.Live;

[TestClass]
public class BroadcastAccountTests
{
    private const long Broadcast = 76561198000000009;
    private const long Carol = 76561198000000003;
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
    public async Task TheAdministratorSavesAndClearsTheDelayOfTheBroadcastOnItsTabOfTheServerPage()
    {
        using var factory = new LiveWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";
        var broadcastTab = $"{serverPage}?tab={WebConsts.ServerBroadcastTab}";

        using var administrator = factory.Client(HubWebFactory.Administrator);

        var saved = await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast", Form("", "60"));
        var afterSave = await FindDelayAsync(factory, credentials.Server.Id);
        var page = await administrator.GetStringAsync(broadcastTab);

        await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast", Form("", ""));

        var afterClear = await FindDelayAsync(factory, credentials.Server.Id);

        Assert.AreEqual(broadcastTab, saved.Headers.Location!.OriginalString);
        Assert.AreEqual(60, afterSave);
        Assert.Contains("name=\"delayInSeconds\" type=\"number\" min=\"60\" max=\"900\" value=\"60\"", page);
        Assert.IsNull(afterClear);
    }

    [TestMethod]
    [DataRow("59", WebConsts.ServerBroadcastDelayInvalidMessage)]
    [DataRow("901", WebConsts.ServerBroadcastDelayInvalidMessage)]
    [DataRow("a minute", WebConsts.ServerBroadcastValueInvalidMessage)]
    public async Task ADelayOfTheBroadcastOutsideItsLimitsIsRefusedAndNothingIsSaved(string delay, string message)
    {
        using var factory = new LiveWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";

        await factory.RunAsync(async services =>
        {
            var servers = services.GetRequiredService<IGameServerService>();

            await servers.SetBroadcastAccountAsync(credentials.Server.Id, Broadcast);
            await servers.SetBroadcastOptionsAsync(credentials.Server.Id, Delay(120));
        });

        using var administrator = factory.Client(HubWebFactory.Administrator);

        var refused = await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast", Form($"{Carol}", delay));
        var page = await administrator.GetStringAsync(refused.Headers.Location!.OriginalString);

        Assert.Contains(message, page);
        Assert.AreEqual(120, await FindDelayAsync(factory, credentials.Server.Id));
        Assert.AreEqual(Broadcast, await FindAsync(factory, credentials.Server.Id));
    }

    [TestMethod]
    public async Task TheAccountAndTheDelayOfTheBroadcastAreSavedByTheSameButton()
    {
        using var factory = new LiveWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";

        using var administrator = factory.Client(HubWebFactory.Administrator);

        await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast", Form($"{Broadcast}", "900"));

        var accountAfterSave = await FindAsync(factory, credentials.Server.Id);
        var delayAfterSave = await FindDelayAsync(factory, credentials.Server.Id);
        var refused = await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast", Form("the broadcast", "60"));
        var page = await administrator.GetStringAsync(refused.Headers.Location!.OriginalString);

        Assert.AreEqual(Broadcast, accountAfterSave);
        Assert.AreEqual(900, delayAfterSave);
        Assert.Contains(WebConsts.InvalidSteamIdMessage, page);
        Assert.AreEqual(Broadcast, await FindAsync(factory, credentials.Server.Id));
        Assert.AreEqual(900, await FindDelayAsync(factory, credentials.Server.Id));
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

    [TestMethod]
    public async Task TheBroadcastAccountIsLeftOutOfTheSpectatorsOfItsServer()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetBroadcastAccountAsync(credentials.Server.Id, Broadcast));

        using var server = factory.ServerClient(credentials);

        await server.PutAsync("/api/game-info/players", LiveWebFactory.Json($$"""{"survivors":[],"infecteds":[],"spectators":[{"communityId":"{{Broadcast}}","name":"Broadcast"},{"communityId":"{{Carol}}","name":"Carol"}]}"""));

        factory.PassTheDelay();

        var live = await client.GetFromJsonAsync<JsonElement>("/api/v1/servers/test-server");
        var spectators = live.GetProperty("spectators").EnumerateArray().Select(spectator => spectator.GetProperty("name").GetString()).ToList();

        CollectionAssert.AreEqual(new[] { "Carol" }, spectators);
    }

    private static Dictionary<string, string> Account(string account)
    {
        return new Dictionary<string, string>
        {
            ["account"] = account
        };
    }

    private static Dictionary<string, string> Form(string account, string delayInSeconds)
    {
        return new Dictionary<string, string>
        {
            ["account"] = account,
            ["delayInSeconds"] = delayInSeconds
        };
    }

    private static ServerBroadcastOptions Delay(int delayInSeconds)
    {
        return new ServerBroadcastOptions
        {
            Enabled = false,
            Title = null,
            Privacy = BroadcastPrivacy.Public,
            MinimumPlayers = null,
            StartAfterSeconds = null,
            StopAfterSeconds = null,
            DelayInSeconds = delayInSeconds,
            VideoQuality = null,
            FramesPerSecond = null,
            VideoBitrateInKbps = null
        };
    }

    private static Task<long?> FindAsync(HubWebFactory factory, int id)
    {
        return factory.RunAsync(async services => (await services.GetRequiredService<IGameServerService>().FindAsync(id))?.BroadcastCommunityId);
    }

    private static async Task<int?> FindDelayAsync(HubWebFactory factory, int id)
    {
        var server = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().FindAsync(id));

        return server?.BroadcastDelayInSeconds;
    }
}
