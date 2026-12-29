using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Enums;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Core.Championships.ChampionshipFixture;

namespace L4D2PlayStats.Hub.Tests.Core.Championships;

[TestClass]
public class ChampionshipGameLinkTests
{
    [TestMethod]
    public async Task TheLinksOfTheGamesAreSavedInOrderReplacedAndWrittenToTheHistory()
    {
        using var hub = new TestHub();

        var (championshipId, series) = await RunningAsync(hub);
        var first = series.Games.Single(game => game.Number == 1).Id;
        var second = series.Games.Single(game => game.Number == 2).Id;

        await SaveAsync(hub, series.Id,
            new ChampionshipGameLinkForm(first, RecordingLinkType.Twitch, " https://www.twitch.tv/videos/123 "),
            new ChampionshipGameLinkForm(first, RecordingLinkType.YouTube, "https://youtu.be/abc"),
            new ChampionshipGameLinkForm(first, RecordingLinkType.Kick, " "),
            new ChampionshipGameLinkForm(second, RecordingLinkType.Demo, "https://drive.google.com/file/d/xyz"));

        var games = await GamesAsync(hub, championshipId, series.Id);

        CollectionAssert.AreEqual(new[] { "https://www.twitch.tv/videos/123", "https://youtu.be/abc" }, ChampionshipGameLinks.Ordered(games[0]).Select(link => link.Url).ToArray());
        CollectionAssert.AreEqual(new[] { RecordingLinkType.Twitch, RecordingLinkType.YouTube }, ChampionshipGameLinks.Ordered(games[0]).Select(link => link.Type).ToArray());
        Assert.AreEqual(RecordingLinkType.Demo, games[1].Links.Single().Type);

        await SaveAsync(hub, series.Id, new ChampionshipGameLinkForm(first, RecordingLinkType.Kick, "https://kick.com/example/videos/1"));

        games = await GamesAsync(hub, championshipId, series.Id);

        Assert.AreEqual("https://kick.com/example/videos/1", games[0].Links.Single().Url);
        Assert.IsEmpty(games[1].Links);
        Assert.AreEqual(1, await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipGameLinks.CountAsync()));

        var history = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipLogs.Where(log => log.ChampionshipId == championshipId && log.Text == "Changed the links of the games of {0}").CountAsync());

        Assert.AreEqual(2, history);
    }

    [TestMethod]
    public async Task SavingTheSameLinksAgainChangesNothing()
    {
        using var hub = new TestHub();

        var (championshipId, series) = await RunningAsync(hub);
        var first = series.Games.Single(game => game.Number == 1).Id;
        var link = new ChampionshipGameLinkForm(first, RecordingLinkType.YouTube, "https://www.youtube.com/watch?v=abc");

        await SaveAsync(hub, series.Id, link);
        await SaveAsync(hub, series.Id, link, link);

        var games = await GamesAsync(hub, championshipId, series.Id);
        var history = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipLogs.Where(log => log.ChampionshipId == championshipId && log.Text == "Changed the links of the games of {0}").CountAsync());

        Assert.HasCount(1, games[0].Links);
        Assert.AreEqual(1, history);
    }

    [TestMethod]
    [DataRow(RecordingLinkType.YouTube, "https://www.twitch.tv/videos/1")]
    [DataRow(RecordingLinkType.Twitch, "https://www.youtube.com/watch?v=abc")]
    [DataRow(RecordingLinkType.Kick, "https://kick.example.com/video")]
    [DataRow(RecordingLinkType.Demo, "javascript:alert(1)")]
    [DataRow(RecordingLinkType.Demo, "ftp://example.com/game.dem")]
    [DataRow((RecordingLinkType)9, "https://www.youtube.com/watch?v=abc")]
    public async Task ALinkMustMatchItsType(RecordingLinkType type, string url)
    {
        using var hub = new TestHub();

        var (championshipId, series) = await RunningAsync(hub);
        var first = series.Games.Single(game => game.Number == 1).Id;

        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => SaveAsync(hub, series.Id, new ChampionshipGameLinkForm(first, type, url)));
        Assert.IsEmpty((await GamesAsync(hub, championshipId, series.Id))[0].Links);
    }

    [TestMethod]
    public async Task AGameHasAtMostFiveLinksAndOnlyGamesOfTheSeries()
    {
        using var hub = new TestHub();

        var (championshipId, series) = await RunningAsync(hub);
        var first = series.Games.Single(game => game.Number == 1).Id;
        var six = Enumerable.Range(1, 6).Select(number => new ChampionshipGameLinkForm(first, RecordingLinkType.YouTube, $"https://youtu.be/{number}")).ToArray();
        var other = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipGames.Where(game => game.SeriesId != series.Id).Select(game => game.Id).FirstAsync());

        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => SaveAsync(hub, series.Id, six));
        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => SaveAsync(hub, series.Id, new ChampionshipGameLinkForm(other, RecordingLinkType.YouTube, "https://youtu.be/1")));

        await SaveAsync(hub, series.Id, six[..5]);

        Assert.HasCount(5, (await GamesAsync(hub, championshipId, series.Id))[0].Links);
    }

    [TestMethod]
    public async Task TheLinksGoAwayWithTheirGame()
    {
        using var hub = new TestHub();

        var (championshipId, series) = await RunningAsync(hub);
        var first = series.Games.Single(game => game.Number == 1).Id;

        await SaveAsync(hub, series.Id,
            new ChampionshipGameLinkForm(first, RecordingLinkType.Twitch, "https://www.twitch.tv/videos/123"),
            new ChampionshipGameLinkForm(first, RecordingLinkType.Demo, "https://files.example.com/game.dem"));

        var deleted = await hub.RunAsync(async services =>
        {
            var db = services.GetRequiredService<HubDbContext>();

            await db.ChampionshipGames.Where(game => game.Id == first).ExecuteDeleteAsync();

            return await db.ChampionshipGameLinks.CountAsync();
        });

        Assert.AreEqual(0, deleted);
    }

    private static async Task<(int ChampionshipId, ChampionshipSeries Series)> RunningAsync(TestHub hub)
    {
        var championship = await CreateAsync(hub, "Cup", Knockout());

        await TeamsAsync(hub, championship.Id, 4);
        await GenerateAsync(hub, (await LoadAsync(hub, championship.Id)).Stages.Single().Id);

        var series = (await LoadAsync(hub, championship.Id)).Stages.Single().Series.First(item => item.HasTeams);

        return (championship.Id, series);
    }

    private static async Task<List<ChampionshipGame>> GamesAsync(TestHub hub, int championshipId, int seriesId)
    {
        var championship = await LoadAsync(hub, championshipId);

        return championship.Stages.SelectMany(stage => stage.Series).Single(series => series.Id == seriesId).Games.OrderBy(game => game.Number).ToList();
    }

    private static Task SaveAsync(TestHub hub, int seriesId, params ChampionshipGameLinkForm[] links)
    {
        return hub.RunAsync(services => services.GetRequiredService<IChampionshipGameLinkService>().SaveAsync(seriesId, links, Admin));
    }
}
