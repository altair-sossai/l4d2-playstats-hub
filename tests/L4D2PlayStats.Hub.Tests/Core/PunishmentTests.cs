using System.Globalization;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Enums;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Models;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Seasons.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Core.Queries;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core;

[TestClass]
public class PunishmentTests
{
    private const long Admin = 76561198000000001;
    private const long Player = StatisticsBuilder.PlayerA1;
    private const long Other = 76561198000000002;
    private static readonly DateTime LastYear = new(2025, 12, 10, 21, 0, 0);
    private static readonly DateTime September = new(2026, 9, 10, 21, 0, 0);
    private static readonly DateTime November = new(2026, 11, 14, 21, 0, 0);

    [TestMethod]
    public async Task APunishmentCountsInEveryRankingThatHoldsItsDate()
    {
        using var hub = await HubWithMatchesAsync();

        var before = await PeriodsAsync(hub);

        await AddAsync(hub, 5, September.AddDays(1));

        var after = await PeriodsAsync(hub);

        Assert.AreEqual(5, after.September.Punishment);
        Assert.AreEqual(Math.Max(0, before.September.Experience - 5), after.September.Experience);
        Assert.AreEqual(0, after.November.Punishment);
        Assert.AreEqual(before.November.Experience, after.November.Experience);
        Assert.AreEqual(5, after.ThisYear.Punishment);
        Assert.AreEqual(Math.Max(0, before.ThisYear.Experience - 5), after.ThisYear.Experience);
        Assert.AreEqual(0, after.LastYear.Punishment);
        Assert.AreEqual(5, after.AllTime.Punishment);
        Assert.AreEqual(Math.Max(0, before.AllTime.Experience - 5), after.AllTime.Experience);
    }

    [TestMethod]
    public async Task RevokedHiddenAndDeletedPunishmentsGiveThePointsBack()
    {
        using var hub = await HubWithMatchesAsync();

        await AddAsync(hub, 5, November);
        await AddAsync(hub, 7, November);
        await AddAsync(hub, 11, November);

        var history = await HistoryAsync(hub, true);
        var deleted = history.Single(p => p.Points == 11).Id;
        var hidden = history.Single(p => p.Points == 7).Id;
        var revoked = history.Single(p => p.Points == 5).Id;

        Assert.AreEqual(23, (await PeriodsAsync(hub)).November.Punishment);

        Assert.IsTrue(await ServiceAsync(hub, service => service.RevokeAsync(revoked, "It was a mistake", Admin)));
        Assert.IsFalse(await ServiceAsync(hub, service => service.RevokeAsync(revoked, "Again", Admin)));
        Assert.IsTrue(await ServiceAsync(hub, service => service.HideAsync(hidden, null, Admin)));
        Assert.IsTrue(await ServiceAsync(hub, service => service.DeleteAsync(deleted)));
        Assert.IsFalse(await ServiceAsync(hub, service => service.DeleteAsync(deleted)));

        var visible = await HistoryAsync(hub, false);
        var everything = await HistoryAsync(hub, true);

        Assert.AreEqual(0, (await PeriodsAsync(hub)).November.Punishment);
        Assert.HasCount(1, visible);
        Assert.AreEqual(PunishmentStatus.Revoked, visible[0].Status);
        Assert.AreEqual("It was a mistake", visible[0].RemovalReason);
        Assert.AreEqual(Admin, visible[0].RemovedByCommunityId);
        Assert.HasCount(2, everything);
        Assert.AreEqual(PunishmentStatus.Hidden, everything.Single(p => p.Id == hidden).Status);
        Assert.IsTrue(await ServiceAsync(hub, service => service.HideAsync(revoked, null, Admin)));
        Assert.IsEmpty(await HistoryAsync(hub, false));
        Assert.AreEqual("It was a mistake", (await HistoryAsync(hub, true)).Single(p => p.Id == revoked).RemovalReason);
    }

