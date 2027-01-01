using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Abandons;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Enums;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Models;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;
using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Punishments;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Enums;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core.Abandons;

[TestClass]
public class AbandonServiceTests
{
    private const long Player = StatisticsBuilder.PlayerA1;
    private const long Substitute = 76561198000000777;
    private const long Other = 76561198000000888;
    private const string Reason = "Abandoned the match";

    private static readonly BanActor Admin = new(76561198000000001, "Admin");
    private static readonly DateTime Night = new(2026, 11, 14, 21, 0, 0, DateTimeKind.Utc);

    [TestMethod]
    public async Task EachAbandonCostsMoreUntilTheThirdStep()
    {
        using var hub = await HubAsync();
        var server = await ServerAsync(hub);
        var expected = new[] { (1, 150, 48), (2, 300, 72), (3, 500, 168), (3, 500, 168) };

        foreach (var (step, points, hours) in expected)
        {
            var result = await ReportAsync(hub, server);
            var ban = (await BansAsync(hub)).Last();
            var punishment = (await PunishmentsAsync(hub)).Last();

            Assert.AreEqual(PenaltyOutcome.Applied, result.Outcome);
            Assert.AreEqual(step, result.Abandon!.Step);
            Assert.AreEqual(points, punishment.Points);
            Assert.AreEqual(Reason, punishment.Reason);
            Assert.AreEqual(result.Abandon.Id, punishment.AbandonId);
            Assert.AreEqual(hub.Clock.UtcNow.AddHours(hours), ban.EndsAtUtc);
            Assert.AreEqual(BanScopes.Servers, ban.Scopes);
            Assert.AreEqual(BanOrigin.AutomaticRule, ban.Origin());

            hub.Clock.Advance(TimeSpan.FromHours(hours + 1));
        }
    }

    [TestMethod]
    [DataRow(29, 2)]
    [DataRow(30, 1)]
    public async Task TheCountStartsOverAfterTheDaysWithoutAnAbandon(int days, int step)
    {
        using var hub = await HubAsync();
        var server = await ServerAsync(hub);

        await ReportAsync(hub, server);
        hub.Clock.Advance(TimeSpan.FromDays(days));

        Assert.AreEqual(step, (await ReportAsync(hub, server)).Abandon!.Step);
    }

    [TestMethod]
    public async Task TheAbandonsOfEveryServerCountTogetherAndTheOnesOfOthersDoNot()
    {
        using var hub = await HubAsync();
        var first = await ServerAsync(hub);
        var second = await ServerAsync(hub, "Another Server");

        await ReportAsync(hub, first);
        await ReportAsync(hub, first, Other);
        hub.Clock.Advance(TimeSpan.FromDays(2));

        Assert.AreEqual(2, (await ReportAsync(hub, second)).Abandon!.Step);
    }

    [TestMethod]
    public async Task WhileOnlyRecordingNobodyIsPunishedAndNothingCountsLater()
    {
        using var hub = await HubAsync(new AbandonSettings());
        var server = await ServerAsync(hub);

        var first = await ReportAsync(hub, server);
        hub.Clock.Advance(TimeSpan.FromHours(1));
        var second = await ReportAsync(hub, server);

        Assert.AreEqual(PenaltyOutcome.Recorded, first.Outcome);
        Assert.AreEqual(2, second.Abandon!.Step);
        Assert.AreEqual(300, second.Abandon.Points);
        Assert.IsEmpty(await BansAsync(hub));
        Assert.IsEmpty(await PunishmentsAsync(hub));

        await SaveAsync(hub, new AbandonSettings { Mode = PenaltyMode.Apply });
        hub.Clock.Advance(TimeSpan.FromHours(1));

        Assert.AreEqual(1, (await ReportAsync(hub, server)).Abandon!.Step);
    }

    [TestMethod]
    public async Task TheSameAbandonSentTwiceIsPunishedOnce()
    {
        using var hub = await HubAsync();
        var server = await ServerAsync(hub);

        var first = await ReportAsync(hub, server, secondsAgo: 300);
        hub.Clock.Advance(TimeSpan.FromSeconds(61));
        var again = await ReportAsync(hub, server, secondsAgo: 360);

        Assert.AreEqual(PenaltyOutcome.Repeated, again.Outcome);
        Assert.AreEqual(first.Abandon!.Id, again.Abandon!.Id);
        Assert.HasCount(1, await BansAsync(hub));
        Assert.HasCount(1, await PunishmentsAsync(hub));
    }

