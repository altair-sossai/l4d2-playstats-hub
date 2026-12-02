using System.Net;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;

namespace L4D2PlayStats.Hub.Tests.Web.PublicApi;

[TestClass]
public class PublicApiMatchesTests
{
    private const long Stranger = 76561198000000999;

    [TestMethod]
    public async Task TheMatchesComeNewestFirstWithTheServerTheScoreAndTheTeams()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartWithTwoServersAsync(factory);

        var page = await JsonAsync(client, "/api/v1/matches");
        var match = page.GetProperty("items")[0];
        var team = match.GetProperty("teams")[0];

        CollectionAssert.AreEqual(Sorted("items", "page", "pageSize", "total", "totalPages"), Keys(page));
        Assert.AreEqual(2, page.GetProperty("total").GetInt32());
        Assert.AreEqual(25, page.GetProperty("pageSize").GetInt32());
        CollectionAssert.AreEqual(Sorted("id", "server", "seasonId", "campaign", "configurationName", "competitive", "teamSize", "mapCount", "startedAt", "endedAt", "lastMapAt", "teams", "winner", "url"), Keys(match));
        CollectionAssert.AreEqual(Sorted("publicId", "name"), Keys(match.GetProperty("server")));
        Assert.AreEqual("Beta Arena", match.GetProperty("server").GetProperty("name").GetString());
        Assert.AreEqual("beta-arena", match.GetProperty("server").GetProperty("publicId").GetString());
        CollectionAssert.AreEqual(Sorted("code", "score", "players"), Keys(team));
        Assert.AreEqual("A", team.GetProperty("code").GetString());
        Assert.AreEqual(600, team.GetProperty("score").GetInt32());
        Assert.AreEqual(4, team.GetProperty("players").GetArrayLength());
        CollectionAssert.AreEqual(Sorted("communityId", "steamId", "name", "avatarUrl", "profileUrl"), Keys(team.GetProperty("players")[0]));
        Assert.AreEqual("A", match.GetProperty("winner").GetString());
        Assert.AreEqual("Dark Carnival", match.GetProperty("campaign").GetString());
        Assert.AreEqual(2, match.GetProperty("mapCount").GetInt32());
        Assert.EndsWith("Z", match.GetProperty("startedAt").GetString()!);
        Assert.EndsWith("Z", match.GetProperty("lastMapAt").GetString()!);
        Assert.AreEqual($"/matches/{match.GetProperty("id").GetInt32()}", match.GetProperty("url").GetString());
        Assert.IsGreaterThan(page.GetProperty("items")[1].GetProperty("lastMapAt").GetDateTime(), match.GetProperty("lastMapAt").GetDateTime());
    }

    [TestMethod]
    public async Task TheMatchesAreFilteredByServerPlayerSeasonAndYear()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartWithTwoServersAsync(factory);

        var season = await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Matches.Select(match => match.SeasonId).FirstAsync());
        var year = DateTime.UtcNow.Year;

        Assert.AreEqual(1, await TotalAsync(client, "/api/v1/matches?server=beta-arena"));
        Assert.AreEqual(0, await TotalAsync(client, "/api/v1/matches?server=nowhere"));
        Assert.AreEqual(2, await TotalAsync(client, $"/api/v1/matches?player={StatisticsBuilder.PlayerA1}"));
        Assert.AreEqual(0, await TotalAsync(client, $"/api/v1/matches?player={Stranger}"));
        Assert.AreEqual(2, await TotalAsync(client, $"/api/v1/matches?season={season}"));
        Assert.AreEqual(0, await TotalAsync(client, $"/api/v1/matches?season={season + 1000}"));
        Assert.AreEqual(2, await TotalAsync(client, $"/api/v1/matches?year={year}"));
        Assert.AreEqual(0, await TotalAsync(client, $"/api/v1/matches?year={year - 10}"));
        Assert.AreEqual(1, await TotalAsync(client, $"/api/v1/matches?server=test-server&player={StatisticsBuilder.PlayerA1}&season={season}"));

        var second = await JsonAsync(client, "/api/v1/matches?pageSize=1&page=2");

        Assert.AreEqual("test-server", second.GetProperty("items")[0].GetProperty("server").GetProperty("publicId").GetString());
        Assert.AreEqual(2, second.GetProperty("totalPages").GetInt32());
        Assert.AreEqual(0, (await JsonAsync(client, "/api/v1/matches?page=3&pageSize=1")).GetProperty("items").GetArrayLength());
    }

    [TestMethod]
    public async Task InvalidFiltersAreABadRequestWithTheProblem()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var both = await ProblemAsync(client, "/api/v1/matches?season=1&year=2026", HttpStatusCode.BadRequest);
        var player = await ProblemAsync(client, "/api/v1/matches?player=123", HttpStatusCode.BadRequest);
        var year = await ProblemAsync(client, "/api/v1/matches?year=0", HttpStatusCode.BadRequest);
        var server = await ProblemAsync(client, $"/api/v1/matches?server={new string('x', 41)}", HttpStatusCode.BadRequest);
        var size = await ProblemAsync(client, "/api/v1/matches?pageSize=101", HttpStatusCode.BadRequest);
        var text = await ProblemAsync(client, "/api/v1/matches?season=first", HttpStatusCode.BadRequest);

        Assert.AreEqual("Use only one of season and year.", both.GetProperty("errors").GetProperty("year")[0].GetString());
        Assert.AreEqual("player must be a SteamID64, such as 76561198000000001.", player.GetProperty("errors").GetProperty("player")[0].GetString());
        Assert.AreEqual("year must be a calendar year, such as 2026.", year.GetProperty("errors").GetProperty("year")[0].GetString());
        Assert.AreEqual("server must have at most 40 characters.", server.GetProperty("errors").GetProperty("server")[0].GetString());
        Assert.IsTrue(size.GetProperty("errors").TryGetProperty("pageSize", out _));
        Assert.IsTrue(text.GetProperty("errors").TryGetProperty("season", out _));
    }

    [TestMethod]
    public async Task TheDetailsHaveBothTeamsWithTheStatisticsOfEachPlayerAndTheMaps()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var id = await MatchIdAsync(factory);
        var details = await JsonAsync(client, $"/api/v1/matches/{id}");
        var team = details.GetProperty("teams")[0];
        var player = team.GetProperty("players")[0];
        var map = details.GetProperty("maps")[1];

        CollectionAssert.AreEqual(Sorted("id", "server", "seasonId", "campaign", "configurationName", "competitive", "teamSize", "mapCount", "startedAt", "endedAt", "lastMapAt", "winner", "teams", "maps", "url"), Keys(details));
        CollectionAssert.AreEqual(Sorted("code", "score", "players", "totals"), Keys(team));
        CollectionAssert.AreEqual(Sorted("player", "statistics"), Keys(player));
        CollectionAssert.AreEqual(Sorted("mvpSiDamage", "mvpCommon", "lvpFfGiven", "tankWipes", "died", "incaps", "dmgTaken", "common", "siKilled", "siDamage", "tankDamage", "witchDamage", "rockEats", "skeets", "skeetsMelee", "levels", "crowns", "ffGiven", "dmgTotal", "dmgTank", "dmgSpit", "hunterDpDmg"), Keys(player.GetProperty("statistics")));
        Assert.AreEqual(team.GetProperty("players").EnumerateArray().Sum(item => item.GetProperty("statistics").GetProperty("siDamage").GetInt32()), team.GetProperty("totals").GetProperty("siDamage").GetInt32());
        Assert.AreEqual(2, details.GetProperty("maps").GetArrayLength());
        CollectionAssert.AreEqual(Sorted("fileId", "number", "mapName", "startedAt", "endedAt", "teamAScore", "teamBScore", "url"), Keys(map));
        Assert.AreEqual(2, map.GetProperty("number").GetInt32());
        Assert.AreEqual("c2m2_fairgrounds", map.GetProperty("mapName").GetString());
        Assert.AreEqual(600, map.GetProperty("teamAScore").GetInt32());
        Assert.AreEqual($"/matches/{id}/statistics/{map.GetProperty("fileId").GetInt32()}", map.GetProperty("url").GetString());
    }

    [TestMethod]
    public async Task AMapHasBothHalvesWithEverySurvivorAndInfectedAndTheConnectedPlayers()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var id = await MatchIdAsync(factory);
        var fileId = (await JsonAsync(client, $"/api/v1/matches/{id}")).GetProperty("maps")[0].GetProperty("fileId").GetInt32();
        var map = await JsonAsync(client, $"/api/v1/matches/{id}/maps/{fileId}");
        var half = map.GetProperty("halves")[0];
        var survivor = half.GetProperty("survivors")[0];
        var infected = half.GetProperty("infected")[0];

        CollectionAssert.AreEqual(Sorted("matchId", "fileId", "number", "mapName", "startedAt", "endedAt", "teamAScore", "teamBScore", "halves", "connectedPlayers", "url"), Keys(map));
        Assert.AreEqual(1, map.GetProperty("number").GetInt32());
        Assert.AreEqual("c2m1_highway", map.GetProperty("mapName").GetString());
        Assert.AreEqual(2, map.GetProperty("halves").GetArrayLength());
        Assert.AreEqual(1, half.GetProperty("number").GetInt32());
        Assert.IsTrue(half.TryGetProperty("survivorTeam", out _));
        Assert.AreEqual(half.GetProperty("mvpSiDamage").GetString(), survivor.GetProperty("player").GetProperty("communityId").GetString());
        Assert.IsTrue(survivor.TryGetProperty("shotsShotgun", out _));
        Assert.IsTrue(survivor.TryGetProperty("avgClearTime", out _));
        Assert.AreEqual(72, Keys(survivor).Count);
        Assert.AreEqual(24, Keys(infected).Count);
        Assert.IsTrue(infected.TryGetProperty("hunterDPs", out _));
        Assert.IsTrue(map.GetProperty("connectedPlayers").GetArrayLength() >= 8);
        Assert.AreEqual($"/matches/{id}/statistics/{fileId}", map.GetProperty("url").GetString());
    }

    [TestMethod]
    public async Task AnUnknownMatchOrMapIsNotFoundAndATextIdIsABadRequest()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var id = await MatchIdAsync(factory);
        var match = await ProblemAsync(client, $"/api/v1/matches/{id + 1000}", HttpStatusCode.NotFound);
        var map = await ProblemAsync(client, $"/api/v1/matches/{id}/maps/999999", HttpStatusCode.NotFound);
        var text = await ProblemAsync(client, "/api/v1/matches/first", HttpStatusCode.BadRequest);
        var textMap = await ProblemAsync(client, $"/api/v1/matches/{id}/maps/first", HttpStatusCode.BadRequest);

        Assert.AreEqual("The match does not exist.", match.GetProperty("detail").GetString());
        Assert.AreEqual("The match does not exist or the statistics file is not one of its maps.", map.GetProperty("detail").GetString());
        Assert.IsTrue(text.GetProperty("errors").TryGetProperty("id", out _));
        Assert.IsTrue(textMap.GetProperty("errors").TryGetProperty("fileId", out _));
    }

    [TestMethod]
    public async Task AnAdministratorReadsTheSameAnswerAsAVisitor()
    {
        using var factory = new HubWebFactory();
        using var visitor = factory.Client();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await StartAsync(factory);

        var id = await MatchIdAsync(factory);
        var fileId = (await JsonAsync(visitor, $"/api/v1/matches/{id}")).GetProperty("maps")[0].GetProperty("fileId").GetInt32();

        foreach (var url in new[] { "/api/v1/matches", $"/api/v1/matches/{id}", $"/api/v1/matches/{id}/maps/{fileId}" })
        {
            var asVisitor = await FreshJsonAsync(factory, visitor, url);
            var asAdministrator = await FreshJsonAsync(factory, administrator, url);

            Assert.AreEqual(asVisitor.GetRawText(), asAdministrator.GetRawText(), url);
            Assert.DoesNotContain("gameServerId", asVisitor.GetRawText(), url);
            Assert.DoesNotContain("keyHash", asVisitor.GetRawText(), url);
        }
    }

    [TestMethod]
    public async Task WithTheRankingOffTheMatchesAreNotFound()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var id = await MatchIdAsync(factory);
        var fileId = (await JsonAsync(client, $"/api/v1/matches/{id}")).GetProperty("maps")[0].GetProperty("fileId").GetInt32();

        await factory.SaveAsync(new ModuleSettings { Ranking = false });

        foreach (var url in new[] { "/api/v1/matches", $"/api/v1/matches/{id}", $"/api/v1/matches/{id}/maps/{fileId}" })
            await ProblemAsync(client, url, HttpStatusCode.NotFound);
    }

    [TestMethod]
    public async Task TheDocumentDescribesTheMatchesEndpoints()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        var document = await JsonAsync(client, "/api/v1/openapi.json");
        var paths = document.GetProperty("paths").EnumerateObject().Select(path => path.Name).ToList();
        var schemas = document.GetProperty("components").GetProperty("schemas");
        var team = schemas.GetProperty("MatchTeamCode");
        var parameters = document.GetProperty("paths").GetProperty("/api/v1/matches").GetProperty("get").GetProperty("parameters").EnumerateArray().Select(parameter => parameter.GetProperty("name").GetString()).ToList();

        foreach (var path in new[] { "/api/v1/matches", "/api/v1/matches/{id}", "/api/v1/matches/{id}/maps/{fileId}" })
            CollectionAssert.Contains(paths, path);

        CollectionAssert.AreEquivalent(new[] { "season", "year", "server", "player", "page", "pageSize" }, parameters);
        CollectionAssert.AreEqual(new[] { "A", "B" }, team.GetProperty("enum").EnumerateArray().Select(value => value.GetString()).ToList());
        Assert.IsTrue(schemas.TryGetProperty("PageResultMatchSummaryResult", out _));
        Assert.IsTrue(schemas.TryGetProperty("MatchMapDetailsResult", out _));
        Assert.IsFalse(schemas.TryGetProperty("MatchResult", out _));
        Assert.IsFalse(schemas.TryGetProperty("Statistics", out _));
        Assert.IsFalse(schemas.TryGetProperty("GameServer", out _));
    }

    private static async Task StartWithTwoServersAsync(HubWebFactory factory)
    {
        await StartAsync(factory);

        var credentials = await factory.CreateServerAsync("Beta Arena");
        using var server = factory.ServerClient(credentials);

        await UploadMatchAsync(server, RecentNight().AddHours(3));
    }

    private static Task<int> MatchIdAsync(HubWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Matches.Select(match => match.Id).FirstAsync());
    }

    private static async Task<int> TotalAsync(HttpClient client, string url)
    {
        var page = await JsonAsync(client, url);

        return page.GetProperty("total").GetInt32();
    }
}
