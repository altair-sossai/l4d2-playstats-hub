using System.Text.RegularExpressions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.Championships;
using L4D2PlayStats.Hub.Web.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Championships;

[TestClass]
public class ChampionshipGameLinksTests
{
    private const long FirstPlayer = 76561198700000000;

    [TestMethod]
    public async Task TheAdministrationSavesTheLinksOfTheGamesAndTheSeriesPageShowsThem()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var admin = factory.Client(HubWebFactory.Administrator);

        var (id, slug, seriesId, gameIds) = await SetupAsync(factory);
        var url = $"/admin/championships/{id}";
        var tab = $"{url}?tab=games";

        var before = await admin.GetStringAsync(tab);

        Assert.Contains($"data-target=\"#series-links-modal-{seriesId}\"", before);
        Assert.Contains($"action=\"{url}/series/{seriesId}/links\"", before);
        Assert.Contains($"data-game-id=\"{gameIds[0]}\"", before);
        Assert.Contains("class=\"gl-template\"", before);

        var saved = await HubWebFactory.PostFormAsync(admin, tab, $"{url}/series/{seriesId}/links",
        [
            new("gameId", gameIds[0].ToString()), new("type", nameof(ChampionshipGameLinkType.Twitch)), new("url", "https://www.twitch.tv/videos/123"),
            new("gameId", gameIds[0].ToString()), new("type", nameof(ChampionshipGameLinkType.Demo)), new("url", "https://files.example.com/game1.dem"),
            new("gameId", gameIds[1].ToString()), new("type", nameof(ChampionshipGameLinkType.YouTube)), new("url", "https://youtu.be/abc"),
            new("returnUrl", tab)
        ]);

        Assert.AreEqual(tab, saved.Headers.Location!.OriginalString);

        var games = (await ChampionshipWeb.LoadAsync(factory, id)).Stages.Single().Series.Single().Games.OrderBy(game => game.Number).ToList();

        Assert.HasCount(2, games[0].Links);
        Assert.HasCount(1, games[1].Links);

        var after = await admin.GetStringAsync(tab);

        Assert.Contains("<span class=\"badge\">3</span>", after);
        Assert.Contains("value=\"https://www.twitch.tv/videos/123\"", after);
        Assert.Contains("Changed the links of the games", await admin.GetStringAsync($"{url}?tab=history"));

        await HubWebFactory.PostFormAsync(admin, tab, $"{url}/series/{seriesId}/links",
        [
            new("gameId", gameIds[0].ToString()), new("type", nameof(ChampionshipGameLinkType.YouTube)), new("url", "https://www.twitch.tv/videos/123"),
            new("returnUrl", tab)
        ]);

        Assert.HasCount(2, ChampionshipGameLinks.Ordered((await ChampionshipWeb.LoadAsync(factory, id)).Stages.Single().Series.Single().Games.Single(game => game.Number == 1)));

        using var visitor = factory.Client();

        var page = await visitor.GetStringAsync($"/championships/{slug}/series/{seriesId}");

        Assert.Contains("class=\"series-map-links\"", page);
        Assert.Contains("href=\"https://www.twitch.tv/videos/123\" target=\"_blank\" rel=\"noopener noreferrer nofollow\" title=\"Watch on Twitch\"", page);
        Assert.Contains("src=\"/imgs/streams/twitch.svg\"", page);
        Assert.Contains("title=\"Download the demo\"", page);
        Assert.Contains("href=\"https://youtu.be/abc\"", page);

        var api = await visitor.GetStringAsync($"/api/v1/championships/{slug}/series/{seriesId}");

        Assert.Contains("\"links\":[{\"type\":\"Twitch\",\"url\":\"https://www.twitch.tv/videos/123\"},{\"type\":\"Demo\",\"url\":\"https://files.example.com/game1.dem\"}]", api);
    }

    [TestMethod]
    public async Task ASeriesWithoutLinksShowsNoLinks()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var visitor = factory.Client();

        var (_, slug, seriesId, _) = await SetupAsync(factory);

        var page = await visitor.GetStringAsync($"/championships/{slug}/series/{seriesId}");

        Assert.DoesNotContain("series-map-links", page);
        Assert.Contains("\"links\":[]", await visitor.GetStringAsync($"/api/v1/championships/{slug}/series/{seriesId}"));
    }

    [TestMethod]
    [DataRow(ChampionshipGameLinkType.YouTube, "https://www.youtube.com/watch?v=abc", true)]
    [DataRow(ChampionshipGameLinkType.YouTube, "https://youtu.be/abc", true)]
    [DataRow(ChampionshipGameLinkType.YouTube, "https://www.twitch.tv/videos/1", false)]
    [DataRow(ChampionshipGameLinkType.Twitch, "https://clips.twitch.tv/Clip", true)]
    [DataRow(ChampionshipGameLinkType.Twitch, "https://twitch.tv.example.com/videos/1", false)]
    [DataRow(ChampionshipGameLinkType.Kick, "https://kick.com/channel/videos/1", true)]
    [DataRow(ChampionshipGameLinkType.Demo, "https://files.example.com/game.dem", true)]
    [DataRow(ChampionshipGameLinkType.Demo, "ftp://files.example.com/game.dem", false)]
    public void TheWindowChecksTheAddressLikeTheServer(ChampionshipGameLinkType type, string url, bool valid)
    {
        var browser = Regex.IsMatch(url, $"^({ChampionshipGameLinkDisplay.Pattern(type)})$", RegexOptions.IgnoreCase);
        var server = true;

        try
        {
            ChampionshipGameLinks.Link(type, url);
        }
        catch (ChampionshipException)
        {
            server = false;
        }

        Assert.AreEqual(valid, browser);
        Assert.AreEqual(valid, server);
    }

    private static Task<(int Id, string Slug, int SeriesId, int[] GameIds)> SetupAsync(HubWebFactory factory)
    {
        return factory.RunAsync(async services =>
        {
            var championships = services.GetRequiredService<IChampionshipService>();
            var teamService = services.GetRequiredService<IChampionshipTeamService>();
            var stageService = services.GetRequiredService<IChampionshipStageService>();
            var loader = services.GetRequiredService<IChampionshipLoadService>();
            var championship = await championships.CreateAsync("Copa Videos", [new ChampionshipStageTemplate("Final", ChampionshipStageType.Knockout, 1, 0, 3, ChampionshipCampaignRule.Manual, ChampionshipSeeding.Seeds)], HubWebFactory.Administrator);

            await championships.UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = "Copa Videos", PlayersPerGame = 2, RosterSize = 2 }, null);
            await teamService.AddParticipantsAsync(championship.Id, Enumerable.Range(0, 4).Select(index => FirstPlayer + index).ToList(), null);

            var teamA = await teamService.CreateTeamAsync(championship.Id, "Alpha", "ALP", null);
            var teamB = await teamService.CreateTeamAsync(championship.Id, "Bravo", "BRV", null);

            for (var index = 0; index < 4; index++)
                await teamService.AddMemberAsync(index < 2 ? teamA.Id : teamB.Id, FirstPlayer + index, null);

            await stageService.GenerateAsync((await loader.LoadAsync(championship.Id, false))!.Stages.Single().Id, null);

            var series = (await loader.LoadAsync(championship.Id, false))!.Stages.Single().Series.Single();

            return (championship.Id, championship.Slug, series.Id, series.Games.OrderBy(game => game.Number).Select(game => game.Id).ToArray());
        });
    }
}
