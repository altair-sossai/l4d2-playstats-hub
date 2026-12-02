using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Web.Live;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.AntiCheat;

[TestClass]
public partial class AntiCheatServersApiTests
{
    private const string ServiceKey = "anti-cheat-service-key";
    private const string ListUrl = "/api/anti-cheat/servers";
    private const string ValidateUrl = "/api/anti-cheat/servers/validate";

    private const string Players = """
                                   {
                                     "survivors": [
                                       {"communityId":"76561198000000001","name":"Alice","isAdmin":false,"latency":0.05},
                                       {"communityId":null,"name":"Nick","isBot":true}
                                     ],
                                     "infecteds": [
                                       {"communityId":"76561198000000002","name":"Bob","isAdmin":false,"latency":0.15}
                                     ],
                                     "spectators": [
                                       {"communityId":"76561198000000003","name":"Carol","isAdmin":false}
                                     ]
                                   }
                                   """;

    [TestMethod]
    [DataRow(null)]
    [DataRow("Bearer wrong-key")]
    [DataRow(ServiceKey)]
    public async Task OnlyTheServiceKeyOfTheAntiCheatReachesTheEndpoints(string? authorization)
    {
        using var factory = await StartAsync();
        using var client = factory.Client();

        var credentials = await factory.CreateServerAsync();

        if (authorization != null)
            client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authorization);

        var list = await client.GetAsync(ListUrl);
        var validate = await client.PostAsJsonAsync(ValidateUrl, new { token = credentials.Token });