    [TestMethod]
    public async Task EditingAPunishmentCanMoveItToAnotherSeason()
    {
        using var hub = await HubWithMatchesAsync();

        await AddAsync(hub, 5, November);

        var id = (await HistoryAsync(hub, true)).Single().Id;
        var result = await ServiceAsync(hub, service => service.EditAsync(id, new PunishmentDetails(9, "Left the match twice", September.AddDays(2), null), Admin));
        var edited = (await HistoryAsync(hub, true)).Single();
        var periods = await PeriodsAsync(hub);

        Assert.AreEqual(PunishmentSaveResult.Saved, result);
        Assert.AreEqual(9, edited.Points);
        Assert.AreEqual("Left the match twice", edited.Reason);
        Assert.AreEqual(Admin, edited.UpdatedByCommunityId);
        Assert.AreEqual(hub.Clock.UtcNow, edited.UpdatedAtUtc);
        Assert.AreEqual(0, periods.November.Punishment);
        Assert.AreEqual(9, periods.September.Punishment);

        await ServiceAsync(hub, service => service.RevokeAsync(id, null, Admin));

        Assert.AreEqual(PunishmentSaveResult.NotFound, await ServiceAsync(hub, service => service.EditAsync(id, new PunishmentDetails(3, "No", November, null), Admin)));
    }

    [TestMethod]
    public async Task APunishmentNeedsAPlayerPointsAReasonAPastDateAndAKnownMatch()
    {
        using var hub = await HubWithMatchesAsync();

        var matchId = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Matches.Select(match => match.Id).FirstAsync());
        var now = hub.Clock.UtcNow;

        Assert.AreEqual(PunishmentSaveResult.InvalidPlayer, await ServiceAsync(hub, service => service.AddAsync(1, new PunishmentDetails(5, "Left", now, null), Admin)));
        Assert.AreEqual(PunishmentSaveResult.InvalidPoints, await ServiceAsync(hub, service => service.AddAsync(Player, new PunishmentDetails(0, "Left", now, null), Admin)));
        Assert.AreEqual(PunishmentSaveResult.InvalidPoints, await ServiceAsync(hub, service => service.AddAsync(Player, new PunishmentDetails(10001, "Left", now, null), Admin)));
        Assert.AreEqual(PunishmentSaveResult.InvalidReason, await ServiceAsync(hub, service => service.AddAsync(Player, new PunishmentDetails(5, "   ", now, null), Admin)));
        Assert.AreEqual(PunishmentSaveResult.InvalidDate, await ServiceAsync(hub, service => service.AddAsync(Player, new PunishmentDetails(5, "Left", now.AddMinutes(1), null), Admin)));
        Assert.AreEqual(PunishmentSaveResult.InvalidMatch, await ServiceAsync(hub, service => service.AddAsync(Player, new PunishmentDetails(5, "Left", now, matchId + 1000), Admin)));
        Assert.IsEmpty(await HistoryAsync(hub, true));

        Assert.AreEqual(PunishmentSaveResult.Saved, await ServiceAsync(hub, service => service.AddAsync(Player, new PunishmentDetails(5, "  Left  ", now, matchId), Admin)));

        var saved = (await HistoryAsync(hub, true)).Single();

