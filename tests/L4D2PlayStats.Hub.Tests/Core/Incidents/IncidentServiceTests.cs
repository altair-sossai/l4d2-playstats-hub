using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Incidents;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Enums;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Models;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Settings;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Punishments;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core.Incidents;

[TestClass]
public class IncidentServiceTests
{
    private const long Player = StatisticsBuilder.PlayerA1;
    private const long Other = 76561198000000888;
    private const string Reason = "Friendly fire";

    private static readonly BanActor Admin = new(76561198000000001, "Admin");

    [TestMethod]
    public async Task WhileOnlyRecordingTheFriendlyFirePunishesNobody()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub);
        var result = await ReportAsync(hub, server);
        var incident = await IncidentAsync(hub, result.Incident.Id);
        var details = incident.ReadDetails();

        Assert.AreEqual(PenaltyOutcome.Recorded, result.Outcome);
        Assert.AreEqual(PenaltyStatus.Recorded, incident.Status);
        Assert.AreEqual(30, details.Damage);
        Assert.AreEqual("pistol", details.Hits.Single().Weapon);
        Assert.IsNull(incident.ClipId);
        Assert.IsEmpty(await BansAsync(hub));
        Assert.IsEmpty(await PunishmentsAsync(hub));
    }

    [TestMethod]
    public async Task EachFriendlyFireAboveTheLimitCostsMore()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub);

        await ApplyAsync(hub);

        foreach (var (step, points, hours) in new[] { (1, 150, 48), (2, 300, 72), (3, 500, 168), (3, 500, 168) })
        {
            var result = await ReportAsync(hub, server);
            var bans = await BansAsync(hub);
            var punishments = await PunishmentsAsync(hub);
            var ban = bans.Last();
            var punishment = punishments.Last();

            Assert.AreEqual(PenaltyOutcome.Applied, result.Outcome);
            Assert.AreEqual(step, result.Incident.Step);
            Assert.AreEqual(points, punishment.Points);
            Assert.AreEqual(Reason, punishment.Reason);
            Assert.AreEqual(result.Incident.Id, punishment.IncidentId);
            Assert.AreEqual(result.Incident.Id, ban.IncidentId);
            Assert.AreEqual(hub.Clock.UtcNow.AddHours(hours), ban.EndsAtUtc);
            Assert.AreEqual(BanScopes.Servers, ban.Scopes);
            Assert.AreEqual(BanOrigin.AutomaticRule, ban.Origin());

            hub.Clock.Advance(TimeSpan.FromHours(hours + 1));
        }
    }

    [TestMethod]
    [DataRow(IncidentKind.Death)]
    [DataRow(IncidentKind.Fall)]
    public async Task ADeathIsNeverPunishedByItself(IncidentKind kind)
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub);

        await ApplyAsync(hub);

        Assert.AreEqual(PenaltyOutcome.Recorded, (await ReportAsync(hub, server, kind)).Outcome);
        Assert.IsEmpty(await BansAsync(hub));
        Assert.IsEmpty(await PunishmentsAsync(hub));
    }

    [TestMethod]
    public async Task AnAdministratorPunishesADeathOnceAndItsCountIsItsOwn()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub);

        await ApplyAsync(hub);
        await ReportAsync(hub, server);

        var death = (await ReportAsync(hub, server, IncidentKind.Death)).Incident;

        hub.Clock.Advance(TimeSpan.FromDays(3));

        var answers = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => PunishAsync(hub, death.Id)));
        var incident = await IncidentAsync(hub, death.Id);
        var bans = await BansAsync(hub);
        var ban = bans.Single(item => item.IncidentId == death.Id);

        Assert.AreEqual(1, answers.Count(done => done));
        Assert.AreEqual(PenaltyStatus.Applied, incident.Status);
        Assert.AreEqual(1, incident.Step);
        Assert.AreEqual(hub.Clock.UtcNow.AddHours(48), ban.EndsAtUtc);
        Assert.AreEqual(Admin.CommunityId, ban.CreatedByCommunityId);
        Assert.AreNotEqual(BanOrigin.AutomaticRule, ban.Origin());
        Assert.HasCount(2, await PunishmentsAsync(hub));
    }

    [TestMethod]
    public async Task DiscardingAnIncidentGivesEverythingBackAndStopsItFromCounting()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub);

        await ApplyAsync(hub);

        var id = (await ReportAsync(hub, server)).Incident.Id;

        Assert.IsTrue(await RevokeAsync(hub, id));
        Assert.IsFalse(await RevokeAsync(hub, id));
        Assert.IsFalse(await PunishAsync(hub, id));

        var incident = await IncidentAsync(hub, id);
        var bans = await BansAsync(hub);
        var punishments = await PunishmentsAsync(hub);

        Assert.AreEqual(PenaltyStatus.Revoked, incident.Status);
        Assert.AreEqual("It was an accident", incident.RevocationReason);
        Assert.AreEqual(BanStatus.Lifted, bans.Single().Status(hub.Clock.UtcNow));
        Assert.AreEqual(PunishmentStatus.Revoked, punishments.Single().Status);

        hub.Clock.Advance(TimeSpan.FromDays(1));

        Assert.AreEqual(1, (await ReportAsync(hub, server)).Incident.Step);
    }

    [TestMethod]
    public async Task TheSameIncidentSentAgainIsRecordedOnce()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub);

        await ApplyAsync(hub);

        var first = await ReportAsync(hub, server, secondsAgo: 15);
        hub.Clock.Advance(TimeSpan.FromSeconds(30));
        var again = await ReportAsync(hub, server, secondsAgo: 46);

        Assert.AreEqual(PenaltyOutcome.Repeated, again.Outcome);
        Assert.AreEqual(first.Incident.Id, again.Incident.Id);

        await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => ReportAsync(hub, server, communityId: Other)));

        Assert.HasCount(2, await BansAsync(hub));
    }

    [TestMethod]
    public async Task AnIncidentOnTheAirKeepsAClipOfItsMomentThatThePlayerIsNotTold()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub);

        await hub.RunAsync(services => services.OnAirAsync(server, hub.Clock.UtcNow, 300));

        var result = await ReportAsync(hub, server, IncidentKind.Death, 20);
        var clip = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Set<Clip>().AsNoTracking().SingleAsync());

        Assert.AreEqual(clip.Id, result.Incident.ClipId);
        Assert.IsTrue(clip.Automatic);
        Assert.IsNull(clip.PublishedAtUtc);
        Assert.AreEqual(Player, clip.CommunityId);
        Assert.AreEqual(hub.Clock.UtcNow.AddSeconds(-20), clip.MomentAtUtc);

        await SaveAsync(hub, new IncidentSettings { Clips = false });

        Assert.IsNull((await ReportAsync(hub, server, IncidentKind.Death, communityId: Other)).Incident.ClipId);
    }

    [TestMethod]
    public async Task TheFriendlyFireAndTheDeathsAreListedApart()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub);

        await ReportAsync(hub, server);
        await ReportAsync(hub, server, IncidentKind.Death);
        await ReportAsync(hub, server, IncidentKind.Fall, communityId: Other);

        var damage = await hub.RunAsync(services => services.GetRequiredService<IIncidentService>().TeamDamagePageAsync(PlayerSearch.Of(null), 1, 10));
        var deaths = await hub.RunAsync(services => services.GetRequiredService<IIncidentService>().DeathsPageAsync(PlayerSearch.Of(null), 1, 10));
        var found = await hub.RunAsync(services => services.GetRequiredService<IIncidentService>().DeathsPageAsync(PlayerSearch.Of(Other.ToString()), 1, 10));

        Assert.AreEqual(IncidentKind.TeamDamage, damage.Items.Single().Kind);
        Assert.HasCount(2, deaths.Items);
        Assert.AreEqual(IncidentKind.Fall, found.Items.Single().Kind);
    }

    [TestMethod]
    public void AScratchOfACommonInfectedAndATeammateAreNotAPush()
    {
        var details = new IncidentDetails
        {
            Contacts =
            [
                new IncidentContact { Seconds = -25, Action = IncidentAction.Stagger, What = "Charger" },
                new IncidentContact { Seconds = -3, Action = IncidentAction.Hit, What = "infected", Damage = 2 },
                new IncidentContact { Seconds = -1, Action = IncidentAction.Hit, What = "pistol", Damage = 10, Teammate = true }
            ]
        };

        var pushed = new IncidentDetails
        {
            Contacts = [new IncidentContact { Seconds = -4, Action = IncidentAction.Grab, What = "Jockey" }]
        };

        Assert.IsNull(details.LastPush());
        Assert.AreEqual("Jockey", pushed.LastPush()!.What);
    }

    [TestMethod]
    public void TheSettingsStayWithinTheirLimits()
    {
        var settings = new IncidentSettings
        {
            DamageToStop = 0,
            DamageToWarn = 40,
            FirstPoints = -1
        };

        settings.Normalize();

        Assert.AreEqual(1, settings.DamageToStop);
        Assert.AreEqual(1, settings.DamageToWarn);
        Assert.AreEqual(0, settings.FirstPoints);
    }

    private static async Task<GameServer> ServerAsync(TestHub hub)
    {
        await SaveAsync(hub, new ModuleSettings { Incidents = true, Bans = true, Clips = true });

        var credentials = await hub.CreateServerAsync();

        return credentials.Server;
    }

    private static Task ApplyAsync(TestHub hub)
    {
        return SaveAsync(hub, new IncidentSettings { TeamDamageMode = PenaltyMode.Apply });
    }

    private static Task SaveAsync<T>(TestHub hub, T settings) where T : class, new()
    {
        return hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(settings));
    }

    private static Task<IncidentReportResult> ReportAsync(TestHub hub, GameServer server, IncidentKind kind = IncidentKind.TeamDamage, int secondsAgo = 15, long communityId = Player)
    {
        var report = new IncidentReport
        {
            CommunityId = communityId,
            Name = "Player One",
            Map = "c2m2_fairgrounds",
            Kind = kind,
            SecondsAgo = secondsAgo,
            Reason = Reason,
            Details = new IncidentDetails
            {
                Damage = 30,
                Hits = [new IncidentHit { CommunityId = Other.ToString(), Name = "Teammate", Weapon = "pistol", Damage = 30 }]
            }
        };

        return hub.RunAsync(services => services.GetRequiredService<IIncidentService>().ReportAsync(server, report));
    }

    private static Task<bool> PunishAsync(TestHub hub, int incidentId)
    {
        return hub.RunAsync(services => services.GetRequiredService<IIncidentService>().PunishAsync(incidentId, Reason, Admin));
    }

    private static Task<bool> RevokeAsync(TestHub hub, int incidentId)
    {
        return hub.RunAsync(services => services.GetRequiredService<IIncidentService>().RevokeAsync(incidentId, "It was an accident", Admin));
    }

    private static async Task<Incident> IncidentAsync(TestHub hub, int incidentId)
    {
        var incident = await hub.RunAsync(services => services.GetRequiredService<IIncidentService>().FindAsync(incidentId));

        return incident!;
    }

    private static Task<List<Ban>> BansAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Set<Ban>().AsNoTracking().OrderBy(ban => ban.Id).ToListAsync());
    }

    private static Task<List<Punishment>> PunishmentsAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Set<Punishment>().AsNoTracking().OrderBy(punishment => punishment.Id).ToListAsync());
    }
}
