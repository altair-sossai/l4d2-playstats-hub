using System.Globalization;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches.Enums;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Match = L4D2PlayStats.Hub.Core.Modules.Matches.Match;

namespace L4D2PlayStats.Hub.Tests.Core.Queries;

[TestClass]
public class MatchQueryTests
{
    private const long Stranger = 76561198000000999;

    private static readonly DateTime Night = new(2026, 11, 14, 21, 0, 0);

    [TestMethod]
    public async Task ASummaryHasTheServerTheScoreAndThePlayersRecordedInEachTeam()
    {
        using var hub = new TestHub();

        await RankingQueryTests.UploadMatchAsync(hub, Night);

        var match = await StoredAsync(hub);
        var page = await SummariesAsync(hub, new MatchFilter());
        var summary = page.Items.Single();
        var timeZone = await hub.RunAsync(services => services.GetRequiredService<ISiteClock>().ZoneAsync());

        Assert.AreEqual(match.Id, summary.Id);
        Assert.AreEqual(match.GameServer!.PublicId, summary.Server.PublicId);
        Assert.AreEqual(match.GameServer.Name, summary.Server.Name);
        Assert.AreEqual(match.SeasonId, summary.SeasonId);
        Assert.AreEqual("Dark Carnival", summary.Campaign);
        Assert.AreEqual(match.ConfigurationName, summary.ConfigurationName);
        Assert.IsTrue(summary.Competitive);
        Assert.AreEqual(2, summary.MapCount);
        Assert.AreEqual(DateTimeKind.Utc, summary.StartedAt.Kind);
        Assert.AreEqual(SiteTime.ToUtc(match.LastFileDate, timeZone), summary.LastMapAt);
        Assert.AreEqual(MatchTeamCode.A, summary.Winner);
        Assert.AreEqual($"/matches/{match.Id}", summary.Url);
        CollectionAssert.AreEqual(new[] { MatchTeamCode.A, MatchTeamCode.B }, summary.Teams.Select(team => team.Code).ToList());
        CollectionAssert.AreEqual(new[] { 600, 500 }, summary.Teams.Select(team => team.Score).ToList());
        CollectionAssert.AreEqual(Team(match, true), summary.Teams[0].Players.Select(player => player.CommunityId).ToList());
        CollectionAssert.AreEqual(Team(match, false), summary.Teams[1].Players.Select(player => player.CommunityId).ToList());
        Assert.IsTrue(summary.Teams.SelectMany(team => team.Players).All(player => !string.IsNullOrEmpty(player.Name)));
    }

    [TestMethod]
    public async Task ADrawHasNoWinner()
    {
        using var hub = new TestHub();

        var server = (await hub.CreateServerAsync()).Server;

        await hub.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", Night, 1, 300, 300));
        await hub.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", Night.AddMinutes(15), 2, 600, 600));

        var summary = (await SummariesAsync(hub, new MatchFilter())).Items.Single();
        var details = await QueryAsync(hub, query => query.DetailsAsync(summary.Id));

        Assert.IsNull(summary.Winner);
        Assert.IsNull(details!.Winner);
    }

    [TestMethod]
    public async Task TheSummariesAreFilteredByServerPlayerSeasonAndYearAndComeInPages()
    {
        using var hub = new TestHub();

        await RankingQueryTests.UploadMatchAsync(hub, Night);
        await RankingQueryTests.UploadMatchAsync(hub, Night.AddDays(1));

        var all = await SummariesAsync(hub, new MatchFilter());
        var newest = all.Items[0];
        var oldest = all.Items[1];
        var byServer = await SummariesAsync(hub, new MatchFilter { GameServerPublicId = oldest.Server.PublicId });
        var unknownServer = await SummariesAsync(hub, new MatchFilter { GameServerPublicId = "unknown-server" });
        var byPlayer = await SummariesAsync(hub, new MatchFilter { CommunityId = StatisticsBuilder.PlayerA1 });
        var stranger = await SummariesAsync(hub, new MatchFilter { CommunityId = Stranger });
        var bySeason = await SummariesAsync(hub, new MatchFilter { SeasonId = newest.SeasonId });
        var otherYear = await SummariesAsync(hub, new MatchFilter { Year = Night.Year - 1 });
        var second = await SummariesAsync(hub, new MatchFilter { Page = 2, PageSize = 1 });
        var past = await SummariesAsync(hub, new MatchFilter { Page = 3, PageSize = 1 });

        Assert.AreEqual(2, all.Total);
        Assert.IsGreaterThan(oldest.LastMapAt, newest.LastMapAt);
        Assert.AreNotEqual(newest.Server.PublicId, oldest.Server.PublicId);
        Assert.AreEqual(oldest.Id, byServer.Items.Single().Id);
        Assert.AreEqual(0, unknownServer.Total);
        Assert.AreEqual(2, byPlayer.Total);
        Assert.AreEqual(0, stranger.Total);
        Assert.AreEqual(2, bySeason.Total);
        Assert.AreEqual(0, otherYear.Total);
        Assert.AreEqual(oldest.Id, second.Items.Single().Id);
        Assert.AreEqual(2, second.TotalPages);
        Assert.IsEmpty(past.Items);
        Assert.AreEqual(3, past.Number);
        Assert.AreEqual(2, past.Total);
    }

