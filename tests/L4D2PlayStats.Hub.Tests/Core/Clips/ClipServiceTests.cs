using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Clips.Enums;
using L4D2PlayStats.Hub.Core.Modules.Clips.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Clips.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Clips.Settings;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Models.Events;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Core.Clips;

[TestClass]
public class ClipServiceTests
{
    private const long Player = 76561198100000800;
    private const long Other = 76561198100000801;
    private const long Watcher = 76561198100000802;

    [TestMethod]
    public async Task AClipKeepsTheMomentAsTheServerHadItAndNotAsTheSiteStillShowsIt()
    {
        using var hub = new TestHub();
        var server = await OnAirAsync(hub);
        var result = await RequestAsync(hub, server, description: "  double boom  ");
        var clip = await FindAsync(hub, result.Clip!.Id);

        Assert.AreEqual(ClipRequestStatus.Created, result.Status);
        Assert.AreEqual(Player, clip.CommunityId);
        Assert.AreEqual("Player", clip.Name);
        Assert.AreEqual("double boom", clip.Description);
        Assert.AreEqual(hub.Clock.UtcNow, clip.MomentAtUtc);
        Assert.AreEqual(45, clip.SecondsBefore);
        Assert.AreEqual(15, clip.SecondsAfter);
        Assert.IsNull(clip.PublishedAtUtc);
        Assert.IsFalse(clip.Prepared);
        Assert.AreEqual(BroadcastSamples.Map, clip.Map);
        Assert.AreEqual(BroadcastSamples.Campaign, clip.Campaign);
        Assert.AreEqual("Zonemod", clip.ConfigurationName);
        Assert.IsTrue(clip.SecondHalf);
        Assert.AreEqual(1234, clip.SurvivorScore);
        Assert.AreEqual(987, clip.InfectedScore);
        Assert.HasCount(3, clip.Players);
        Assert.AreEqual(LiveTeam.Infected, clip.Players.Single(player => player.CommunityId == Other).Team);
        Assert.AreEqual(BroadcastSamples.Video, clip.Broadcast.VideoId);
        Assert.AreEqual(300, ClipTimeline.Cut(clip, 0)!.Moment);
    }

    [TestMethod]
    public async Task WithoutABroadcastOnTheAirThereIsNoClip()
    {
        using var hub = new TestHub();
        var server = (await hub.CreateServerAsync()).Server;
        var never = await RequestAsync(hub, server);

        await hub.RunAsync(services =>
        {
            services.GetRequiredService<IGameServerPresence>().BroadcastOnAir(server.Id, BroadcastSamples.Video);

            return Task.CompletedTask;
        });

        var withoutPosition = await RequestAsync(hub, server);

        await hub.RunAsync(services => services.OnAirAsync(server, hub.Clock.UtcNow, 0));

        hub.Clock.Advance(TimeSpan.FromSeconds(CoreConsts.GameServerBroadcastOnAirWindowInSeconds + 1));

        var ended = await RequestAsync(hub, server);

        Assert.AreEqual(ClipRequestStatus.NoBroadcast, never.Status);
        Assert.AreEqual(ClipRequestStatus.NoBroadcast, withoutPosition.Status);
        Assert.AreEqual(ClipRequestStatus.NoBroadcast, ended.Status);
        Assert.AreEqual(0, await CountAsync(hub));
    }

    [TestMethod]
    public async Task APlayerWaitsBetweenTwoClipsAndAnotherPlayerDoesNot()
    {
        using var hub = new TestHub();
        var server = await OnAirAsync(hub);

        await RequestAsync(hub, server);
        hub.Clock.Advance(TimeSpan.FromSeconds(20));

        var early = await RequestAsync(hub, server);
        var other = await RequestAsync(hub, server, Other);

        hub.Clock.Advance(TimeSpan.FromSeconds(40));

        var later = await RequestAsync(hub, server);

        Assert.AreEqual(ClipRequestStatus.Cooldown, early.Status);
        Assert.AreEqual(40, early.WaitInSeconds);
        Assert.AreEqual(ClipRequestStatus.Created, other.Status);
        Assert.AreEqual(ClipRequestStatus.Created, later.Status);
    }

