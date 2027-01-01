using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Core.Queries;

[TestClass]
public class MatchVideoQueryTests
{
    private const string OtherVideo = "aaaaaaaaaaa";

    private static readonly DateTime Night = new(2026, 11, 14, 21, 0, 0);
    private static readonly DateTime OnAir = new(2026, 11, 15, 0, 0, 0, DateTimeKind.Utc);

    [TestMethod]
    public async Task EachMatchOfABroadcastOpensTheVideoWhereItStarts()
    {
        using var hub = new TestHub();
        var server = (await hub.CreateServerAsync()).Server;

        await PlayAsync(hub, server, "c2m1_highway", Night, OnAir.AddMinutes(10));
        await PlayAsync(hub, server, "c8m1_apartment", Night.AddHours(1), OnAir.AddMinutes(70));
        await BroadcastAsync(hub, server, OnAir.AddHours(2), (OnAir, 12.7));

        var starts = (await FindAsync(hub)).Select(video => video.StartInSeconds).Order().ToList();

        CollectionAssert.AreEqual(new[] { 607, 4207 }, starts);
        Assert.IsTrue((await FindAsync(hub)).All(video => video.VideoId == BroadcastSamples.Video));
    }

    [TestMethod]
    public async Task ThePauseOfTheFirstHalfDoesNotMoveTheStart()
    {
        using var hub = new TestHub();
        var server = (await hub.CreateServerAsync()).Server;
        var start = OnAir.AddMinutes(10);
        var map = Map("c2m1_highway", Night, start.AddSeconds(90));
        var firstHalf = map.Statistics.Halves[0].RoundHalf!;

        // As the plugin writes it: the start of the half goes forward by the 90 seconds of the pause.
        firstHalf.StartTimePause = start.AddMinutes(3);
        firstHalf.StopTimePause = start.AddMinutes(3).AddSeconds(90);

        await hub.UploadAsync(server, map);
        await BroadcastAsync(hub, server, OnAir.AddHours(1), (OnAir, 0));

        Assert.AreEqual(595, (await FindAsync(hub)).Single().StartInSeconds);
    }

    [TestMethod]
    public async Task AMatchThatWasNotBroadcastHasNoVideo()
    {
        using var hub = new TestHub();
        var server = (await hub.CreateServerAsync()).Server;
        var another = (await hub.CreateServerAsync("Another")).Server;

        await PlayAsync(hub, server, "c2m1_highway", Night, OnAir.AddMinutes(10));
        await BroadcastAsync(hub, another, OnAir.AddHours(2), (OnAir, 0));
        await BroadcastAsync(hub, server, OnAir.AddMinutes(9), (OnAir.AddHours(-1), 0));
        await BroadcastAsync(hub, server, OnAir.AddHours(6), OtherVideo, (OnAir.AddHours(5), 0));

        Assert.IsEmpty(await FindAsync(hub));
    }

    [TestMethod]
    public async Task ABroadcastThatStartedAfterTheMatchOpensAtItsBeginning()
    {
        using var hub = new TestHub();
        var server = (await hub.CreateServerAsync()).Server;

        await PlayAsync(hub, server, "c2m1_highway", Night, OnAir.AddMinutes(-5));
        await BroadcastAsync(hub, server, OnAir.AddHours(1), OtherVideo, (OnAir.AddMinutes(8), 0));
        await BroadcastAsync(hub, server, OnAir.AddMinutes(5), (OnAir, 2));

        var video = (await FindAsync(hub)).Single();

        Assert.AreEqual(BroadcastSamples.Video, video.VideoId);
        Assert.AreEqual(0, video.StartInSeconds);
    }

    [TestMethod]
    public async Task AfterAFailureOfTheStreamTheMatchUsesTheNewPosition()
    {
        using var hub = new TestHub();
        var server = (await hub.CreateServerAsync()).Server;

        await PlayAsync(hub, server, "c2m1_highway", Night, OnAir.AddMinutes(10));
        await BroadcastAsync(hub, server, OnAir.AddHours(1), (OnAir, 0), (OnAir.AddMinutes(9), 500));

        Assert.AreEqual(555, (await FindAsync(hub)).Single().StartInSeconds);
    }

    [TestMethod]
    public async Task TheSettingsMoveTheStartAndTurnTheVideosOff()
    {
        using var hub = new TestHub();
        var server = (await hub.CreateServerAsync()).Server;

        await PlayAsync(hub, server, "c2m1_highway", Night, OnAir.AddMinutes(10));
        await BroadcastAsync(hub, server, OnAir.AddHours(1), (OnAir, 0));
        await SaveAsync(hub, new BroadcastSettings
        {
            MatchVideoLeadInSeconds = 20,
            PositionAdjustmentInSeconds = 3
        });

        var moved = await FindAsync(hub);

        await SaveAsync(hub, new BroadcastSettings { MatchVideosShown = false });

        Assert.AreEqual(583, moved.Single().StartInSeconds);
        Assert.IsEmpty(await FindAsync(hub));
    }