    [TestMethod]
    public async Task TheDetailsHaveEachPlayerWithTheStatisticsOfTheMatchPageAndTheMaps()
    {
        using var hub = new TestHub();

        await RankingQueryTests.UploadMatchAsync(hub, Night);

        var match = await StoredAsync(hub);
        var page = await QueryAsync(hub, query => query.FindWithStatisticsAsync(match.Id));
        var details = await QueryAsync(hub, query => query.DetailsAsync(match.Id));

        Assert.IsNotNull(page);
        Assert.IsNotNull(details);
        Assert.AreEqual(match.GameServer!.PublicId, details.Server.PublicId);
        Assert.AreEqual(MatchTeamCode.A, details.Winner);
        Assert.AreEqual(2, details.MapCount);
        Assert.AreEqual($"/matches/{match.Id}", details.Url);

        foreach (var (team, expected) in details.Teams.Zip(page.Match.Teams))
        {
            var shown = expected.Players.ToDictionary(player => player.CommunityId.ToString(CultureInfo.InvariantCulture));

            Assert.AreEqual(expected.Score, team.Score);
            CollectionAssert.AreEquivalent(shown.Keys.ToList(), team.Players.Select(player => player.Player.CommunityId).ToList());

            foreach (var player in team.Players)
            {
                Assert.AreEqual(shown[player.Player.CommunityId].MvpSiDamage, player.Statistics.MvpSiDamage);
                Assert.AreEqual(shown[player.Player.CommunityId].SiDamage, player.Statistics.SiDamage);
            }

            Assert.AreEqual(team.Players.Sum(player => player.Statistics.Common), team.Totals.Common);
            Assert.AreEqual(expected.TankWipes, team.Totals.TankWipes);
        }

        CollectionAssert.AreEqual(page.Statistics.Select(statistic => statistic.FileId).ToList(), details.Maps.Select(map => map.FileId).ToList());
        CollectionAssert.AreEqual(new[] { 1, 2 }, details.Maps.Select(map => map.Number).ToList());
        CollectionAssert.AreEqual(new[] { "c2m1_highway", "c2m2_fairgrounds" }, details.Maps.Select(map => map.MapName).ToList());
        CollectionAssert.AreEqual(new int?[] { 300, 600 }, details.Maps.Select(map => map.TeamAScore).ToList());
        Assert.AreEqual($"/matches/{match.Id}/statistics/{details.Maps[1].FileId}", details.Maps[1].Url);
        Assert.IsNull(await QueryAsync(hub, query => query.DetailsAsync(match.Id + 1000)));
    }

    [TestMethod]
    public async Task TheSummaryAndTheDetailsHaveTheSameTeamsInTheSameOrderAndStartTime()
    {
        using var hub = new TestHub();

        await RankingQueryTests.UploadMatchAsync(hub, Night);

        var match = await StoredAsync(hub);
        var summary = (await SummariesAsync(hub, new MatchFilter())).Items.Single();
        var details = await QueryAsync(hub, query => query.DetailsAsync(match.Id));

        Assert.IsNotNull(details);
        Assert.AreEqual(summary.StartedAt, details.StartedAt);
        Assert.AreEqual(summary.ConfigurationName, details.ConfigurationName);
        CollectionAssert.AreEqual(summary.Teams.Select(team => team.Code).ToList(), details.Teams.Select(team => team.Code).ToList());

        foreach (var (team, detailed) in summary.Teams.Zip(details.Teams))
            CollectionAssert.AreEqual(team.Players.Select(player => player.CommunityId).ToList(), detailed.Players.Select(player => player.Player.CommunityId).ToList());

        CollectionAssert.AreEqual(Team(match, true), details.Teams[0].Players.Select(player => player.Player.CommunityId).ToList());
        CollectionAssert.AreEqual(Team(match, false), details.Teams[1].Players.Select(player => player.Player.CommunityId).ToList());
    }