        Assert.AreEqual(HttpStatusCode.Unauthorized, list.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, validate.StatusCode);
    }

    [TestMethod]
    public async Task TheGameServerTokenDoesNotReachTheEndpoints()
    {
        using var factory = await StartAsync();

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);

        var list = await server.GetAsync(ListUrl);
        var validate = await server.PostAsJsonAsync(ValidateUrl, new { token = credentials.Token });

        Assert.AreEqual(HttpStatusCode.Unauthorized, list.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, validate.StatusCode);
    }

    [TestMethod]
    public async Task WithoutAGeneratedKeyNoKeyIsAccepted()
    {
        using var factory = new LiveWebFactory();

        await factory.SaveAsync(new ModuleSettings { AntiCheat = true, LiveServer = true });

        using var client = factory.Client();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ServiceKey);

        var list = await client.GetAsync(ListUrl);

        Assert.AreEqual(HttpStatusCode.Unauthorized, list.StatusCode);
    }

    [TestMethod]
    public async Task WhileTheAntiCheatModuleIsOffTheEndpointsAreNotFound()
    {
        using var factory = await StartAsync();

        await factory.SaveAsync(new ModuleSettings { AntiCheat = false, LiveServer = true });

        using var client = Service(factory);

        var list = await client.GetAsync(ListUrl);

        Assert.AreEqual(HttpStatusCode.NotFound, list.StatusCode);
    }

    [TestMethod]
    public async Task AValidTokenReturnsTheServer()
    {
        using var factory = await StartAsync();

        var credentials = await factory.CreateServerAsync();

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(credentials.Server.Id, "Test Server", "1.2.3.4:27016", true));

        using var client = Service(factory);

        var response = await client.PostAsJsonAsync(ValidateUrl, new { token = credentials.Token });
        var json = await response.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.IsTrue(response.Headers.CacheControl!.NoStore);
        Assert.AreEqual("""{"publicId":"test-server","name":"Test Server","address":"1.2.3.4:27016","enabled":true}""", json);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("unknown:key")]
    [DataRow("test-server:wrong")]
    public async Task AnUnknownTokenOrAWrongKeyIsNotFound(string? token)
    {
        using var factory = await StartAsync();

        var credentials = await factory.CreateServerAsync();
        using var client = Service(factory);

        var response = await client.PostAsJsonAsync(ValidateUrl, new { token });
        var status = factory.Services.GetRequiredService<IGameServerPresence>().GetStatus(credentials.Server);

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        Assert.IsTrue(response.Headers.CacheControl!.NoStore);
        Assert.IsNull(status.InvalidKeyAtUtc);
    }

    [TestMethod]
    public async Task ADisabledServerIsNotFound()
    {
        using var factory = await StartAsync();

        var credentials = await factory.CreateServerAsync();

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(credentials.Server.Id, "Test Server", null, false));

        using var client = Service(factory);

        var response = await client.PostAsJsonAsync(ValidateUrl, new { token = credentials.Token });
        var status = factory.Services.GetRequiredService<IGameServerPresence>().GetStatus(credentials.Server);

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        Assert.IsNull(status.InvalidKeyAtUtc);
    }

    [TestMethod]
    public async Task TheListHasTheLiveMatchOfEachEnabledServerWithoutTheBots()
    {
        using var factory = await StartAsync();

        var credentials = await factory.CreateServerAsync();
        var disabled = await factory.CreateServerAsync("Disabled Server");

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(credentials.Server.Id, "Test Server", "1.2.3.4:27015", true));
        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(disabled.Server.Id, "Disabled Server", null, false));

        using var server = factory.ServerClient(credentials);

        await server.PostAsJsonAsync("/api/servers/heartbeat", new { serverId = "test-server", hostname = "Zone #1", map = "c2m1_highway", maxPlayers = 30 });
        await server.PutAsync("/api/game-info/round", LiveWebFactory.Json("""{"isInReady":false,"isInPause":false,"inSecondHalfOfRound":false,"maxChapterProgressPoints":400,"tankPercent":0.5,"witchPercent":0.5}"""));
        await server.PutAsync("/api/game-info/players", LiveWebFactory.Json(Players));

        factory.PassTheDelay();

        using var client = Service(factory);

        var response = await client.GetAsync(ListUrl);
        var servers = await response.Content.ReadFromJsonAsync<JsonElement>();
        var first = servers[0];

        Assert.IsTrue(response.Headers.CacheControl!.NoStore);
        Assert.AreEqual(1, servers.GetArrayLength());
        Assert.AreEqual("test-server", first.GetProperty("publicId").GetString());
        Assert.AreEqual("Zone #1", first.GetProperty("name").GetString());
        Assert.AreEqual("1.2.3.4:27015", first.GetProperty("address").GetString());
        Assert.IsTrue(first.GetProperty("online").GetBoolean());
        Assert.AreEqual("c2m1_highway", first.GetProperty("map").GetString());
        Assert.AreEqual(30, first.GetProperty("maxPlayers").GetInt32());
        Assert.IsFalse(first.GetProperty("inReadyUp").GetBoolean());
        Assert.AreEqual(1, first.GetProperty("survivors").GetArrayLength());
        Assert.AreEqual("Alice", first.GetProperty("survivors")[0].GetProperty("name").GetString());
        Assert.AreEqual("Bob", first.GetProperty("infected")[0].GetProperty("name").GetString());
        Assert.AreEqual("Carol", first.GetProperty("spectators")[0].GetProperty("name").GetString());
    }

    [TestMethod]
    public async Task TheListHasTheDescriptionOfEachServerThatHasOne()
    {
        using var factory = await StartAsync();

        var credentials = await factory.CreateServerAsync();

        await factory.CreateServerAsync("Second");
        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetDescriptionAsync(credentials.Server.Id, "Casual, relaxed"));

        using var client = Service(factory);

        var servers = await client.GetFromJsonAsync<JsonElement>(ListUrl);
        var described = servers.EnumerateArray().Single(server => server.GetProperty("publicId").GetString() == "test-server");
        var plain = servers.EnumerateArray().Single(server => server.GetProperty("publicId").GetString() == "second");

        Assert.AreEqual("Casual, relaxed", described.GetProperty("description").GetString());
        Assert.AreEqual("Test Server", described.GetProperty("name").GetString());
        Assert.IsFalse(plain.TryGetProperty("description", out _));
    }

    [TestMethod]
    public async Task AServerThatNeverConnectedIsListedOfflineAndEmpty()
    {
        using var factory = await StartAsync();

        await factory.CreateServerAsync();

        using var client = Service(factory);

        var servers = await client.GetFromJsonAsync<JsonElement>(ListUrl);
        var first = servers[0];

        Assert.IsFalse(first.GetProperty("online").GetBoolean());
        Assert.IsFalse(first.TryGetProperty("address", out _));
        Assert.IsFalse(first.TryGetProperty("map", out _));
        Assert.IsTrue(first.GetProperty("inReadyUp").GetBoolean());
        Assert.AreEqual(0, first.GetProperty("survivors").GetArrayLength());
        Assert.AreEqual(0, first.GetProperty("infected").GetArrayLength());
        Assert.AreEqual(0, first.GetProperty("spectators").GetArrayLength());
    }

    [TestMethod]
    public async Task TheAdministratorGeneratesAKeyThatIsShownOnceAndStoredHashed()
    {
        using var factory = new LiveWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { AntiCheat = true, LiveServer = true });

        using var administrator = factory.Client(HubWebFactory.Administrator);

        var generated = await HubWebFactory.PostFormAsync(administrator, "/admin/anti-cheat", "/admin/anti-cheat/service-key", []);
        var shown = await administrator.GetAsync(generated.Headers.Location!.ToString());
        var page = await shown.Content.ReadAsStringAsync();
        var again = await administrator.GetAsync(generated.Headers.Location!.ToString());
        var pageAgain = await again.Content.ReadAsStringAsync();
        var key = ShownKey().Match(page).Groups[1].Value;
        var settings = await factory.RunAsync(services => services.GetRequiredService<ISettingsService>().GetAsync<AntiCheatSettings>());

        using var client = factory.Client();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);

        var list = await client.GetAsync(ListUrl);

        Assert.AreEqual(HttpStatusCode.Redirect, generated.StatusCode);
        Assert.AreEqual(64, key.Length);
        Assert.IsFalse(ShownKey().IsMatch(pageAgain));
        Assert.IsTrue(shown.Headers.CacheControl!.NoStore);
        Assert.AreEqual(SecretGenerator.Hash(key), settings.ServiceKeyHash);
        Assert.AreEqual(HttpStatusCode.OK, list.StatusCode);
    }

    private static async Task<LiveWebFactory> StartAsync()
    {
        var factory = new LiveWebFactory();

        await factory.SaveAsync(new ModuleSettings { AntiCheat = true, LiveServer = true });
        await factory.SaveAsync(new AntiCheatSettings { ServiceKeyHash = SecretGenerator.Hash(ServiceKey) });

        return factory;
    }

    private static HttpClient Service(HubWebFactory factory)
    {
        var client = factory.Client();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ServiceKey);

        return client;
    }

    [GeneratedRegex("<pre class=\"server-config\">([0-9a-f]{64})</pre>")]
    private static partial Regex ShownKey();
}