    [TestMethod]
    public void TheSettingsStayWithinTheirLimits()
    {
        var settings = new BroadcastSettings
        {
            MatchVideoLeadInSeconds = -1,
            PositionAdjustmentInSeconds = -900
        };

        settings.Normalize();

        Assert.AreEqual(0, settings.MatchVideoLeadInSeconds);
        Assert.AreEqual(-60, settings.PositionAdjustmentInSeconds);
    }

    [TestMethod]
    public async Task TheBroadcastKeepsUntilWhenItHasTheGame()
    {
        using var hub = new TestHub();
        var server = (await hub.CreateServerAsync()).Server;
        var capturedAt = hub.Clock.UtcNow.AddMinutes(-5);

        server.BroadcastDelayInSeconds = 90;

        await hub.RunAsync(services => services.OnAirAsync(server, capturedAt, 0));
        var first = await SingleAsync(hub);

        hub.Clock.Advance(TimeSpan.FromSeconds(20));
        await hub.RunAsync(services => services.OnAirAsync(server, capturedAt, 0));
        var second = await SingleAsync(hub);

        Assert.AreEqual(hub.Clock.UtcNow.AddSeconds(-110), first.RecordedUntilUtc);
        Assert.AreEqual(hub.Clock.UtcNow.AddSeconds(-90), second.RecordedUntilUtc);
        Assert.AreEqual(first.Id, second.Id);
    }

    [TestMethod]
    public async Task ABroadcastKeepsNoMoreMarksThanTheLimit()
    {
        using var hub = new TestHub();
        var server = (await hub.CreateServerAsync()).Server;
        var marks = Enumerable.Range(0, CoreConsts.BroadcastMaxMarks).Select(minute => (OnAir.AddMinutes(minute), 0.0)).ToArray();

        await BroadcastAsync(hub, server, OnAir, marks);
        await hub.RunAsync(services => services.OnAirAsync(server, OnAir.AddMinutes(CoreConsts.BroadcastMaxMarks), 0));
        var kept = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Broadcasts.SelectMany(broadcast => broadcast.Marks).CountAsync());

        Assert.AreEqual(CoreConsts.BroadcastMaxMarks, kept);
    }

    private static StatisticsBuilder Map(string map, DateTime night, DateTime startUtc)
    {
        var builder = StatisticsBuilder.Map(map, night, 1, 300, 200);

        builder.Statistics.Halves[0].RoundHalf!.StartTime = startUtc;
        builder.Statistics.Halves[0].RoundHalf!.StartTimePause = null;
        builder.Statistics.Halves[0].RoundHalf!.StopTimePause = null;

        return builder.Lasting(TimeSpan.FromMinutes(15));
    }

    private static Task PlayAsync(TestHub hub, GameServer server, string map, DateTime night, DateTime startUtc)
    {
        return hub.UploadAsync(server, Map(map, night, startUtc));
    }

    private static Task BroadcastAsync(TestHub hub, GameServer server, DateTime recordedUntil, params (DateTime CapturedAt, double Position)[] marks)
    {
        return BroadcastAsync(hub, server, recordedUntil, BroadcastSamples.Video, marks);
    }

    private static Task BroadcastAsync(TestHub hub, GameServer server, DateTime recordedUntil, string video, params (DateTime CapturedAt, double Position)[] marks)
    {
        return hub.RunAsync(async services =>
        {
            var dbContext = services.GetRequiredService<HubDbContext>();

            dbContext.Broadcasts.Add(new Broadcast
            {
                GameServerId = server.Id,
                ServerName = server.Name,
                VideoId = video,
                CreatedAtUtc = marks[0].CapturedAt,
                RecordedUntilUtc = recordedUntil,
                Marks =
                [
                    .. marks.Select(mark => new BroadcastMark
                    {
                        CapturedAtUtc = mark.CapturedAt,
                        PositionInSeconds = mark.Position
                    })
                ]
            });

            await dbContext.SaveChangesAsync();
        });
    }

    private static Task<List<MatchVideo>> FindAsync(TestHub hub)
    {
        return hub.RunAsync(async services =>
        {
            var matches = await services.GetRequiredService<IMatchQuery>().ListAsync(new MatchFilter());
            var videos = await services.GetRequiredService<IMatchVideoQuery>().FindAsync(matches.Items);

            return videos.Values.ToList();
        });
    }

    private static Task<Broadcast> SingleAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Broadcasts.AsNoTracking().SingleAsync());
    }

    private static Task SaveAsync(TestHub hub, BroadcastSettings settings)
    {
        return hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(settings));
    }
}