    [TestMethod]
    public async Task TheSameAbandonSentAtTheSameTimeIsPunishedOnce()
    {
        using var hub = await HubAsync();
        var server = await ServerAsync(hub);

        await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => ReportAsync(hub, server)));

        Assert.HasCount(1, await BansAsync(hub));
        Assert.HasCount(1, await PunishmentsAsync(hub));
    }

    [TestMethod]
    public async Task WhoWasAlreadyBannedCouldNotComeBackAndIsNotPunished()
    {
        using var hub = await HubAsync();
        var server = await ServerAsync(hub);

        await hub.RunAsync(services => services.GetRequiredService<IBanService>().AddAsync(new BanRequest(Player, null, null, "Cheating"), Admin));

        var result = await ReportAsync(hub, server);

        Assert.AreEqual(PenaltyOutcome.Excused, result.Outcome);
        Assert.IsNull(result.Abandon);
        Assert.IsEmpty(await PunishmentsAsync(hub));
        Assert.HasCount(1, await BansAsync(hub));
    }

    [TestMethod]
    public async Task ABanFromTheChatOfTheSiteDoesNotExcuseAnAbandon()
    {
        using var hub = await HubAsync();
        var server = await ServerAsync(hub);

        await hub.RunAsync(services => services.GetRequiredService<IBanService>().AddAsync(new BanRequest(Player, null, null, "Spam") { Scopes = BanScopes.SiteChat }, Admin));

        Assert.AreEqual(PenaltyOutcome.Applied, (await ReportAsync(hub, server)).Outcome);
        Assert.HasCount(2, await BansAsync(hub));
    }

    [TestMethod]
    public async Task UndoingAnAbandonGivesEverythingBackAndStopsItFromCounting()
    {
        using var hub = await HubAsync();
        var server = await ServerAsync(hub);
        var abandon = (await ReportAsync(hub, server)).Abandon!;

        Assert.IsTrue(await UndoAsync(hub, abandon.Id));
        Assert.IsFalse(await UndoAsync(hub, abandon.Id));

        var ban = (await BansAsync(hub)).Single();
        var punishment = (await PunishmentsAsync(hub)).Single();
        var undone = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Abandons.AsNoTracking().SingleAsync());

        Assert.AreEqual(BanStatus.Lifted, ban.Status(hub.Clock.UtcNow));
        Assert.AreEqual(PunishmentStatus.Revoked, punishment.Status);
        Assert.AreEqual(PenaltyStatus.Revoked, undone.Status);
        Assert.AreEqual("The server had a problem", undone.RevocationReason);
        Assert.AreEqual(Admin.CommunityId, undone.RevokedByCommunityId);

        hub.Clock.Advance(TimeSpan.FromDays(1));

        Assert.AreEqual(1, (await ReportAsync(hub, server)).Abandon!.Step);
    }

    [TestMethod]
    public async Task AStepWithoutPointsOrWithoutABanSkipsThatPart()
    {
        using var hub = await HubAsync(new AbandonSettings
        {
            Mode = PenaltyMode.Apply,
            FirstBanInHours = 0,
            SecondPoints = 0
        });

        var server = await ServerAsync(hub);

        await ReportAsync(hub, server);

        Assert.IsEmpty(await BansAsync(hub));
        Assert.HasCount(1, await PunishmentsAsync(hub));

        hub.Clock.Advance(TimeSpan.FromHours(1));
        await ReportAsync(hub, server);

        Assert.HasCount(1, await BansAsync(hub));
        Assert.HasCount(1, await PunishmentsAsync(hub));
    }

    [TestMethod]
    public async Task TheRageQuitOfTheSameMatchIsNotChargedTwice()
    {
        using var hub = await HubAsync();
        var server = await MatchWithARageQuitAsync(hub);
        var before = await RankedAsync(hub);

        hub.Clock.UtcNow = Night.AddMinutes(15);
        var abandon = (await ReportAsync(hub, server, secondsAgo: 300)).Abandon!;
        var after = await RankedAsync(hub);

        Assert.AreEqual(1, after.RageQuit);
        Assert.AreEqual(150, after.Punishment);
        Assert.AreEqual(before.Experience, after.Experience);

        await UndoAsync(hub, abandon.Id);

        Assert.AreEqual(before.Experience, (await RankedAsync(hub)).Experience);
    }

    [TestMethod]
    public async Task TheRageQuitOfAnotherMatchOrServerIsStillCharged()
    {
        using var hub = await HubAsync();
        var server = await MatchWithARageQuitAsync(hub);
        var another = await ServerAsync(hub, "Another Server");
        var before = await RankedAsync(hub);

        hub.Clock.UtcNow = Night.AddMinutes(15);
        await ReportAsync(hub, another, secondsAgo: 300);

        Assert.AreEqual(before.Experience - 150, (await RankedAsync(hub)).Experience);

        hub.Clock.UtcNow = Night.AddDays(3);
        await ReportAsync(hub, server);

        Assert.AreEqual(before.Experience - 150 - 300, (await RankedAsync(hub)).Experience);
    }

    [TestMethod]
    public async Task TheListIsSearchedAndPaged()
    {
        using var hub = await HubAsync();
        var server = await ServerAsync(hub);

        await ReportAsync(hub, server);
        await ReportAsync(hub, server, Other);

        var all = await PageAsync(hub, null);
        var found = await PageAsync(hub, Other.ToString());

        Assert.AreEqual(2, all.Count);
        Assert.AreEqual(Other, found.Single().CommunityId);
        Assert.AreEqual("Test Server", found.Single().GameServer!.Name);
    }

    [TestMethod]
    public void TheSettingsStayWithinTheirLimits()
    {
        var settings = new AbandonSettings
        {
            MinutesToReturn = 0,
            MinutesToReturnAfterConnectionLoss = -5,
            FirstPoints = -1,
            ThirdBanInHours = int.MaxValue,
            DaysToForget = 0,
            EndMatchPercentage = 10
        };

        settings.Normalize();

        Assert.AreEqual(1, settings.MinutesToReturn);
        Assert.AreEqual(1, settings.MinutesToReturnAfterConnectionLoss);
        Assert.AreEqual(0, settings.FirstPoints);
        Assert.AreEqual(8760, settings.ThirdBanInHours);
        Assert.AreEqual(1, settings.DaysToForget);
        Assert.AreEqual(51, settings.EndMatchPercentage);
    }

    private static async Task<TestHub> HubAsync(AbandonSettings? settings = null)
    {
        var hub = new TestHub();

        await SaveAsync(hub, settings ?? new AbandonSettings { Mode = PenaltyMode.Apply });

        return hub;
    }

    private static async Task<GameServer> ServerAsync(TestHub hub, string name = "Test Server")
    {
        var credentials = await hub.CreateServerAsync(name);

        return credentials.Server;
    }

    private static async Task<GameServer> MatchWithARageQuitAsync(TestHub hub)
    {
        var server = await ServerAsync(hub);

        await SaveAsync(hub, new RankingSettings { Win = 5000 });
        await hub.UploadAsync(server, StatisticsBuilder.Map("c5m1_waterfront", Night.AddHours(-10), 1, 300, 200));
        await hub.UploadAsync(server, StatisticsBuilder.Map("c5m2_park", Night.AddHours(-10).AddMinutes(15), 2, 900, 450));
        await hub.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", Night, 1, 300, 200));
        await hub.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", Night.AddMinutes(15), 2, 900, 450).WithSubstitute(Player, Substitute, "hard"));
        await hub.RunAsync(async services =>
        {
            var dbContext = services.GetRequiredService<HubDbContext>();
            var match = await dbContext.Matches.OrderBy(m => m.Id).LastAsync();

            match.StartedAtUtc = Night;
            match.EndedAtUtc = Night.AddMinutes(30);

            await dbContext.SaveChangesAsync();
        });

        return server;
    }

    private static Task<AbandonReportResult> ReportAsync(TestHub hub, GameServer server, long communityId = Player, int secondsAgo = 0)
    {
        var report = new AbandonReport
        {
            CommunityId = communityId,
            Name = "Player",
            Map = "c2m2_fairgrounds",
            Kind = AbandonKind.Quit,
            SecondsAgo = secondsAgo,
            Reason = Reason
        };

        return hub.RunAsync(services => services.GetRequiredService<IAbandonService>().ReportAsync(server, report));
    }

    private static Task<bool> UndoAsync(TestHub hub, int abandonId)
    {
        return hub.RunAsync(services => services.GetRequiredService<IAbandonService>().RevokeAsync(abandonId, "The server had a problem", Admin));
    }

    private static Task SaveAsync<T>(TestHub hub, T settings) where T : class, new()
    {
        return hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(settings));
    }

    private static async Task<IReadOnlyList<Abandon>> PageAsync(TestHub hub, string? search)
    {
        var page = await hub.RunAsync(services => services.GetRequiredService<IAbandonService>().PageAsync(PlayerSearch.Of(search), 1, 10));

        return [.. page.Items];
    }

    private static Task<List<Ban>> BansAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Set<Ban>().AsNoTracking().OrderBy(ban => ban.Id).ToListAsync());
    }

    private static Task<List<Punishment>> PunishmentsAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Punishments.AsNoTracking().OrderBy(punishment => punishment.Id).ToListAsync());
    }

    private static async Task<RankingPlayer> RankedAsync(TestHub hub)
    {
        var ranking = await hub.RunAsync(services => services.GetRequiredService<IRankingService>().AllTimeAsync());

        return ranking.Single(player => player.CommunityId == Player);
    }
}
