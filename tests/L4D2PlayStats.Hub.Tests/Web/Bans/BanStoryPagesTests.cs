using System.Net;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Abandons;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Enums;
using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts;
using L4D2PlayStats.Hub.Core.Modules.Incidents;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Enums;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Models;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Bans;

[TestClass]
public class BanStoryPagesTests
{
    private const long Alice = 76561198000000001;
    private const long Bob = 76561198000000002;
    private static readonly DateTime Moment = DateTime.UtcNow.AddHours(-2);

    [TestMethod]
    public async Task ABanOfAnAbandonShowsWhatHappenedAndTheMomentInTheBroadcast()
    {
        using var factory = await CreateAsync();

        await factory.RunAsync(services => BroadcastAsync(services, BroadcastSamples.Video, Moment.AddMinutes(-20), Moment.AddMinutes(40)));

        var banId = await factory.RunAsync(services => AbandonAsync(services, Moment));

        using var visitor = factory.Client();

        var list = await ReadAsync(visitor, "/bans");
        var page = await ReadAsync(visitor, $"/bans/{banId}");

        Assert.Contains($"href=\"/bans/{banId}\"", list);
        Assert.Contains($"watch?v={BroadcastSamples.Video}&t=", list);
        Assert.Contains("Broadcast at 19:", list);
        Assert.Contains("Alice left the server in the middle of the match and did not come back within the time of the rules.", page);
        Assert.Contains("-150 XP · 2 days", page);
        Assert.Contains("First time", page);
        Assert.Contains("clip-player-config", page);
        Assert.DoesNotContain("was not being broadcast", page);
    }

    [TestMethod]
    public async Task AMomentOutsideTheBroadcastOrWithTheClipsOffHasNoVideo()
    {
        using var factory = await CreateAsync();

        await factory.RunAsync(services => BroadcastAsync(services, "earlierLive", Moment.AddMinutes(-60), Moment.AddMinutes(-10)));
        await factory.RunAsync(services => BroadcastAsync(services, "laterLive00", Moment.AddMinutes(10), Moment.AddMinutes(60)));

        var banId = await factory.RunAsync(services => AbandonAsync(services, Moment));

        using var visitor = factory.Client();

        var before = await ReadAsync(visitor, $"/bans/{banId}");

        await factory.RunAsync(services => BroadcastAsync(services, BroadcastSamples.Video, Moment.AddMinutes(-5), Moment.AddMinutes(5)));

        var shown = await ReadAsync(visitor, $"/bans/{banId}");

        await factory.SaveAsync(new ModuleSettings { Ranking = true, Bans = true, Abandons = true, Clips = false });

        var off = await ReadAsync(visitor, $"/bans/{banId}");

        Assert.Contains("The match was not being broadcast, so there is no video of the moment.", before);
        Assert.DoesNotContain("clip-player-config", before);
        Assert.Contains("clip-player-config", shown);
        Assert.DoesNotContain("clip-player-config", off);
    }

    [TestMethod]
    public async Task ABanOfFriendlyFireSaysWhoWasHitButNotTheChat()
    {
        using var factory = await CreateAsync();

        var banId = await factory.RunAsync(async services =>
        {
            var details = new IncidentDetails
            {
                Damage = 32,
                BlockedHits = 4,
                Hits = [new IncidentHit { CommunityId = Bob.ToString(), Name = "Bob", Damage = 20 }, new IncidentHit { CommunityId = Bob.ToString(), Name = "Bob", Damage = 12 }],
                Chat = [new IncidentChatLine { Name = "Bob", Text = "private words" }]
            };

            var dbContext = services.GetRequiredService<HubDbContext>();
            var incident = new Incident
            {
                CommunityId = Alice,
                GameServerId = await ServerAsync(dbContext),
                Kind = IncidentKind.TeamDamage,
                Status = PenaltyStatus.Applied,
                HappenedAtUtc = Moment,
                CreatedAtUtc = Moment,
                Details = JsonSerializer.Serialize(details),
                Step = 3,
                Points = 500,
                BanInHours = 168
            };

            dbContext.Incidents.Add(incident);
            await dbContext.SaveChangesAsync();

            return await BanAsync(dbContext, ban => ban.IncidentId = incident.Id);
        });

        using var visitor = factory.Client();

        var page = await ReadAsync(visitor, $"/bans/{banId}");

        Assert.Contains("Alice did 32 of damage to teammates in the same round", page);
        Assert.Contains("Who was hit, and the damage taken: Bob 32.", page);
        Assert.Contains("the player hit the team 4 more times", page);
        Assert.Contains("Third time or more", page);
        Assert.DoesNotContain("private words", page);
    }

    [TestMethod]
    public async Task OnlyAPublishedRequestIsShownOnTheBan()
    {
        using var factory = await CreateAsync();

        var hidden = await factory.RunAsync(services => ReportAsync(services, null));
        var published = await factory.RunAsync(services => ReportAsync(services, Moment));

        using var visitor = factory.Client();

        var secret = await ReadAsync(visitor, $"/bans/{hidden}");
        var open = await ReadAsync(visitor, $"/bans/{published}");

        Assert.DoesNotContain("He blocked the door", secret);
        Assert.DoesNotContain("/bans/requests/", secret);
        Assert.Contains("He blocked the door", open);
        Assert.Contains("See the request and the votes", open);
    }