    [TestMethod]
    public async Task TheLimitIsOfEachMatchOfTheBroadcast()
    {
        using var hub = new TestHub();
        var server = await OnAirAsync(hub);

        await SaveAsync(hub, new ClipSettings
        {
            CooldownInSeconds = 0,
            MaximumPerMatch = 2
        });

        await RequestAsync(hub, server);
        await RequestAsync(hub, server);

        var third = await RequestAsync(hub, server);

        await hub.RunAsync(services => services.OnAirAsync(server, hub.Clock.UtcNow, 300, map: "c1m1_hotel"));

        var nextMatch = await RequestAsync(hub, server);

        await SaveAsync(hub, new ClipSettings
        {
            CooldownInSeconds = 0,
            MaximumPerMatch = 0
        });
        await hub.RunAsync(services => services.OnAirAsync(server, hub.Clock.UtcNow, 300));

        var withoutLimit = await RequestAsync(hub, server);

        Assert.AreEqual(ClipRequestStatus.LimitReached, third.Status);
        Assert.AreEqual(2, third.Maximum);
        Assert.AreEqual(ClipRequestStatus.Created, nextMatch.Status);
        Assert.AreEqual(ClipRequestStatus.Created, withoutLimit.Status);
    }

    [TestMethod]
    public async Task TheSettingsSayWhetherSpectatorsMakeClipsAndWhoSeesANewOne()
    {
        using var hub = new TestHub();
        var server = await OnAirAsync(hub);
        var allowed = await RequestAsync(hub, server, Watcher, LiveTeam.Spectator);

        await SaveAsync(hub, new ClipSettings
        {
            SecondsBefore = 20,
            SecondsAfter = 5,
            SpectatorsAllowed = false,
            PublishedAtOnce = true
        });

        var refused = await RequestAsync(hub, server, Watcher, LiveTeam.Spectator);
        var created = await RequestAsync(hub, server);
        var clip = await FindAsync(hub, created.Clip!.Id);

        Assert.AreEqual(ClipRequestStatus.Created, allowed.Status);
        Assert.AreEqual(ClipRequestStatus.SpectatorsNotAllowed, refused.Status);
        Assert.AreEqual(20, clip.SecondsBefore);
        Assert.AreEqual(5, clip.SecondsAfter);
        Assert.IsNotNull(clip.PublishedAtUtc);
        Assert.AreEqual(0, (await PublishedAsync(hub)).Total);

        hub.Clock.Advance(TimeSpan.FromMinutes(5));
        await PrepareAsync(hub);

        Assert.AreEqual(1, (await PublishedAsync(hub)).Total);
    }

    [TestMethod]
    public async Task WhenTheVideoReachesTheMomentTheClipGetsItsChatAndEventsAndTheAuthorIsTold()
    {
        using var hub = new TestHub();
        var server = await OnAirAsync(hub);

        await SayAsync(hub, server, "long before");
        hub.Clock.Advance(TimeSpan.FromSeconds(130));
        await SayAsync(hub, server, "within the longest stretch");
        hub.Clock.Advance(TimeSpan.FromSeconds(60));
        await SayAsync(hub, server, "just before");
        await hub.RunAsync(services =>
        {
            services.GetRequiredService<ILiveServerStore>().For(server.Id).AddEvent(new TankSpawnedEvent { Actor = new LivePlayer { CommunityId = Other.ToString(), Name = "Other" } });

            return Task.CompletedTask;
        });
        await hub.RunAsync(services => services.OnAirAsync(server, hub.Clock.UtcNow, 490));

        var id = (await RequestAsync(hub, server)).Clip!.Id;

        hub.Clock.Advance(TimeSpan.FromSeconds(10));
        await SayAsync(hub, server, "just after");

        var early = await PrepareAsync(hub);

        hub.Clock.Advance(TimeSpan.FromSeconds(95));

        var ready = await PrepareAsync(hub);
        var again = await PrepareAsync(hub);
        var clip = await FindAsync(hub, id);
        var feed = ClipTimeline.Feed(clip);

        clip.SecondsBefore = 120;

        var longest = ClipTimeline.Feed(clip);
        var notification = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Notifications.SingleAsync());

