using System.Net;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Seasons;
using L4D2PlayStats.Hub.Core.Modules.Seasons.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class SeasonResultPagesTests
{
    private const string Champion = "class=\"season-champion\"";
    private const string RankingTable = "id=\"table-ranking\"";
    private const string Starting = "The new season has started.";

    [TestMethod]
    public async Task TheHomePageShowsTheResultOfTheLastSeasonUntilTheFirstMatch()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();
        using var server = await StartAsync(factory);

        var season = await UploadFinishedSeasonAsync(factory, server);
        var address = Address(season);
        var before = WebUtility.HtmlDecode(await client.GetStringAsync("/"));

        var current = await CurrentSeasonAsync(factory);

        await UploadMatchAsync(server, current.StartsAt);

        var after = WebUtility.HtmlDecode(await client.GetStringAsync("/"));

        Assert.Contains(Champion, before);
        Assert.Contains(Starting, before);
        Assert.Contains($"\"{address}\"", before);
        Assert.DoesNotContain(RankingTable, before);
        Assert.Contains(RankingTable, after);
        Assert.Contains($"\"{address}\"", after);
        Assert.Contains("Result of the last season", after);
        Assert.DoesNotContain(Champion, after);
    }

    [TestMethod]
    public async Task AFinishedSeasonKeepsItsResultAtItsOwnAddress()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();
        using var server = await StartAsync(factory);

        var season = await UploadFinishedSeasonAsync(factory, server);
        var players = await factory.RunAsync(services => services.GetRequiredService<IRankingService>().SeasonAsync(season.Id));
        var page = WebUtility.HtmlDecode(await client.GetStringAsync(Address(season)));
        var ranking = WebUtility.HtmlDecode(await client.GetStringAsync($"/?season={season.Id}"));

        Assert.Contains(Champion, page);
        Assert.Contains($"{players[0].MainName} is the champion of the season.", page);
        Assert.Contains("1 games", page);
        Assert.Contains($"{players.Count} players", page);
        Assert.Contains($"/players?season={season.Id}\"", page);
        Assert.DoesNotContain(Starting, page);
        Assert.Contains("Result of this season", ranking);
        Assert.Contains($"\"{Address(season)}\"", ranking);
    }

    [TestMethod]
    public async Task OnlyAFinishedSeasonWithMatchesHasAResult()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();
        using var server = await StartAsync(factory);

        var current = await CurrentSeasonAsync(factory);

        await UploadMatchAsync(server, current.StartsAt);

        foreach (var address in new[] { Address(current), "/seasons/1999-01", "/seasons/unknown" })
        {
            var response = await client.GetAsync(address);

            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode, address);
        }
    }

    [TestMethod]
    public async Task TheResultIsHiddenWithTheRankingModule()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();
        using var server = await StartAsync(factory);

        var season = await UploadFinishedSeasonAsync(factory, server);

        await factory.SaveAsync(new ModuleSettings { Ranking = false });

        var response = await client.GetAsync(Address(season));

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod]
    public async Task TheMinimumOfGamesOfTheAveragesComesFromTheSettings()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();
        using var server = await StartAsync(factory);

        var season = await UploadFinishedSeasonAsync(factory, server);
        var before = await client.GetStringAsync(Address(season));

        await factory.SaveAsync(new RankingSettings { HighlightMinimumGames = 1 });

        using var visitor = factory.Client(HubWebFactory.Player);
        var after = await visitor.GetStringAsync(Address(season));

        Assert.DoesNotContain("Averages per game", before);
        Assert.Contains("Averages per game: only players with 1 or more games", after);
    }

    private static async Task<HttpClient> StartAsync(HubWebFactory factory)
    {
        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();

        return factory.ServerClient(credentials);
    }

    private static async Task<Season> UploadFinishedSeasonAsync(HubWebFactory factory, HttpClient server)
    {
        var current = await CurrentSeasonAsync(factory);

        await UploadMatchAsync(server, current.StartsAt.AddDays(-10));

        var seasons = await factory.RunAsync(services => services.GetRequiredService<ISeasonService>().ListAsync());

        return seasons.Single(season => season.EndsAt == current.StartsAt);
    }

    private static Task<Season> CurrentSeasonAsync(HubWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<ISeasonService>().GetCurrentAsync());
    }

    private static async Task UploadMatchAsync(HttpClient server, DateTime start)
    {
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", start, 1, 300, 200));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", start.AddMinutes(15), 2, 600, 500));
    }

    private static string Address(Season season)
    {
        return $"/seasons/{season.StartsAt:yyyy-MM}";
    }
}