    [TestMethod]
    public async Task ABanThatEndedOrThatIsNotOfTheServersIsOnlyForThePlayerAndTheAdministration()
    {
        using var factory = await CreateAsync();

        var ended = await factory.RunAsync(services => BanAsync(services.GetRequiredService<HubDbContext>(), ban => ban.EndsAtUtc = DateTime.UtcNow.AddMinutes(-1)));
        var chat = await factory.RunAsync(services => BanAsync(services.GetRequiredService<HubDbContext>(), ban => ban.Scopes = BanScopes.SiteChat));

        using var visitor = factory.Client();
        using var other = factory.Client(Bob);
        using var player = factory.Client(Alice);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        foreach (var address in new[] { $"/bans/{ended}", $"/bans/{chat}" })
        {
            Assert.AreEqual(HttpStatusCode.NotFound, (await visitor.GetAsync(address)).StatusCode);
            Assert.AreEqual(HttpStatusCode.NotFound, (await other.GetAsync(address)).StatusCode);
            Assert.AreEqual(HttpStatusCode.OK, (await player.GetAsync(address)).StatusCode);
            Assert.AreEqual(HttpStatusCode.OK, (await administrator.GetAsync(address)).StatusCode);
        }

        Assert.Contains("This ban is over.", await ReadAsync(player, $"/bans/{ended}"));
        Assert.Contains($"/bans/{chat}", await ReadAsync(player, "/bans"));
        Assert.DoesNotContain($"/bans/{chat}", await ReadAsync(other, "/bans"));
        Assert.AreEqual(HttpStatusCode.NotFound, (await visitor.GetAsync("/bans/999")).StatusCode);
    }

    private static async Task<HubWebFactory> CreateAsync()
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, Bans = true, BanRequests = true, Abandons = true, Incidents = true, Clips = true });
        await factory.CreateServerAsync();

        return factory;
    }

    private static async Task<string> ReadAsync(HttpClient client, string address)
    {
        return WebUtility.HtmlDecode(await client.GetStringAsync(address));
    }

    private static Task<int> ServerAsync(HubDbContext dbContext)
    {
        return dbContext.GameServers.Select(server => server.Id).FirstAsync();
    }

    private static async Task<int> BroadcastAsync(IServiceProvider services, string videoId, DateTime from, DateTime until)
    {
        var dbContext = services.GetRequiredService<HubDbContext>();
        var broadcast = new Broadcast
        {
            GameServerId = await ServerAsync(dbContext),
            ServerName = "Server",
            VideoId = videoId,
            CreatedAtUtc = from,
            RecordedUntilUtc = until,
            Marks =
            [
                new BroadcastMark
                {
                    CapturedAtUtc = from,
                    PositionInSeconds = 0
                }
            ]
        };

        dbContext.Broadcasts.Add(broadcast);
        await dbContext.SaveChangesAsync();

        return broadcast.Id;
    }

    private static async Task<int> AbandonAsync(IServiceProvider services, DateTime leftAt)
    {
        var dbContext = services.GetRequiredService<HubDbContext>();
        var abandon = new Abandon
        {
            CommunityId = Alice,
            GameServerId = await ServerAsync(dbContext),
            Map = "c2m3_coaster",
            Kind = AbandonKind.Quit,
            Status = PenaltyStatus.Applied,
            LeftAtUtc = leftAt,
            CreatedAtUtc = leftAt,
            Step = 1,
            Points = 150,
            BanInHours = 48
        };

        dbContext.Abandons.Add(abandon);
        await dbContext.SaveChangesAsync();

        return await BanAsync(dbContext, ban => ban.AbandonId = abandon.Id);
    }

    private static async Task<int> ReportAsync(IServiceProvider services, DateTime? publishedAt)
    {
        var dbContext = services.GetRequiredService<HubDbContext>();
        var report = new BanReport
        {
            CommunityId = Alice,
            Reason = "He blocked the door",
            RequestedBy = Bob,
            Status = BanReportStatus.Banned,
            CreatedAtUtc = Moment,
            PublishedAtUtc = publishedAt
        };

        dbContext.Set<BanReport>().Add(report);
        await dbContext.SaveChangesAsync();

        return await BanAsync(dbContext, ban => ban.ReportId = report.Id);
    }

    private static async Task<int> BanAsync(HubDbContext dbContext, Action<Ban> change)
    {
        var ban = new Ban
        {
            CommunityId = Alice,
            Name = "Alice",
            Reason = "Reason of the ban",
            Scopes = BanScopes.Servers,
            CreatedAtUtc = Moment,
            EndsAtUtc = DateTime.UtcNow.AddDays(2)
        };

        change(ban);
        dbContext.Set<Ban>().Add(ban);
        await dbContext.SaveChangesAsync();

        return ban.Id;
    }
}