        Assert.AreEqual(0, early);
        Assert.AreEqual(1, ready);
        Assert.AreEqual(0, again);
        Assert.IsTrue(clip.Prepared);
        CollectionAssert.AreEqual(new[] { "just before", "just after" }, feed.OfType<LiveChatMessage>().Select(message => message.Message).ToArray());
        Assert.AreEqual("Other", feed.OfType<TankSpawnedEvent>().Single().Actor!.Name);
        CollectionAssert.AreEqual(new[] { "within the longest stretch", "just before", "just after" }, longest.OfType<LiveChatMessage>().Select(message => message.Message).ToArray());
        Assert.AreEqual(NotificationTopic.Clips, notification.Topic);
        Assert.AreEqual(Player, notification.CommunityId);
        Assert.AreEqual($"/clips/{id}", notification.Url);
    }

    [TestMethod]
    [DataRow(60, 0, 60, 30, 105)]
    [DataRow(60, 0, 300, 30, 330)]
    [DataRow(600, 0, 60, 0, 615)]
    [DataRow(60, 600, 60, 0, 660)]
    public async Task AClipIsReadyAfterTheDelaysOfTheBroadcastAndOfTheSite(int broadcastDelay, int siteDelay, int maximumAfter, int margin, int expected)
    {
        using var hub = new TestHub();
        var server = await OnAirAsync(hub);

        await hub.RunAsync(services => services.SetBroadcastAsync(server.Id, delayInSeconds: broadcastDelay));
        await hub.RunAsync(services =>
        {
            services.GetRequiredService<ILiveSettings>().Current.DelayInSeconds = siteDelay;

            return Task.CompletedTask;
        });
        await SaveAsync(hub, new ClipSettings
        {
            MaximumSecondsAfter = maximumAfter,
            AvailabilityMarginInSeconds = margin
        });

        var changed = await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().FindAsync(server.Id));
        var result = await RequestAsync(hub, changed!);

        Assert.AreEqual(expected, (result.Clip!.ReadyAtUtc - result.Clip.MomentAtUtc).TotalSeconds);
    }

    [TestMethod]
    public async Task TheAuthorDescribesAdjustsAndShowsTheClipAndNobodyElseDoes()
    {
        using var hub = new TestHub();
        var server = await OnAirAsync(hub);
        var id = (await RequestAsync(hub, server)).Clip!.Id;

        hub.Clock.Advance(TimeSpan.FromMinutes(5));
        await PrepareAsync(hub);

        var edit = new ClipEdit
        {
            Description = "  the best tank  ",
            SecondsBefore = 9999,
            SecondsAfter = 30,
            Published = true
        };

        Assert.AreEqual(CoreConsts.ClipNotFoundMessage, await ErrorAsync(hub, service => service.UpdateAsync(id, Other, edit)));
        Assert.AreEqual(CoreConsts.ClipNotFoundMessage, await ErrorAsync(hub, service => service.DeleteAsync(id, Other)));

        await Service(hub, service => service.UpdateAsync(id, Player, edit));

        var clip = await FindAsync(hub, id);
        var published = clip.PublishedAtUtc;

        Assert.AreEqual("the best tank", clip.Description);
        Assert.AreEqual(120, clip.SecondsBefore);
        Assert.AreEqual(30, clip.SecondsAfter);
        Assert.IsNotNull(published);
        Assert.AreEqual(1, (await PublishedAsync(hub)).Total);

        hub.Clock.Advance(TimeSpan.FromMinutes(1));
        await Service(hub, service => service.UpdateAsync(id, Player, edit));

        Assert.AreEqual(published, (await FindAsync(hub, id)).PublishedAtUtc);

        edit.Published = false;
        await Service(hub, service => service.UpdateAsync(id, Player, edit));

        Assert.AreEqual(0, (await PublishedAsync(hub)).Total);

        edit.SecondsBefore = 2;
        edit.SecondsAfter = 2;

        Assert.AreEqual(CoreConsts.ClipTooShortMessage, await ErrorAsync(hub, service => service.UpdateAsync(id, Player, edit)));

        await Service(hub, service => service.DeleteAsync(id, Player));

        Assert.AreEqual(0, await CountAsync(hub));
    }

    [TestMethod]
    public async Task TheAdministrationRemovesAClipAndTellsTheAuthorWhy()
    {
        using var hub = new TestHub();
        var server = await OnAirAsync(hub);
        var id = (await RequestAsync(hub, server)).Clip!.Id;

        await Service(hub, service => service.RemoveAsync(id, " offensive text "));

        var notification = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Notifications.SingleAsync());

        Assert.AreEqual(0, await CountAsync(hub));
        Assert.AreEqual("The administration removed your clip of {0}: {1}", notification.Text);
        Assert.AreEqual(CoreConsts.ClipNotFoundMessage, await ErrorAsync(hub, service => service.RemoveAsync(id, null)));
    }

    [TestMethod]
    public async Task TheCameraIsTakenOnlyFromTheServerOfTheClip()
    {
        using var hub = new TestHub();
        var server = await OnAirAsync(hub);
        var another = (await hub.CreateServerAsync("Another")).Server;
        var id = (await RequestAsync(hub, server)).Clip!.Id;

        CameraStretch[] stretches = [new(Other, -45, 15), new(1, -45, 15), new(Player, 10, 10)];

        var refused = await hub.RunAsync(services => services.GetRequiredService<IClipService>().SetCameraAsync(another, id, stretches));
        var before = ClipTimeline.Camera(await FindAsync(hub, id));
        var accepted = await hub.RunAsync(services => services.GetRequiredService<IClipService>().SetCameraAsync(server, id, stretches));
        var after = ClipTimeline.Camera(await FindAsync(hub, id));

        Assert.IsFalse(refused);
        Assert.IsEmpty(before);
        Assert.IsTrue(accepted);
        Assert.AreEqual(Other, after.Single().CommunityId);
        Assert.AreEqual(60, after.Single().Seconds);
    }

    [TestMethod]
    public async Task ABroadcastKeepsOneMarkForEachTimeTheStreamOpens()
    {
        using var hub = new TestHub();
        var server = (await hub.CreateServerAsync()).Server;
        var start = hub.Clock.UtcNow;

        await hub.RunAsync(services => services.OnAirAsync(server, start, -12.4));
        await hub.RunAsync(services => services.OnAirAsync(server, start.AddMilliseconds(300), -12.1));
        await hub.RunAsync(services => services.OnAirAsync(server, start.AddMinutes(10), 570));
        await hub.RunAsync(services => services.OnAirAsync(server, start.AddMinutes(10), 590));

        var broadcast = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Broadcasts.Include(item => item.Marks).SingleAsync());

        Assert.AreEqual("Test Server", broadcast.ServerName);
        CollectionAssert.AreEqual(new[] { -12.4, 590 }, broadcast.Marks.OrderBy(mark => mark.CapturedAtUtc).Select(mark => mark.PositionInSeconds).ToArray());
    }

    [TestMethod]
    public async Task TheClipsOfARemovedServerStay()
    {
        using var hub = new TestHub();
        var server = await OnAirAsync(hub);
        var id = (await RequestAsync(hub, server)).Clip!.Id;

        var deleted = await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().DeleteAsync(server.Id));

        hub.Clock.Advance(TimeSpan.FromMinutes(5));
        await PrepareAsync(hub);

        var clip = await FindAsync(hub, id);

        Assert.IsTrue(deleted);
        Assert.IsNull(clip.Broadcast.GameServerId);
        Assert.AreEqual("Test Server", clip.Broadcast.ServerName);
        Assert.IsTrue(clip.Prepared);
    }

    [TestMethod]
    public async Task TheListsFindAClipByPlayerPlaceAndDescription()
    {
        using var hub = new TestHub();
        var server = await OnAirAsync(hub);

        await RequestAsync(hub, server, description: "double boom");
        await RequestAsync(hub, server, Other);

        Assert.AreEqual(2, (await SearchAsync(hub, null)).Total);
        Assert.AreEqual(1, (await SearchAsync(hub, "BOOM")).Total);
        Assert.AreEqual(1, (await SearchAsync(hub, Other.ToString())).Total);
        Assert.AreEqual(2, (await SearchAsync(hub, "mercy")).Total);
        Assert.AreEqual(2, (await SearchAsync(hub, "sewers")).Total);
        Assert.AreEqual(0, (await SearchAsync(hub, "nothing")).Total);
        Assert.AreEqual(1, (await hub.RunAsync(services => services.GetRequiredService<IClipService>().OfPlayerAsync(Player, 1, 10))).Total);
        Assert.AreEqual(0, (await hub.RunAsync(services => services.GetRequiredService<IClipService>().PublishedOfPlayerAsync(Player, 1, 10))).Total);
    }

    [TestMethod]
    public void TheSettingsStayWithinTheirLimits()
    {
        var settings = new ClipSettings
        {
            SecondsBefore = 500,
            SecondsAfter = 500,
            MaximumSecondsBefore = 90,
            MaximumSecondsAfter = 9999,
            CooldownInSeconds = -1,
            MaximumPerMatch = 9999,
            AvailabilityMarginInSeconds = -5
        };

        settings.Normalize();

        Assert.AreEqual(90, settings.SecondsBefore);
        Assert.AreEqual(300, settings.SecondsAfter);
        Assert.AreEqual(90, settings.MaximumSecondsBefore);
        Assert.AreEqual(300, settings.MaximumSecondsAfter);
        Assert.AreEqual(0, settings.CooldownInSeconds);
        Assert.AreEqual(100, settings.MaximumPerMatch);
        Assert.AreEqual(0, settings.AvailabilityMarginInSeconds);
    }

    private static async Task<GameServer> OnAirAsync(TestHub hub)
    {
        var credentials = await hub.CreateServerAsync();

        await hub.RunAsync(async services =>
        {
            await services.OnAirAsync(credentials.Server, hub.Clock.UtcNow.AddSeconds(-300), 0);
            services.Play(credentials.Server, (Player, "Player", LiveTeam.Survivor), (Other, "Other", LiveTeam.Infected), (Watcher, "Watcher", LiveTeam.Spectator));
        });

        return credentials.Server;
    }

    private static Task<ClipRequestResult> RequestAsync(TestHub hub, GameServer server, long communityId = Player, LiveTeam team = LiveTeam.Survivor, string? description = null)
    {
        var command = new ClipCommand
        {
            CommunityId = communityId,
            Name = "Player",
            Team = team,
            Description = description
        };

        return hub.RunAsync(services => services.GetRequiredService<IClipService>().RequestAsync(server, command));
    }

    private static Task SayAsync(TestHub hub, GameServer server, string text)
    {
        return hub.RunAsync(services =>
        {
            services.GetRequiredService<ILiveServerStore>().For(server.Id).AddMessage(new ChatMessageCommand
            {
                CommunityId = Other.ToString(),
                Name = "Other",
                Team = LiveTeam.Infected,
                Public = true,
                Message = text
            });

            return Task.CompletedTask;
        });
    }

    private static Task SaveAsync(TestHub hub, ClipSettings settings)
    {
        return hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(settings));
    }

    private static Task<int> PrepareAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<IClipService>().PrepareAsync());
    }

    private static async Task<Clip> FindAsync(TestHub hub, int id)
    {
        return (await hub.RunAsync(services => services.GetRequiredService<IClipService>().FindAsync(id)))!;
    }

    private static Task<int> CountAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Clips.CountAsync());
    }

    private static Task<L4D2PlayStats.Hub.Core.Infrastructure.Models.Page<Clip>> PublishedAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<IClipService>().PublishedPageAsync(PlayerSearch.Of(null), 1, 10));
    }

    private static Task<L4D2PlayStats.Hub.Core.Infrastructure.Models.Page<Clip>> SearchAsync(TestHub hub, string? text)
    {
        return hub.RunAsync(services => services.GetRequiredService<IClipService>().PageAsync(PlayerSearch.Of(text), 1, 10));
    }

    private static Task Service(TestHub hub, Func<IClipService, Task> action)
    {
        return hub.RunAsync(services => action(services.GetRequiredService<IClipService>()));
    }

    private static async Task<string> ErrorAsync(TestHub hub, Func<IClipService, Task> action)
    {
        var exception = await Assert.ThrowsExactlyAsync<ClipException>(() => Service(hub, action));

        return exception.Message;
    }
}
