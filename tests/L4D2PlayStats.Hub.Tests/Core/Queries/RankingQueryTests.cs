using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Patents.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core.Queries;

[TestClass]
public class RankingQueryTests
{
    private static readonly DateTime Night = new(2026, 11, 14, 21, 0, 0);

    [TestMethod]
    public async Task WithoutAPeriodTheCurrentSeasonIsUsed()
    {
        using var hub = new TestHub();

        var period = await QueryAsync(hub, query => query.PeriodAsync(null, null, false));
        var current = await QueryAsync(hub, query => query.CurrentAsync());

        Assert.IsNotNull(period);
        Assert.AreEqual(RankingPeriodKind.Season, period.Kind);
        Assert.IsTrue(period.IsCurrent);
        Assert.AreEqual(current.CurrentSeason.Id, period.Season!.Id);
        Assert.AreEqual(current.Season!.Id, period.Season.Id);
    }

    [TestMethod]
    public async Task AnUnknownSeasonOrYearIsNoPeriod()
    {
        using var hub = new TestHub();

        Assert.IsNull(await QueryAsync(hub, query => query.PeriodAsync(999, null, false)));
        Assert.IsNull(await QueryAsync(hub, query => query.PeriodAsync(null, 1999, false)));
        Assert.AreEqual(RankingPeriodKind.Year, (await QueryAsync(hub, query => query.PeriodAsync(null, 2026, false)))!.Kind);
        Assert.AreEqual(RankingPeriodKind.AllTime, (await QueryAsync(hub, query => query.PeriodAsync(null, null, true)))!.Kind);
    }

