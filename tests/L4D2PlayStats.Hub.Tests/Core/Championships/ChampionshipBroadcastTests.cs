using L4D2PlayStats.Hub.Core;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;
using L4D2PlayStats.Hub.Core.Modules.Streams.Helpers;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Core.Championships.ChampionshipFixture;

namespace L4D2PlayStats.Hub.Tests.Core.Championships;

[TestClass]
public class ChampionshipBroadcastTests
{
    [TestMethod]
    public async Task TheBroadcastsAreAddedChangedMovedAndRemovedInOrderWithTheHistory()
    {
        using var hub = new TestHub();

        var championship = await CreateAsync(hub, "Cup", Knockout());

        await BroadcastsAsync(hub, service => service.AddAsync(championship.Id, " Official Twitch ", "https://www.twitch.tv/example", Admin));
        await BroadcastsAsync(hub, service => service.AddAsync(championship.Id, "YouTube PT", "https://www.youtube.com/@example", Admin));
        await BroadcastsAsync(hub, service => service.AddAsync(championship.Id, "Kick", "https://kick.com/example", Admin));

        var added = ChampionshipBroadcasts.Ordered(await LoadAsync(hub, championship.Id));

        CollectionAssert.AreEqual(new[] { "Official Twitch", "YouTube PT", "Kick" }, added.Select(broadcast => broadcast.Title).ToArray());
        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, added.Select(broadcast => broadcast.Order).ToArray());

        await BroadcastsAsync(hub, service => service.MoveAsync(championship.Id, added[2].Id, true, Admin));
        await BroadcastsAsync(hub, service => service.MoveAsync(championship.Id, added[0].Id, true, Admin));
        await BroadcastsAsync(hub, service => service.UpdateAsync(championship.Id, added[1].Id, "YouTube - commentary", "https://youtu.be/abc", Admin));
        await BroadcastsAsync(hub, service => service.DeleteAsync(championship.Id, added[0].Id, Admin));

        var final = ChampionshipBroadcasts.Ordered(await LoadAsync(hub, championship.Id));

        CollectionAssert.AreEqual(new[] { "Kick", "YouTube - commentary" }, final.Select(broadcast => broadcast.Title).ToArray());
        Assert.AreEqual("https://youtu.be/abc", final[1].Url);

