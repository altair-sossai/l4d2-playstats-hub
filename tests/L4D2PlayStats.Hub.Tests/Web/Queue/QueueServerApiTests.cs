using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;

namespace L4D2PlayStats.Hub.Tests.Web.Queue;

[TestClass]
public class QueueServerApiTests
{
    private const string P1 = "76561198100002001";
    private const string P2 = "76561198100002002";
    private const string P3 = "76561198100002003";
    private const string P4 = "76561198100002004";
    private const string P5 = "76561198100002005";

    [TestMethod]
    public async Task TheServerSendsTheEventsOfTheQueueAndGetsItsPlayersBack()
    {
        using var factory = await CreateAsync(true);

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);

        await JsonAsync(await server.PostAsJsonAsync("/api/queue/connections", new { player = P1, timeout = 300 }));
        await JsonAsync(await server.PostAsJsonAsync("/api/queue/connections", new { player = "STEAM_1:0:69868137", timeout = 300 }));
        await JsonAsync(await server.PutAsJsonAsync("/api/queue/players", new { players = new[] { P1, P2, P3, P4, P5 }, timeout = 300 }));

        var teams = await JsonAsync(await server.PutAsJsonAsync("/api/queue/teams", new { teamA = new[] { P1, P2 }, teamB = new[] { P3, P4 } }));
        var winner = await JsonAsync(await server.PutAsJsonAsync("/api/queue/winner", new { winningTeam = 1 }));
        var away = await JsonAsync(await server.PostAsJsonAsync("/api/queue/disconnections", new { player = P5, timeout = 120 }));
        var reorganized = await JsonAsync(await server.PostAsJsonAsync("/api/queue/reorganize", new { winners = new[] { P4, P3 }, losers = new[] { P2, P1 }, timeout = 300 }));
        var state = await JsonAsync(await server.GetAsync("/api/queue"));

        CollectionAssert.AreEqual(new[] { P1, P2 }, Strings(teams.GetProperty("teamA")));
        CollectionAssert.AreEqual(new[] { P3, P4 }, Strings(teams.GetProperty("teamB")));
        Assert.AreEqual(-1, teams.GetProperty("winningTeam").GetInt32());
        Assert.AreEqual(1, winner.GetProperty("winningTeam").GetInt32());
        Assert.AreEqual(120, Players(away).Single(p => p.Id == P5).ExpiresIn);
        CollectionAssert.AreEqual(new[] { P4, P3, P5, P2, P1 }, Players(reorganized).Select(p => p.Id).ToArray());
        Assert.AreEqual(-1, reorganized.GetProperty("winningTeam").GetInt32());
        Assert.AreEqual(0, reorganized.GetProperty("teamA").GetArrayLength());
        Assert.AreEqual(reorganized.ToString(), state.ToString());
    }

    [TestMethod]
    public async Task TwoServersShareTheQueueAndEachGetsOnlyItsPlayers()
    {
        using var factory = await CreateAsync(true);

        using var first = factory.ServerClient(await factory.CreateServerAsync("Zone #1"));
        using var second = factory.ServerClient(await factory.CreateServerAsync("Zone #2"));

        await JsonAsync(await first.PostAsJsonAsync("/api/queue/connections", new { player = P1 }));
        await JsonAsync(await second.PostAsJsonAsync("/api/queue/connections", new { player = P2 }));
        await JsonAsync(await first.PostAsJsonAsync("/api/queue/connections", new { player = P3 }));
        await JsonAsync(await second.PostAsJsonAsync("/api/queue/connections", new { player = P1 }));
        await JsonAsync(await first.PostAsJsonAsync("/api/queue/disconnections", new { player = P1 }));

        var onFirst = await JsonAsync(await first.GetAsync("/api/queue"));
        var onSecond = await JsonAsync(await second.GetAsync("/api/queue"));

        CollectionAssert.AreEqual(new[] { P3 }, Players(onFirst).Select(p => p.Id).ToArray());
        CollectionAssert.AreEqual(new[] { P1, P2 }, Players(onSecond).Select(p => p.Id).ToArray());
        Assert.IsTrue(Players(onSecond).All(p => p.ExpiresIn == 0));
    }

    [TestMethod]
    public async Task AnInvalidPlayerIsRefused()
    {
        using var factory = await CreateAsync(true);

        using var server = factory.ServerClient(await factory.CreateServerAsync());

        var connection = await server.PostAsJsonAsync("/api/queue/connections", new { player = "BOT" });
        var disconnection = await server.PostAsJsonAsync("/api/queue/disconnections", new { });
        var players = await server.PutAsJsonAsync("/api/queue/players", new { players = new[] { P1, "x" } });
        var teams = await server.PutAsJsonAsync("/api/queue/teams", new { teamA = new[] { "1" }, teamB = Array.Empty<string>() });
        var reorganize = await server.PostAsJsonAsync("/api/queue/reorganize", new { winners = new[] { P1 }, losers = new[] { "STEAM_X" } });

        Assert.AreEqual(HttpStatusCode.BadRequest, connection.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, disconnection.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, players.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, teams.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, reorganize.StatusCode);
        Assert.AreEqual(0, Players(await JsonAsync(await server.GetAsync("/api/queue"))).Count);
    }

    [TestMethod]
    public async Task TheQueueNeedsTheModuleAndTheTokenOfAGameServer()
    {
        using var factory = await CreateAsync(false);

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);
        using var anonymous = factory.Client();

        var disabled = await server.GetAsync("/api/queue");
        var disabledConnection = await server.PostAsJsonAsync("/api/queue/connections", new { player = P1 });

        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, Queue = true });

        var withoutToken = await anonymous.GetAsync("/api/queue");
        var enabled = await server.GetAsync("/api/queue");

        Assert.AreEqual(HttpStatusCode.NotFound, disabled.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, disabledConnection.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, withoutToken.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, enabled.StatusCode);
    }

    private static List<(string Id, int ExpiresIn)> Players(JsonElement state)
    {
        return state.GetProperty("players").EnumerateArray().Select(p => (p.GetProperty("communityId").GetString()!, p.GetProperty("expiresIn").GetInt32())).ToList();
    }

    private static string[] Strings(JsonElement array)
    {
        return array.EnumerateArray().Select(e => e.GetString()!).ToArray();
    }

    private static async Task<HubWebFactory> CreateAsync(bool enabled)
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, Queue = enabled });

        return factory;
    }

    private static async Task<JsonElement> JsonAsync(HttpResponseMessage response)
    {
        Assert.IsTrue(response.IsSuccessStatusCode, $"{response.RequestMessage?.RequestUri} answered {response.StatusCode}: {await response.Content.ReadAsStringAsync()}");

        return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
    }
}
