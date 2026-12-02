using System.Net;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;

namespace L4D2PlayStats.Hub.Tests.Web.PublicApi;

[TestClass]
public class PublicApiPlayersTests
{
    private const long Stranger = 76561198000000999;
    private const long Smurf = 76561198000000998;
    private const string HomeAddress = "200.100.50.1";

    [TestMethod]
    public async Task ThePlayersAreSortedLikeThePlayersPage()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var ranking = await factory.RunAsync(services => services.GetRequiredService<IRankingService>().CurrentAsync());
        var byWins = await JsonAsync(client, "/api/v1/players?orderBy=Wins&pageSize=100");
        var byWinsAscending = await JsonAsync(client, "/api/v1/players?orderBy=Wins&asc=true&pageSize=100");
        var ranked = await JsonAsync(client, "/api/v1/players?asc=true&pageSize=2&page=2");
        var expected = ranking.OrderByDescending(player => player.Wins).ThenByDescending(player => player.CommunityId).Select(player => player.CommunityId.ToString()).ToList();

        CollectionAssert.AreEqual(expected, Ids(byWins));
        CollectionAssert.AreEqual(Enumerable.Reverse(expected).ToList(), Ids(byWinsAscending));
        CollectionAssert.AreEqual(new[] { 6, 5 }, ranked.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("position").GetInt32()).ToList());
        Assert.AreEqual(8, ranked.GetProperty("total").GetInt32());
    }

    [TestMethod]
    public async Task AnUnknownStatisticIsABadRequest()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var name = await ProblemAsync(client, "/api/v1/players?orderBy=Height", HttpStatusCode.BadRequest);
        var number = await ProblemAsync(client, "/api/v1/players?orderBy=99", HttpStatusCode.BadRequest);

        Assert.IsTrue(name.GetProperty("errors").TryGetProperty("orderBy", out _));
        Assert.IsTrue(number.GetProperty("errors").TryGetProperty("orderBy", out _));
    }

    [TestMethod]
    public async Task TheDetailsOfAPlayerHaveEveryBlockOfThePlayerPage()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var details = await JsonAsync(client, $"/api/v1/players/{StatisticsBuilder.PlayerA1}");
        var relation = details.GetProperty("relations")[0];
        var campaign = details.GetProperty("campaigns")[0];
        var match = details.GetProperty("recentMatches")[0];

        CollectionAssert.AreEqual(Sorted("period", "ranking", "previousNames", "matchHistory", "campaigns", "relations", "recentMatches", "relatedAccounts"), Keys(details));
        Assert.AreEqual(StatisticsBuilder.PlayerA1.ToString(), details.GetProperty("ranking").GetProperty("player").GetProperty("communityId").GetString());
        Assert.AreEqual("Season", details.GetProperty("period").GetProperty("kind").GetString());
        CollectionAssert.AreEqual(Sorted("name", "timesUsed"), Keys(details.GetProperty("previousNames")[0]));
        Assert.AreEqual("Win", details.GetProperty("matchHistory")[0].GetString());
        CollectionAssert.AreEqual(Sorted("name", "games", "wins", "losses", "draws", "rageQuits", "winRate"), Keys(campaign));
        Assert.AreEqual("Dark Carnival", campaign.GetProperty("name").GetString());
        CollectionAssert.AreEqual(Sorted("player", "position", "together", "against"), Keys(relation));
        CollectionAssert.AreEqual(Sorted("games", "wins", "losses", "winRate"), Keys(relation.GetProperty("together")));
        Assert.AreEqual(7, details.GetProperty("relations").GetArrayLength());
        CollectionAssert.AreEqual(Sorted("id", "server", "seasonId", "campaign", "configurationName", "competitive", "teamSize", "mapCount", "startedAt", "endedAt", "lastMapAt", "teams", "winner", "url"), Keys(match));
        Assert.AreEqual($"/matches/{match.GetProperty("id").GetInt32()}", match.GetProperty("url").GetString());
        Assert.AreEqual(0, details.GetProperty("relatedAccounts").GetArrayLength());
    }

    [TestMethod]
    public async Task APlayerOutsideTheRankingIsNotFoundAndAnInvalidIdIsABadRequest()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var missing = await ProblemAsync(client, $"/api/v1/players/{Stranger}", HttpStatusCode.NotFound);
        var invalid = await ProblemAsync(client, "/api/v1/players/123", HttpStatusCode.BadRequest);
        var text = await ProblemAsync(client, "/api/v1/players/someone", HttpStatusCode.BadRequest);

        Assert.AreEqual("The player is not ranked in the period.", missing.GetProperty("detail").GetString());
        Assert.AreEqual("communityId must be a SteamID64, such as 76561198000000001.", invalid.GetProperty("errors").GetProperty("communityId")[0].GetString());
        Assert.IsTrue(text.GetProperty("errors").TryGetProperty("communityId", out _));
    }

    [TestMethod]
    public async Task TheRelatedAccountsFollowThePrivacySettingEvenForAnAdministrator()
    {
        using var factory = new HubWebFactory();
        using var visitor = factory.Client();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await StartAsync(factory);
        await ConnectAsync(factory, StatisticsBuilder.PlayerA1, "Main");
        await ConnectAsync(factory, Smurf, "Smurf account");

        var everyone = await JsonAsync(visitor, $"/api/v1/players/{StatisticsBuilder.PlayerA1}");

        await factory.SaveAsync(new PrivacySettings { RelatedAccounts = RelatedAccountsVisibility.Administrators });

        var hidden = await FreshJsonAsync(factory, visitor, $"/api/v1/players/{StatisticsBuilder.PlayerA1}");
        var hiddenForAdministrator = await FreshJsonAsync(factory, administrator, $"/api/v1/players/{StatisticsBuilder.PlayerA1}");

        await factory.SaveAsync(new PrivacySettings());
        await factory.SaveAsync(new ModuleSettings { LiveServer = false });

        var withoutLiveServer = await JsonAsync(visitor, $"/api/v1/players/{StatisticsBuilder.PlayerA1}");
        var account = everyone.GetProperty("relatedAccounts")[0];

        CollectionAssert.AreEqual(Sorted("player", "lastConnectedAt", "connectionCount"), Keys(account));
        Assert.AreEqual("Smurf account", account.GetProperty("player").GetProperty("name").GetString());
        Assert.AreEqual(Smurf.ToString(), account.GetProperty("player").GetProperty("communityId").GetString());
        Assert.EndsWith("Z", account.GetProperty("lastConnectedAt").GetString()!);
        Assert.IsFalse(hidden.TryGetProperty("relatedAccounts", out _));
        Assert.IsFalse(hiddenForAdministrator.TryGetProperty("relatedAccounts", out _));
        Assert.IsFalse(withoutLiveServer.TryGetProperty("relatedAccounts", out _));
    }

    [TestMethod]
    public async Task TwoPlayersAreComparedSideBySide()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var opponent = StatisticsBuilder.Sample().Survivors('B')[0];
        var comparison = await JsonAsync(client, $"/api/v1/players/{StatisticsBuilder.PlayerA1}/compare/{opponent}?period=all-time");
        var headToHead = comparison.GetProperty("headToHead");

        CollectionAssert.AreEqual(Sorted("period", "first", "second", "headToHead", "campaigns", "recentMatches"), Keys(comparison));
        Assert.AreEqual("AllTime", comparison.GetProperty("period").GetProperty("kind").GetString());
        Assert.AreEqual(StatisticsBuilder.PlayerA1.ToString(), comparison.GetProperty("first").GetProperty("player").GetProperty("communityId").GetString());
        Assert.AreEqual(opponent.ToString(), comparison.GetProperty("second").GetProperty("player").GetProperty("communityId").GetString());
        Assert.AreEqual(1, headToHead.GetProperty("against").GetProperty("games").GetInt32());
        Assert.AreEqual(0, headToHead.GetProperty("together").GetProperty("games").GetInt32());
        CollectionAssert.AreEqual(Sorted("name", "first", "second"), Keys(comparison.GetProperty("campaigns")[0]));
    }

    [TestMethod]
    public async Task AComparisonNeedsTwoDifferentRankedPlayers()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var same = await ProblemAsync(client, $"/api/v1/players/{StatisticsBuilder.PlayerA1}/compare/{StatisticsBuilder.PlayerA1}", HttpStatusCode.BadRequest);
        var invalid = await ProblemAsync(client, $"/api/v1/players/{StatisticsBuilder.PlayerA1}/compare/1", HttpStatusCode.BadRequest);
        var missing = await ProblemAsync(client, $"/api/v1/players/{StatisticsBuilder.PlayerA1}/compare/{Stranger}", HttpStatusCode.NotFound);

        Assert.AreEqual("otherCommunityId must be a different player.", same.GetProperty("errors").GetProperty("otherCommunityId")[0].GetString());
        Assert.IsTrue(invalid.GetProperty("errors").TryGetProperty("otherCommunityId", out _));
        Assert.AreEqual("Both players must be ranked in the period.", missing.GetProperty("detail").GetString());
    }

    private static List<string?> Ids(JsonElement page)
    {
        return [.. page.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("player").GetProperty("communityId").GetString())];
    }

    private static Task ConnectAsync(HubWebFactory factory, long communityId, string name)
    {
        var command = new PlayerConnectionCommand { CommunityId = communityId.ToString(), IpAddress = HomeAddress, Name = name };

        return factory.RunAsync(services => services.GetRequiredService<IPlayerConnectionService>().RegisterAsync(command));
    }
}