        var history = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipLogs.Where(log => log.ChampionshipId == championship.Id).Select(log => log.Text).ToListAsync());

        CollectionAssert.IsSubsetOf(new[] { "Added the broadcast {0}", "Moved the broadcast {0}", "Changed the broadcast {0}", "Removed the broadcast {0}" }, history);
    }

    [TestMethod]
    public async Task ABroadcastNeedsATitleAValidLinkAndARoomInTheList()
    {
        using var hub = new TestHub();

        var championship = await CreateAsync(hub, "Cup", Knockout());

        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => BroadcastsAsync(hub, service => service.AddAsync(championship.Id, " ", "https://www.twitch.tv/example", Admin)));
        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => BroadcastsAsync(hub, service => service.AddAsync(championship.Id, "Twitch", null, Admin)));
        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => BroadcastsAsync(hub, service => service.AddAsync(championship.Id, "Twitch", "javascript:alert(1)", Admin)));

        for (var index = 0; index < AppConsts.ChampionshipMaxBroadcasts; index++)
        {
            var number = index;

            await BroadcastsAsync(hub, service => service.AddAsync(championship.Id, $"Channel {number}", $"https://example.com/{number}", Admin));
        }

        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => BroadcastsAsync(hub, service => service.AddAsync(championship.Id, "One more", "https://example.com/more", Admin)));

        var other = await CreateAsync(hub, "Other cup", Knockout());
        var foreign = (await LoadAsync(hub, championship.Id)).Broadcasts[0].Id;

        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => BroadcastsAsync(hub, service => service.DeleteAsync(other.Id, foreign, Admin)));
    }

    [TestMethod]
    public void ThePlatformComesFromTheAddressOfTheChannel()
    {
        Assert.AreEqual(StreamPlatform.Twitch, StreamLinks.PlatformOf("https://www.twitch.tv/example"));
        Assert.AreEqual(StreamPlatform.YouTube, StreamLinks.PlatformOf("https://youtu.be/abc"));
        Assert.AreEqual(StreamPlatform.YouTube, StreamLinks.PlatformOf("https://m.youtube.com/@example/live"));
        Assert.AreEqual(StreamPlatform.Kick, StreamLinks.PlatformOf("https://kick.com/example"));
        Assert.AreEqual(StreamPlatform.TikTok, StreamLinks.PlatformOf("https://www.tiktok.com/@example/live"));
        Assert.IsNull(StreamLinks.PlatformOf("https://example.com/live"));
        Assert.IsNull(StreamLinks.PlatformOf("not a link"));
    }

    [TestMethod]
    public void TheBroadcastsStandOutFromTheMinutesBeforeUntilThreeHoursAfterTheGame()
    {
        var game = new DateTime(2026, 12, 20, 23, 0, 0, DateTimeKind.Utc);

        Assert.IsFalse(ChampionshipBroadcasts.IsOnAir(game, 30, game.AddMinutes(-31)));
        Assert.IsTrue(ChampionshipBroadcasts.IsOnAir(game, 30, game.AddMinutes(-30)));
        Assert.IsTrue(ChampionshipBroadcasts.IsOnAir(game, 30, game.AddHours(AppConsts.ChampionshipNextGameLiveHours)));
        Assert.IsFalse(ChampionshipBroadcasts.IsOnAir(game, 30, game.AddHours(AppConsts.ChampionshipNextGameLiveHours).AddMinutes(1)));
        Assert.IsFalse(ChampionshipBroadcasts.IsOnAir(game, 0, game.AddMinutes(-1)));
    }

    [TestMethod]
    public async Task TheNextGameCarriesTheBroadcastsAndStandsOutAroundItsDate()
    {
        using var hub = new TestHub();

        var (championshipId, seriesId) = await RunningAsync(hub);

        await ScheduleAsync(hub, seriesId, hub.Clock.UtcNow.AddHours(1));

        var waiting = (await NextAsync(hub))!;

        Assert.AreEqual(seriesId, waiting.SeriesId);
        Assert.IsEmpty(waiting.Broadcasts);
        Assert.IsFalse(waiting.OnAir(hub.Clock.UtcNow.AddHours(1)));

        await BroadcastsAsync(hub, service => service.AddAsync(championshipId, "Official Twitch", "https://www.twitch.tv/example", Admin));
        await BroadcastsAsync(hub, service => service.AddAsync(championshipId, "YouTube PT", "https://www.youtube.com/@example", Admin));

        var next = (await NextAsync(hub))!;

        CollectionAssert.AreEqual(new[] { new ChampionshipBroadcastLink("Official Twitch", "https://www.twitch.tv/example"), new ChampionshipBroadcastLink("YouTube PT", "https://www.youtube.com/@example") }, next.Broadcasts.ToArray());
        Assert.AreEqual(AppConsts.ChampionshipDefaultBroadcastMinutesBefore, next.BroadcastMinutesBefore);
        Assert.IsFalse(next.OnAir(hub.Clock.UtcNow));
        Assert.IsTrue(next.OnAir(hub.Clock.UtcNow.AddMinutes(30)));

        await ScheduleAsync(hub, seriesId, hub.Clock.UtcNow.AddHours(-2.5));
        await GameStatusAsync(hub, seriesId, ChampionshipGameStatus.InProgress);

        var playing = (await NextAsync(hub))!;

        Assert.IsTrue(playing.InProgress);
        Assert.IsTrue(playing.OnAir(hub.Clock.UtcNow.AddHours(5)));
    }

    [TestMethod]
    public async Task TheMinutesBeforeAreKeptWithinTheLimits()
    {
        using var hub = new TestHub();

        var championship = await CreateAsync(hub, "Cup", Knockout());

        Assert.AreEqual(AppConsts.ChampionshipDefaultBroadcastMinutesBefore, championship.BroadcastMinutesBefore);

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipService>().UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = "Cup", BroadcastMinutesBefore = 100000 }, Admin));

        Assert.AreEqual(AppConsts.ChampionshipMaxBroadcastMinutesBefore, (await LoadAsync(hub, championship.Id)).BroadcastMinutesBefore);

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipService>().UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = "Cup", BroadcastMinutesBefore = -5 }, Admin));

        Assert.AreEqual(0, (await LoadAsync(hub, championship.Id)).BroadcastMinutesBefore);
    }

    private static async Task<(int ChampionshipId, int SeriesId)> RunningAsync(TestHub hub)
    {
        var championship = await CreateAsync(hub, "Cup", Knockout());

        await TeamsAsync(hub, championship.Id, 2);
        await GenerateAsync(hub, (await LoadAsync(hub, championship.Id)).Stages.Single().Id);

        var series = (await LoadAsync(hub, championship.Id)).Stages.Single().Series.Single(item => item.HasTeams);

        return (championship.Id, series.Id);
    }

    private static Task BroadcastsAsync(TestHub hub, Func<IChampionshipBroadcastService, Task> action)
    {
        return hub.RunAsync(services => action(services.GetRequiredService<IChampionshipBroadcastService>()));
    }

    private static Task<ChampionshipNextGame?> NextAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<IChampionshipQueryService>().NextGameAsync(hub.Clock.UtcNow));
    }

    private static Task ScheduleAsync(TestHub hub, int seriesId, DateTime utc)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipSeries.Where(series => series.Id == seriesId).ExecuteUpdateAsync(setters => setters.SetProperty(series => series.ScheduledAtUtc, utc)));
    }

    private static Task GameStatusAsync(TestHub hub, int seriesId, ChampionshipGameStatus status)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipGames.Where(game => game.SeriesId == seriesId && game.Number == 1).ExecuteUpdateAsync(setters => setters.SetProperty(game => game.Status, status)));
    }
}