        Assert.AreEqual("Left", saved.Reason);
        Assert.AreEqual(matchId, saved.MatchId);
        Assert.AreEqual(Admin, saved.CreatedByCommunityId);
        Assert.AreEqual(PunishmentStatus.Active, saved.Status);
    }

    [TestMethod]
    public async Task TheListIsSearchedPagedAndSummedInTheDatabase()
    {
        using var hub = await HubWithMatchesAsync();

        for (var points = 1; points <= 5; points++)
            await ServiceAsync(hub, service => service.AddAsync(Player, new PunishmentDetails(points, points % 2 == 0 ? "Rage quit" : "Left the match", November, null), Admin));

        await ServiceAsync(hub, service => service.AddAsync(Other, new PunishmentDetails(50, "Left the match", September, null), Admin));
        await ServiceAsync(hub, async service => await service.RevokeAsync((await service.HistoryAsync(Other, true)).Single().Id, null, Admin));
        await ServiceAsync(hub, service => service.AddAsync(Other, new PunishmentDetails(100, "Left the match", September, null), Admin));

        var name = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().PlayerProfiles.Where(profile => profile.CommunityId == Player).Select(profile => profile.DisplayName ?? profile.Name).SingleAsync());
        var inForce = new PunishmentListQuery(PlayerSearch.Of(null), PunishmentListFilter.Active);
        var secondPage = await ServiceAsync(hub, service => service.PageAsync(inForce, 2, 2));
        var rageQuits = new PunishmentListQuery(PlayerSearch.Of("RAGE"), PunishmentListFilter.Active);
        var byName = new PunishmentListQuery(PlayerSearch.Of(name), PunishmentListFilter.Active);
        var removed = await ServiceAsync(hub, service => service.PageAsync(new PunishmentListQuery(PlayerSearch.Of(Other.ToString(CultureInfo.InvariantCulture)), PunishmentListFilter.Removed), 1, 20));

        Assert.AreEqual(6, secondPage.Total);
        CollectionAssert.AreEqual(new[] { 3, 2 }, secondPage.Items.Select(p => p.Points).ToArray());
        Assert.AreEqual(115, await ServiceAsync(hub, service => service.PointsAsync(inForce)));
        Assert.AreEqual(6, await ServiceAsync(hub, service => service.PointsAsync(rageQuits)));
        Assert.AreEqual(15, await ServiceAsync(hub, service => service.PointsAsync(byName)));
        Assert.AreEqual(50, removed.Items.Single().Points);
    }

    private static async Task<TestHub> HubWithMatchesAsync()
    {
        var hub = new TestHub();

        await RankingQueryTests.UploadMatchAsync(hub, LastYear);
        await RankingQueryTests.UploadMatchAsync(hub, September);
        await RankingQueryTests.UploadMatchAsync(hub, November);

        return hub;
    }

    private static Task AddAsync(TestHub hub, int points, DateTime appliesAtUtc)
    {
        return ServiceAsync(hub, service => service.AddAsync(Player, new PunishmentDetails(points, "Left the match", appliesAtUtc, null), Admin));
    }

    private static Task<List<L4D2PlayStats.Hub.Core.Modules.Punishments.Punishment>> HistoryAsync(TestHub hub, bool includeHidden)
    {
        return ServiceAsync(hub, service => service.HistoryAsync(Player, includeHidden));
    }

    private static Task<T> ServiceAsync<T>(TestHub hub, Func<IPunishmentService, Task<T>> action)
    {
        return hub.RunAsync(services => action(services.GetRequiredService<IPunishmentService>()));
    }

    private static async Task<Periods> PeriodsAsync(TestHub hub)
    {
        var september = await hub.RunAsync(services => services.GetRequiredService<ISeasonService>().GetOrCreateAsync(September));
        var november = await hub.RunAsync(services => services.GetRequiredService<ISeasonService>().GetOrCreateAsync(November));

        return new Periods(
            await PlayerAsync(hub, ranking => ranking.SeasonAsync(september.Id)),
            await PlayerAsync(hub, ranking => ranking.SeasonAsync(november.Id)),
            await PlayerAsync(hub, ranking => ranking.YearAsync(November.Year)),
            await PlayerAsync(hub, ranking => ranking.YearAsync(LastYear.Year)),
            await PlayerAsync(hub, ranking => ranking.AllTimeAsync()));
    }

    private static async Task<RankingPlayer> PlayerAsync(TestHub hub, Func<IRankingService, Task<IReadOnlyList<RankingPlayer>>> period)
    {
        var ranking = await hub.RunAsync(services => period(services.GetRequiredService<IRankingService>()));

        return ranking.Single(player => player.CommunityId == Player);
    }

    private record Periods(RankingPlayer September, RankingPlayer November, RankingPlayer ThisYear, RankingPlayer LastYear, RankingPlayer AllTime);
}
