using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.PublicApi;
using L4D2PlayStats.Hub.Tests.Web.Live;
using L4D2PlayStats.Hub.Web.Infrastructure.PublicApi;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;

namespace L4D2PlayStats.Hub.Tests.Web.PublicApi;

[TestClass]
public class PublicApiCachingTests
{
    private const long Cheater = 76561198000000011;
    private const long Griefer = 76561198000000012;
    private const string Origin = "https://stats.example.com";

    [TestMethod]
    public async Task AnAdministratorEditRefreshesTheCachedAnswers()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Ranking = true, Bans = true });
        await factory.RunAsync(services => services.BanAsync(Cheater, BanScopes.Servers, "Cheating", "Cheater"));

        var before = await JsonAsync(client, "/api/v1/bans");
        using var cached = await client.GetAsync("/api/v1/bans");

        await factory.RunAsync(services => services.BanAsync(Griefer, BanScopes.Servers, "Griefing", "Griefer"));

        using var refreshed = await client.GetAsync("/api/v1/bans");
        var after = JsonDocument.Parse(await refreshed.Content.ReadAsStringAsync()).RootElement;

        Assert.AreEqual(1, before.GetProperty("total").GetInt32());
        Assert.IsNotNull(cached.Headers.Age);
        Assert.IsNull(refreshed.Headers.Age);
        Assert.AreEqual(2, after.GetProperty("total").GetInt32());
    }

    [TestMethod]
    public async Task OnlySuccessfulAnswersAreCachedByTheBrowser()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        using var ok = await client.GetAsync("/api/v1/ranking");
        using var cachedOk = await client.GetAsync("/api/v1/ranking");
        using var invalid = await client.GetAsync("/api/v1/ranking?pageSize=0");
        using var missing = await client.GetAsync("/api/v1/matches/999999");
        using var unknown = await client.GetAsync("/api/v1/nothing-here");

        Assert.AreEqual("public, max-age=60", ok.Headers.CacheControl?.ToString());
        Assert.AreEqual("public, max-age=60", cachedOk.Headers.CacheControl?.ToString());
        Assert.AreEqual(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.IsTrue(invalid.Headers.CacheControl?.NoStore);
        Assert.IsFalse(invalid.Headers.CacheControl?.Public ?? false);
        Assert.AreEqual(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.IsTrue(missing.Headers.CacheControl?.NoStore);
        Assert.AreEqual(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.IsTrue(unknown.Headers.CacheControl?.NoStore);
    }

    [TestMethod]
    public async Task AnUnknownQueryParameterDoesNotSkipTheCache()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        using var first = await client.GetAsync("/api/v1/ranking");
        using var noise = await client.GetAsync("/api/v1/ranking?utm_source=newsletter&nonce=123");
        using var known = await client.GetAsync("/api/v1/ranking?pageSize=3");

        Assert.IsNull(first.Headers.Age);
        Assert.IsNotNull(noise.Headers.Age);
        Assert.IsNull(known.Headers.Age);
    }

    [TestMethod]
    public async Task AFailureIsAProblemWithoutDetailsAndKeepsCors()
    {
        using var factory = new FailingPublicApiWebFactory();
        using var client = factory.Client();

        await factory.CompleteSetupAsync();

        var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/campaigns");

        request.Headers.Add("Origin", Origin);

        using var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        var problem = JsonDocument.Parse(body).RootElement;

        Assert.AreEqual(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.AreEqual(ProblemContentType, response.Content.Headers.ContentType?.MediaType);
        Assert.AreEqual(500, problem.GetProperty("status").GetInt32());
        Assert.IsTrue(problem.TryGetProperty("traceId", out _));
        Assert.IsFalse(problem.TryGetProperty("detail", out _));
        Assert.DoesNotContain(FailingCampaignQuery.Secret, body);
        Assert.DoesNotContain("InvalidOperationException", body);
        Assert.AreEqual("*", response.Headers.GetValues("Access-Control-Allow-Origin").Single());
        Assert.IsTrue(response.Headers.CacheControl?.NoStore);
    }

    [TestMethod]
    public void IPv6ClientsShareTheLimitOfTheirNetwork()
    {
        var first = PublicApiClients.Partition(IPAddress.Parse("2001:db8:abcd:12:1111:2222:3333:4444"));
        var second = PublicApiClients.Partition(IPAddress.Parse("2001:db8:abcd:12:ffff:eeee:dddd:cccc"));
        var other = PublicApiClients.Partition(IPAddress.Parse("2001:db8:abcd:13::1"));

        Assert.AreEqual("2001:db8:abcd:12::/64", first);
        Assert.AreEqual(first, second);
        Assert.AreNotEqual(first, other);
        Assert.AreEqual("203.0.113.7", PublicApiClients.Partition(IPAddress.Parse("203.0.113.7")));
        Assert.AreEqual("203.0.113.7", PublicApiClients.Partition(IPAddress.Parse("::ffff:203.0.113.7")));
        Assert.AreEqual("unknown", PublicApiClients.Partition(null));
    }

    [TestMethod]
    public async Task TheLanguageIsReadInAnyLetterCase()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await factory.CompleteSetupAsync();

        var lower = await JsonAsync(client, "/api/v1/commands?culture=es");
        var upper = await JsonAsync(client, "/api/v1/commands?culture=ES");
        var mixed = await JsonAsync(client, "/api/v1/commands?culture=PT-br");
        var portuguese = await JsonAsync(client, "/api/v1/commands?culture=pt-BR");

        Assert.AreEqual(lower.GetRawText(), upper.GetRawText());
        Assert.AreEqual(portuguese.GetRawText(), mixed.GetRawText());
        await ProblemAsync(client, "/api/v1/commands?culture=FR", HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task TheServerBadgeOfTheLayoutIsCachedForAFewSecondsWithTheSameShape()
    {
        using var factory = new LiveWebFactory();
        using var visitor = factory.Client();
        using var signedIn = factory.Client(HubWebFactory.Player);

        await factory.CompleteSetupAsync();

        var credentials = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().CreateAsync("Badge Server", "200.100.50.1:27015"));
        using var server = factory.ServerClient(credentials);

        await server.PostAsJsonAsync("/api/servers/heartbeat", new { hostname = "Badge | Competitive", map = "c2m1_highway", maxPlayers = 8 });

        factory.PassTheDelay();

        using var first = await visitor.GetAsync("/api/server");
        using var second = await signedIn.GetAsync("/api/server");
        var badge = JsonDocument.Parse(await first.Content.ReadAsStringAsync()).RootElement;

        Assert.AreEqual(HttpStatusCode.OK, first.StatusCode);
        CollectionAssert.AreEqual(Sorted("publicId", "name", "address", "map", "players", "max_players", "servers"), Keys(badge));
        Assert.AreEqual("Badge | Competitive", badge.GetProperty("name").GetString());
        Assert.AreEqual(8, badge.GetProperty("max_players").GetInt32());
        Assert.IsNull(first.Headers.Age);
        Assert.IsNotNull(second.Headers.Age);
        Assert.AreEqual(await first.Content.ReadAsStringAsync(), await second.Content.ReadAsStringAsync());
    }
}
