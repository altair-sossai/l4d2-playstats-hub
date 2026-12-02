using System.Net;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.PublicApi;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;

namespace L4D2PlayStats.Hub.Tests.Web.PublicApi;

[TestClass]
public class PublicApiRankingTests
{
    [TestMethod]
    public async Task ThePeriodsListTheCurrentSeasonTheSelectorAndEverySeason()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var periods = await JsonAsync(client, "/api/v1/periods");
        var current = periods.GetProperty("current");
        var options = periods.GetProperty("periods").EnumerateArray().ToList();

        CollectionAssert.AreEqual(Sorted("current", "periods", "seasons"), Keys(periods));
        CollectionAssert.AreEqual(Sorted("kind", "seasonId", "startsAt", "endsAt", "isCurrent"), Keys(current));
        Assert.AreEqual("Season", current.GetProperty("kind").GetString());
        Assert.IsTrue(current.GetProperty("isCurrent").GetBoolean());
        Assert.EndsWith("Z", current.GetProperty("startsAt").GetString()!);
        CollectionAssert.AreEqual(new[] { "Season", "Year", "AllTime" }, options.Select(option => option.GetProperty("kind").GetString()).ToList());
        CollectionAssert.AreEqual(Sorted("kind", "isCurrent"), Keys(options[2]));
        Assert.AreEqual(1, periods.GetProperty("seasons").GetArrayLength());
    }

    [TestMethod]
    public async Task TheRankingComesInPagesWithThePlayerThePatentAndTheStatistics()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var ranking = await factory.RunAsync(services => services.GetRequiredService<IRankingService>().CurrentAsync());
        var first = await JsonAsync(client, "/api/v1/ranking?pageSize=3");
        var last = await JsonAsync(client, "/api/v1/ranking?pageSize=3&page=3");
        var entry = first.GetProperty("items")[0];
        var player = entry.GetProperty("player");
        var patent = entry.GetProperty("patent");

        CollectionAssert.AreEqual(Sorted("items", "page", "pageSize", "total", "totalPages"), Keys(first));
        Assert.AreEqual(1, first.GetProperty("page").GetInt32());
        Assert.AreEqual(3, first.GetProperty("pageSize").GetInt32());
        Assert.AreEqual(8, first.GetProperty("total").GetInt32());
        Assert.AreEqual(3, first.GetProperty("totalPages").GetInt32());
        Assert.AreEqual(2, last.GetProperty("items").GetArrayLength());
        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, first.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("position").GetInt32()).ToList());
        CollectionAssert.AreEqual(Sorted("position", "player", "experience", "experienceChange", "patent", "statistics"), Keys(entry));
        CollectionAssert.AreEqual(Sorted("communityId", "steamId", "name", "avatarUrl", "profileUrl"), Keys(player));
        CollectionAssert.AreEqual(Sorted("current", "next", "progress", "maxLevel", "levelUp", "levelDrop"), Keys(patent));
        CollectionAssert.AreEqual(Sorted("level", "name", "fullName", "experience", "imageUrl"), Keys(patent.GetProperty("current")));
        Assert.AreEqual(ranking[0].CommunityId.ToString(), player.GetProperty("communityId").GetString());
        Assert.AreEqual(ranking[0].SteamId, player.GetProperty("steamId").GetString());
        Assert.AreEqual(ranking[0].Experience, entry.GetProperty("experience").GetDecimal());
        Assert.AreEqual(ranking[0].Wins, entry.GetProperty("statistics").GetProperty("wins").GetInt32());
        Assert.AreEqual(31, entry.GetProperty("statistics").EnumerateObject().Count());
    }

    [TestMethod]
    public async Task ThePeriodOfTheRankingCanBeAYearOrAllTime()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var year = RecentNight().Year;
        var season = (await JsonAsync(client, "/api/v1/periods")).GetProperty("current").GetProperty("seasonId").GetInt32();

        Assert.AreEqual(8, (await JsonAsync(client, $"/api/v1/ranking?year={year}")).GetProperty("total").GetInt32());
        Assert.AreEqual(8, (await JsonAsync(client, "/api/v1/ranking?period=all-time")).GetProperty("total").GetInt32());
        Assert.AreEqual(8, (await JsonAsync(client, $"/api/v1/ranking?season={season}")).GetProperty("total").GetInt32());
        Assert.AreEqual("Year", (await JsonAsync(client, $"/api/v1/players/{StatisticsBuilder.PlayerA1}?year={year}")).GetProperty("period").GetProperty("kind").GetString());
        Assert.AreEqual("AllTime", (await JsonAsync(client, $"/api/v1/players/{StatisticsBuilder.PlayerA1}?period=all-time")).GetProperty("period").GetProperty("kind").GetString());
    }

    [TestMethod]
    public async Task InvalidParametersAreABadRequestWithTheProblem()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var conflict = await ProblemAsync(client, "/api/v1/ranking?season=1&period=all-time", HttpStatusCode.BadRequest);
        var size = await ProblemAsync(client, "/api/v1/ranking?pageSize=101", HttpStatusCode.BadRequest);
        var page = await ProblemAsync(client, "/api/v1/ranking?page=0", HttpStatusCode.BadRequest);
        var huge = await ProblemAsync(client, "/api/v1/ranking?page=100001", HttpStatusCode.BadRequest);
        var overflow = await ProblemAsync(client, "/api/v1/players?page=2147483647&pageSize=100", HttpStatusCode.BadRequest);
        var last = await JsonAsync(client, "/api/v1/ranking?page=100000&pageSize=100");
        var period = await ProblemAsync(client, "/api/v1/ranking?period=forever", HttpStatusCode.BadRequest);
        var number = await ProblemAsync(client, "/api/v1/ranking?season=abc", HttpStatusCode.BadRequest);

        Assert.AreEqual("Use only one of season, year and period.", conflict.GetProperty("errors").GetProperty("period")[0].GetString());
        Assert.AreEqual("pageSize must be between 1 and 100.", size.GetProperty("errors").GetProperty("pageSize")[0].GetString());
        Assert.AreEqual("page must be between 1 and 100000.", page.GetProperty("errors").GetProperty("page")[0].GetString());
        Assert.AreEqual("page must be between 1 and 100000.", huge.GetProperty("errors").GetProperty("page")[0].GetString());
        Assert.IsTrue(overflow.GetProperty("errors").TryGetProperty("page", out _));
        Assert.AreEqual(0, last.GetProperty("items").GetArrayLength());
        Assert.AreEqual(100000, last.GetProperty("page").GetInt32());
        Assert.AreEqual("The only value accepted by period is all-time.", period.GetProperty("errors").GetProperty("period")[0].GetString());
        Assert.IsTrue(number.GetProperty("errors").TryGetProperty("season", out _));
    }

    [TestMethod]
    public async Task AnUnknownSeasonOrYearIsNotFound()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        var season = await ProblemAsync(client, "/api/v1/ranking?season=999", HttpStatusCode.NotFound);

        await ProblemAsync(client, "/api/v1/ranking?year=1999", HttpStatusCode.NotFound);
        await ProblemAsync(client, "/api/v1/players?year=1999", HttpStatusCode.NotFound);

        Assert.AreEqual("The season or the year does not exist or has not started yet.", season.GetProperty("detail").GetString());
    }

    [TestMethod]
    public async Task ThePatentsHaveEveryLevelAndTheExperienceRules()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await factory.CompleteSetupAsync();

        var patents = await JsonAsync(client, "/api/v1/patents");
        var rules = patents.GetProperty("rules");

        CollectionAssert.AreEqual(Sorted("seasonLengthInMonths", "rules", "patents"), Keys(patents));
        CollectionAssert.AreEqual(Sorted("win", "loss", "rageQuit", "mvpSiDamage", "mvpCommon", "tankWipe"), Keys(rules));
        Assert.AreEqual(new RankingSettings().Win, rules.GetProperty("win").GetInt32());
        Assert.AreEqual(15, patents.GetProperty("patents").GetArrayLength());
        Assert.AreEqual("/imgs/patents/01.png", patents.GetProperty("patents")[0].GetProperty("imageUrl").GetString());
    }

    [TestMethod]
    public async Task WithTheRankingOffEveryEndpointIsNotFound()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);
        await factory.SaveAsync(new ModuleSettings { Ranking = false });

        string[] urls =
        [
            "/api/v1/periods", "/api/v1/ranking", "/api/v1/players", "/api/v1/patents",
            $"/api/v1/players/{StatisticsBuilder.PlayerA1}", $"/api/v1/players/{StatisticsBuilder.PlayerA1}/compare/{StatisticsBuilder.Sample().Survivors('B')[0]}"
        ];

        foreach (var url in urls)
            await ProblemAsync(client, url, HttpStatusCode.NotFound);
    }
}