    [TestMethod]
    public async Task ThePeriodsFollowTheSelectorAndComeInUtc()
    {
        using var hub = new TestHub();

        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new SiteSettings { TimeZone = "America/Sao_Paulo" }));

        var periods = await QueryAsync(hub, query => query.PeriodsAsync());

        Assert.AreEqual(RankingPeriodKind.Season, periods.Current.Kind);
        Assert.IsTrue(periods.Current.IsCurrent);
        Assert.AreEqual(new DateTime(2026, 11, 1, 3, 0, 0, DateTimeKind.Utc), periods.Current.StartsAt);
        Assert.AreEqual(DateTimeKind.Utc, periods.Current.StartsAt!.Value.Kind);
        CollectionAssert.AreEqual(new[] { RankingPeriodKind.Season, RankingPeriodKind.Year, RankingPeriodKind.AllTime }, periods.Periods.Select(period => period.Kind).ToList());
        Assert.AreEqual(2026, periods.Periods[1].Year);
        Assert.IsNull(periods.Periods[2].StartsAt);
        Assert.HasCount(1, periods.Seasons);
    }

    [TestMethod]
    public async Task TheBoardCountsTheDaysUntilTheSeasonEnds()
    {
        using var hub = new TestHub();

        var board = await QueryAsync(hub, query => query.BoardAsync(null, null, false));

        Assert.IsNotNull(board);
        Assert.AreEqual(47, board.NextResetInDays);
        Assert.IsEmpty(board.Players);
        Assert.IsNull(await QueryAsync(hub, query => query.BoardAsync(999, null, false)));
    }

    [TestMethod]
    public async Task TheRankingComesInPositionOrderAndInPages()
    {
        using var hub = new TestHub();

        await UploadAsync(hub);

        var period = await QueryAsync(hub, query => query.CurrentAsync());
        var first = await QueryAsync(hub, query => query.RankingAsync(period, 1, 3));
        var last = await QueryAsync(hub, query => query.RankingAsync(period, 3, 3));
        var past = await QueryAsync(hub, query => query.RankingAsync(period, 4, 3));

        Assert.AreEqual(8, first.Total);
        Assert.AreEqual(3, first.TotalPages);
        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, first.Items.Select(entry => entry.Position).ToList());
        CollectionAssert.AreEqual(new[] { 7, 8 }, last.Items.Select(entry => entry.Position).ToList());
        Assert.IsEmpty(past.Items);
        Assert.AreEqual(4, past.Number);
    }

    [TestMethod]
    public async Task AnEntryCarriesThePlayerThePatentAndTheStatistics()
    {
        using var hub = new TestHub();

        await UploadAsync(hub);

        var period = await QueryAsync(hub, query => query.CurrentAsync());
        var players = await QueryAsync(hub, query => query.PlayersAsync(period));
        var scale = await hub.RunAsync(services => services.GetRequiredService<IPatentService>().ScaleAsync());
        var page = await QueryAsync(hub, query => query.RankingAsync(period, 1, 100));
        var player = players.Single(ranked => ranked.CommunityId == StatisticsBuilder.PlayerA1);
        var entry = page.Items.Single(item => item.Player.CommunityId == StatisticsBuilder.PlayerA1.ToString(CultureInfo.InvariantCulture));

        Assert.AreEqual(player.Position, entry.Position);
        Assert.AreEqual(player.MainName, entry.Player.Name);
        Assert.AreEqual(player.SteamId, entry.Player.SteamId);
        Assert.AreEqual($"/avatar/{StatisticsBuilder.PlayerA1}", entry.Player.AvatarUrl);
        Assert.AreEqual(player.Experience, entry.Experience);
        Assert.AreEqual(scale.For(player.Experience).Level, entry.Patent.Current.Level);
        Assert.AreEqual($"/imgs/patents/{entry.Patent.Current.Level:00}.png", entry.Patent.Current.ImageUrl);
        Assert.AreEqual(player.Wins, entry.Statistics.Wins);
        Assert.AreEqual(player.Loss, entry.Statistics.Losses);
        Assert.AreEqual(player.MvpSiDamage, entry.Statistics.MvpSiDamage);
        Assert.AreEqual(player.SiDamage, entry.Statistics.SiDamage);
        Assert.AreEqual(player.HunterDpDmg, entry.Statistics.HunterDpDmg);
    }

    [TestMethod]
    public async Task ThePlayersAreSortedByTheChosenStatisticAsThePlayersPage()
    {
        using var hub = new TestHub();

        await UploadAsync(hub);

        var period = await QueryAsync(hub, query => query.CurrentAsync());
        var ranking = await hub.RunAsync(services => services.GetRequiredService<IRankingService>().CurrentAsync());
        var byDamage = await QueryAsync(hub, query => query.PlayersAsync(period, PlayerResultProperty.SiDamage, false, 1, 100));
        var ascending = await QueryAsync(hub, query => query.PlayersAsync(period, null, true, 1, 100));
        var expected = ranking.OrderByDescending(player => player.SiDamage).ThenByDescending(player => player.CommunityId).Select(player => player.CommunityId.ToString(CultureInfo.InvariantCulture)).ToList();

        CollectionAssert.AreEqual(expected, byDamage.Items.Select(entry => entry.Player.CommunityId).ToList());
        CollectionAssert.AreEqual(Enumerable.Range(1, 8).Reverse().ToList(), ascending.Items.Select(entry => entry.Position).ToList());
        CollectionAssert.AreEqual(PlayerSorting.Sort(ranking, PlayerResultProperty.SiDamage, false).Select(player => player.CommunityId).ToList(), (await QueryAsync(hub, query => query.SortedAsync(period, PlayerResultProperty.SiDamage, false))).Select(player => player.CommunityId).ToList());
    }

    private static Task UploadAsync(TestHub hub)
    {
        return UploadMatchAsync(hub, Night);
    }

    internal static async Task UploadMatchAsync(TestHub hub, DateTime when)
    {
        var server = (await hub.CreateServerAsync()).Server;

        await hub.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", when, 1, 300, 200));
        await hub.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", when.AddMinutes(15), 2, 600, 500));
    }

    private static Task<T> QueryAsync<T>(TestHub hub, Func<IRankingQuery, Task<T>> action)
    {
        return hub.RunAsync(services => action(services.GetRequiredService<IRankingQuery>()));
    }
}