    [TestMethod]
    public async Task AMapHasBothHalvesWithTheMvpsFirstAsTheMapPage()
    {
        using var hub = new TestHub();

        await RankingQueryTests.UploadMatchAsync(hub, Night);

        var match = await StoredAsync(hub);
        var page = await QueryAsync(hub, query => query.FindWithStatisticsAsync(match.Id));
        var file = page!.Statistics[1];
        var parsed = file.Statistic!;
        var map = await QueryAsync(hub, query => query.MapAsync(match.Id, file.FileId));

        Assert.IsNotNull(map);
        Assert.AreEqual(match.Id, map.MatchId);
        Assert.AreEqual(2, map.Number);
        Assert.AreEqual("c2m2_fairgrounds", map.MapName);
        Assert.AreEqual(600, map.TeamAScore);
        Assert.AreEqual(500, map.TeamBScore);
        Assert.AreEqual($"/matches/{match.Id}/statistics/{file.FileId}", map.Url);
        Assert.HasCount(parsed.Halves.Count, map.Halves);
        Assert.HasCount(parsed.PlayerNames.Count(playerName => long.TryParse(playerName.CommunityId, out _)), map.ConnectedPlayers);

        foreach (var (half, expected) in map.Halves.Zip(parsed.Halves))
        {
            var mvp = expected.Players.Where(player => player.SiDamage > 0).MaxBy(player => player.SiDamage);

            Assert.AreEqual(expected.RoundHalf!.Team == 'A' ? MatchTeamCode.A : MatchTeamCode.B, half.SurvivorTeam);
            Assert.AreEqual(expected.RoundHalf.Common, half.Common);
            Assert.AreEqual(mvp?.CommunityId, half.MvpSiDamage);
            Assert.AreEqual(mvp?.CommunityId, half.Survivors[0].Player.CommunityId);
            Assert.AreEqual(mvp?.SiDamage, half.Survivors[0].SiDamage);
            Assert.HasCount(expected.Players.Count, half.Survivors);
            Assert.HasCount(expected.InfectedPlayers.Count, half.Infected);
            CollectionAssert.AreEqual(half.Infected.Select(player => player.DmgTotal).OrderByDescending(value => value).ToList(), half.Infected.Select(player => player.DmgTotal).ToList());
            Assert.IsTrue(half.StartedAt == null || half.StartedAt.Value.Kind == DateTimeKind.Utc);
        }

        CollectionAssert.AreEqual(new[] { 1, 2 }, map.Halves.Select(half => half.Number).ToList());
    }

    [TestMethod]
    public async Task AFileOutsideTheMatchHasNoMap()
    {
        using var hub = new TestHub();

        await RankingQueryTests.UploadMatchAsync(hub, Night);
        await RankingQueryTests.UploadMatchAsync(hub, Night.AddDays(1));

        var matches = await SummariesAsync(hub, new MatchFilter());
        var other = await QueryAsync(hub, query => query.FindWithStatisticsAsync(matches.Items[0].Id));

        Assert.IsNull(await QueryAsync(hub, query => query.MapAsync(matches.Items[1].Id, other!.Statistics[0].FileId)));
        Assert.IsNull(await QueryAsync(hub, query => query.MapAsync(matches.Items[1].Id + 1000, other!.Statistics[0].FileId)));
    }

    private static List<string> Team(Match match, bool teamA)
    {
        return [.. match.Players.Where(player => teamA ? player.TeamA : player.TeamB).OrderBy(player => player.Order).Select(player => player.CommunityId.ToString(CultureInfo.InvariantCulture))];
    }

    private static Task<Match> StoredAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Matches.Include(match => match.Players).Include(match => match.GameServer).SingleAsync());
    }

    private static Task<Page<MatchSummaryResult>> SummariesAsync(TestHub hub, MatchFilter filter)
    {
        return QueryAsync(hub, query => query.SummariesAsync(filter));
    }

    private static Task<T> QueryAsync<T>(TestHub hub, Func<IMatchQuery, Task<T>> action)
    {
        return hub.RunAsync(services => action(services.GetRequiredService<IMatchQuery>()));
    }
}
