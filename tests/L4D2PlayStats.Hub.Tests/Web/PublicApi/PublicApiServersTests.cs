using System.Net;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Models.Events;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Web.Live;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;

namespace L4D2PlayStats.Hub.Tests.Web.PublicApi;

[TestClass]
public class PublicApiServersTests
{
    private const string Alice = "76561198000000001";

    [TestMethod]
    public async Task TheListHasTheServersTurnedOnWithoutTheirKeys()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client();

        var credentials = await StartAsync(factory);
        var off = await factory.CreateServerAsync("Off");

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(off.Server.Id, "Off", null, false));

        using var response = await client.GetAsync("/api/v1/servers");
        var body = await response.Content.ReadAsStringAsync();
        var servers = JsonDocument.Parse(body).RootElement;
        var server = servers[0];

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("public, max-age=5", response.Headers.CacheControl?.ToString());
        Assert.AreEqual(1, servers.GetArrayLength());
        CollectionAssert.AreEqual(Sorted("publicId", "name", "address", "connectUrl", "state", "map", "campaign", "configuration", "teamSize", "maxPlayers", "survivorScore", "infectedScore", "players"), Keys(server));
        Assert.AreEqual("test-server", server.GetProperty("publicId").GetString());
        Assert.AreEqual("Competitive #1", server.GetProperty("name").GetString());
        Assert.AreEqual("Online", server.GetProperty("state").GetString());
        Assert.AreEqual("Dark Carnival", server.GetProperty("campaign").GetString());
        Assert.AreEqual("steam://connect/203.0.113.10:27015", server.GetProperty("connectUrl").GetString());
        Assert.AreEqual(812, server.GetProperty("survivorScore").GetInt32());
        Assert.AreEqual(3, server.GetProperty("players").GetInt32());
        Assert.DoesNotContain(credentials.Key, body);
        Assert.DoesNotContain(credentials.Server.KeyHash, body);
        Assert.DoesNotContain("keyHash", body);
    }

    [TestMethod]
    public async Task TheSnapshotOfAServerHasWhatTheLivePageShows()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var live = await JsonAsync(client, "/api/v1/servers/test-server");
        var survivor = live.GetProperty("survivors")[0];
        var infected = live.GetProperty("infected")[0];

        CollectionAssert.AreEqual(Sorted("server", "round", "scoreboard", "survivors", "infected", "spectators"), Keys(live));
        CollectionAssert.AreEqual(Sorted("communityId", "steamId", "name", "avatarUrl", "profileUrl", "isBot", "isAdmin", "latency", "latencyType", "character", "isAlive", "permanentHealth", "temporaryHealth", "health", "maxHealth", "healthColor", "primaryWeapon", "progress"), Keys(survivor));
        Assert.AreEqual("Ellis", survivor.GetProperty("character").GetString());
        Assert.AreEqual("RifleAk47", survivor.GetProperty("primaryWeapon").GetString());
        Assert.AreEqual(Alice, survivor.GetProperty("communityId").GetString());
        Assert.AreEqual("Hunter", infected.GetProperty("type").GetString());
        Assert.IsFalse(infected.TryGetProperty("communityId", out _));
        Assert.AreEqual("Carol", live.GetProperty("spectators")[0].GetProperty("name").GetString());
        Assert.AreEqual(0.62m, live.GetProperty("round").GetProperty("tankPercent").GetDecimal());
        Assert.AreEqual(172, live.GetProperty("scoreboard").GetProperty("difference").GetInt32());
        Assert.AreEqual("Competitive #1", live.GetProperty("server").GetProperty("name").GetString());
    }

    [TestMethod]
    public async Task TheSnapshotOfAServerHasTheDelayOfItsBroadcastOnlyWhileItIsSet()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client();

        var credentials = await StartAsync(factory);

        var before = await JsonAsync(client, "/api/v1/servers/test-server");

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetBroadcastDelayAsync(credentials.Server.Id, 120));

        var live = await JsonAsync(client, "/api/v1/servers/test-server");
        var servers = await JsonAsync(client, "/api/v1/servers");
        var broadcast = live.GetProperty("broadcast");

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetBroadcastDelayAsync(credentials.Server.Id, null));

        var cleared = await JsonAsync(client, "/api/v1/servers/test-server");

        Assert.IsFalse(before.TryGetProperty("broadcast", out _));
        CollectionAssert.AreEqual(Sorted("delayInSeconds"), Keys(broadcast));
        Assert.AreEqual(120, broadcast.GetProperty("delayInSeconds").GetInt32());
        Assert.IsFalse(servers[0].TryGetProperty("broadcast", out _));
        Assert.IsFalse(cleared.TryGetProperty("broadcast", out _));
    }

    [TestMethod]
    public async Task TheFeedBringsOnlyTheNewItems()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var all = await JsonAsync(client, "/api/v1/servers/test-server/feed");
        var newer = await JsonAsync(client, "/api/v1/servers/test-server/feed?after=1");
        var none = await JsonAsync(client, "/api/v1/servers/test-server/feed?after=2");
        var invalid = await ProblemAsync(client, "/api/v1/servers/test-server/feed?after=-1", HttpStatusCode.BadRequest);
        var skeet = all[0];
        var message = all[1];

        Assert.AreEqual(2, all.GetArrayLength());
        CollectionAssert.AreEqual(Sorted("sequence", "at", "kind", "event"), Keys(skeet));
        Assert.AreEqual("Event", skeet.GetProperty("kind").GetString());
        Assert.AreEqual("Skeet", skeet.GetProperty("event").GetProperty("type").GetString());
        Assert.AreEqual("Shotgun", skeet.GetProperty("event").GetProperty("skeetType").GetString());
        Assert.EndsWith("Z", skeet.GetProperty("at").GetString()!);
        Assert.AreEqual("Message", message.GetProperty("kind").GetString());
        Assert.AreEqual("tank incoming", message.GetProperty("message").GetProperty("text").GetString());
        Assert.AreEqual("Survivor", message.GetProperty("message").GetProperty("team").GetString());
        Assert.AreEqual(1, newer.GetArrayLength());
        Assert.AreEqual(2, newer[0].GetProperty("sequence").GetInt64());
        Assert.AreEqual(0, none.GetArrayLength());
        Assert.IsTrue(invalid.GetProperty("errors").TryGetProperty("after", out _));
    }

    [TestMethod]
    public async Task AnUnknownOrDisabledServerIsNotFound()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client();

        var credentials = await StartAsync(factory);

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(credentials.Server.Id, "Test Server", null, false));

        await ProblemAsync(client, "/api/v1/servers/nothing", HttpStatusCode.NotFound);
        await ProblemAsync(client, "/api/v1/servers/test-server", HttpStatusCode.NotFound);
        await ProblemAsync(client, "/api/v1/servers/test-server/feed", HttpStatusCode.NotFound);
    }

    [TestMethod]
    public async Task TheServersAreNotFoundWhileTheLiveServersAreOff()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);
        await factory.SaveAsync(new ModuleSettings { LiveServer = false });

        await ProblemAsync(client, "/api/v1/servers", HttpStatusCode.NotFound);
        await ProblemAsync(client, "/api/v1/servers/test-server", HttpStatusCode.NotFound);
        await ProblemAsync(client, "/api/v1/servers/test-server/feed", HttpStatusCode.NotFound);
    }

    [TestMethod]
    public async Task ThePluginListOfServersKeepsItsShape()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var servers = await JsonAsync(client, "/api/servers");

        CollectionAssert.AreEqual(Sorted("publicId", "name", "address", "state", "map", "campaign", "configuration", "teamSize", "survivorScore", "infectedScore", "players"), Keys(servers[0]));
        Assert.AreEqual("Test Server", servers[0].GetProperty("name").GetString());
    }

    private static async Task<GameServerCredentials> StartAsync(LiveWebFactory factory)
    {
        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var server = credentials.Server;

        await factory.RunAsync(async services =>
        {
            var servers = services.GetRequiredService<IGameServerService>();
            var live = services.GetRequiredService<ILiveDataService>();

            await servers.UpdateAsync(server.Id, server.Name, "203.0.113.10:27015", true);
            await servers.SignalAsync((await servers.FindAsync(server.Id))!, new GameServerSignal { Hostname = "Competitive #1", Map = "c2m1_highway" });

            live.UpdateConfiguration(server, new LiveConfiguration { Name = "ZoneMod", TeamSize = 4 });
            live.UpdateRound(server, new LiveRound { TankPercent = 0.62m });
            live.UpdateScoreboard(server, new LiveScoreboard { SurvivorScore = 812, InfectedScore = 640 });
            live.UpdatePlayers(server, new PlayersCommand
            {
                Survivors = [new LiveSurvivor { CommunityId = Alice, Name = "Alice", IsPlayerAlive = true, PermanentHealth = 80, TemporaryHealth = 10, Character = SurvivorCharacter.Ellis, PrimaryWeapon = Weapon.RifleAk47, Latency = 0.05m, Progress = 0.42m }],
                Infecteds = [new LiveInfected { Name = "Hunter Bot", IsBot = true, Type = InfectedType.Hunter, IsPlayerAlive = true, Health = 250, MaxHealth = 250 }],
                Spectators = [new LivePlayer { CommunityId = "76561198000000003", Name = "Carol" }]
            });
            live.AddEvent(server, new SkeetEvent { Actor = new LivePlayer { CommunityId = Alice, Name = "Alice" }, Hunter = new LivePlayer { Name = "Hunter Bot", IsBot = true } });
            live.AddMessage(server, new ChatMessageCommand { CommunityId = Alice, Name = "Alice", Team = LiveTeam.Survivor, Public = true, Message = "tank incoming" });
        });

        factory.PassTheDelay();

        return credentials;
    }
}
