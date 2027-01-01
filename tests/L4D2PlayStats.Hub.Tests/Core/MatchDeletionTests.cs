using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Matches;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Models;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Core.Championships.ChampionshipFixture;

namespace L4D2PlayStats.Hub.Tests.Core;

[TestClass]
public class MatchDeletionTests
{
    private static readonly DateTime Night = new(2026, 11, 14, 21, 0, 0);

    [TestMethod]
    public async Task DeletingAWholeMatchTakesItsMapsAndItsRankingAndLeavesTheOtherMatches()
    {
        using var hub = new TestHub();
        var server = (await hub.CreateServerAsync()).Server;

        await hub.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", Night, 1, 300, 200));
        await hub.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", Night.AddMinutes(15), 2, 900, 450));
        await hub.UploadAsync(server, StatisticsBuilder.Map("c1m1_hotel", Night.AddDays(1), 1, 300, 200));
        await hub.UploadAsync(server, StatisticsBuilder.Map("c1m2_streets", Night.AddDays(1).AddMinutes(15), 2, 900, 450));

        var matches = await MatchesAsync(hub);
        var deleted = matches.Single(m => m.Campaign == "Dark Carnival");
        var kept = matches.Single(m => m.Campaign != "Dark Carnival");
        var before = await RankingAsync(hub, deleted.SeasonId);

        var result = await DeleteMatchAsync(hub, deleted.Id);

        Assert.IsTrue(result.Deleted, result.Error?.ToString());
        Assert.IsNull(result.MatchId);
        Assert.AreEqual(kept.Id, (await MatchesAsync(hub)).Single().Id);
        Assert.IsTrue((await FilesAsync(hub)).All(f => f.MatchId == kept.Id));
        Assert.HasCount(2, await FilesAsync(hub));
        Assert.IsFalse(await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().MatchPlayers.AnyAsync(p => p.MatchId == deleted.Id)));

        var after = await RankingAsync(hub, deleted.SeasonId);

        Assert.AreEqual(8, before.Sum(p => p.Wins));
        Assert.AreEqual(4, after.Sum(p => p.Wins));
    }

    [TestMethod]
    public async Task DeletingTheLastMapKeepsTheMatchWithTheOtherMaps()
    {
        using var hub = await ThreeMapsAsync(TimeSpan.FromMinutes(15));

        var match = (await MatchesAsync(hub)).Single();
        var files = await FilesAsync(hub);

        var result = await DeleteFileAsync(hub, files[2].Id);
        var after = (await MatchesAsync(hub)).Single();

        Assert.IsTrue(result.Deleted, result.Error?.ToString());
        Assert.AreEqual(match.Id, result.MatchId);
        Assert.AreEqual(match.Id, after.Id);
        Assert.AreEqual(3, match.MapCount);
        Assert.AreEqual(2, after.MapCount);
        Assert.HasCount(2, await FilesAsync(hub));
    }

    [TestMethod]
    public async Task DeletingEveryMapOneByOneRemovesTheMatch()
    {
        using var hub = await ThreeMapsAsync(TimeSpan.FromMinutes(15));

        var files = await FilesAsync(hub);

        await DeleteFileAsync(hub, files[0].Id);
        await DeleteFileAsync(hub, files[1].Id);

        var single = (await MatchesAsync(hub)).Single();

        Assert.AreEqual(1, single.MapCount);
        Assert.IsFalse(single.CountsForRanking);

        var result = await DeleteFileAsync(hub, files[2].Id);

        Assert.IsTrue(result.Deleted, result.Error?.ToString());
        Assert.IsNull(result.MatchId);
        Assert.IsEmpty(await MatchesAsync(hub));
        Assert.IsEmpty(await FilesAsync(hub));
    }

    [TestMethod]
    public async Task DeletingAMapInTheMiddleSplitsTheMatchInTwo()
    {
        using var hub = await ThreeMapsAsync(TimeSpan.FromMinutes(15));

        var match = (await MatchesAsync(hub)).Single();
        var files = await FilesAsync(hub);

        var result = await DeleteFileAsync(hub, files[1].Id);
        var after = await MatchesAsync(hub);

        Assert.IsTrue(result.Deleted, result.Error?.ToString());
        Assert.HasCount(2, after);
        Assert.IsTrue(after.All(m => m.MapCount == 1));
        Assert.Contains(match.Id, after.Select(m => m.Id).ToList());
    }

    // The maps are 4 hours apart, inside the 6 hours that split two matches; without the middle one the other two are
    // 8 hours apart and each is rebuilt in its own group, so the match kept by the first group must not be replaced
    // by the second.
    [TestMethod]
    public async Task AMapWhoseDeletionOpensAGapLeavesTwoMatchesWithTheirOwnMaps()
    {
        using var hub = await ThreeMapsAsync(TimeSpan.FromHours(4));

        var match = (await MatchesAsync(hub)).Single();
        var files = await FilesAsync(hub);

        Assert.AreEqual(3, match.MapCount);

        await DeleteFileAsync(hub, files[1].Id);

        var after = await MatchesAsync(hub);
        var left = await FilesAsync(hub);

        Assert.HasCount(2, after);
        Assert.IsTrue(after.All(m => m.MapCount == 1));
        Assert.HasCount(2, left);
        Assert.IsTrue(left.All(f => f.MatchId != null));
        Assert.AreNotEqual(left[0].MatchId, left[1].MatchId);
        Assert.AreEqual(match.Id, left[0].MatchId);
    }

    [TestMethod]
    public async Task AMatchThatIsTheResultOfAChampionshipGameIsNotDeletedUntilTheGameIsCleared()
    {
        using var hub = new TestHub();

        hub.Clock.UtcNow = new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc);

        var server = (await hub.CreateServerAsync()).Server;
        var first = StatisticsBuilder.Map("c2m1_highway", Night, 1, 300, 200);

        await hub.UploadAsync(server, first);
        await hub.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", Night.AddMinutes(15), 2, 450, 900));

        var championship = await CreateAsync(hub, "Cup", Knockout(bestOf: 1, rule: L4D2PlayStats.Hub.Core.Modules.Championships.Enums.ChampionshipCampaignRule.Manual));
        var teamA = await hub.RunAsync(services => services.GetRequiredService<IChampionshipTeamService>().CreateTeamAsync(championship.Id, "Blue", null, Admin));
        var teamB = await hub.RunAsync(services => services.GetRequiredService<IChampionshipTeamService>().CreateTeamAsync(championship.Id, "Red", null, Admin));

        foreach (var player in first.Survivors('B'))
            await hub.RunAsync(services => services.GetRequiredService<IChampionshipTeamService>().AddMemberAsync(teamA.Id, player, Admin));

        foreach (var player in first.Survivors('A'))
            await hub.RunAsync(services => services.GetRequiredService<IChampionshipTeamService>().AddMemberAsync(teamB.Id, player, Admin));

        await GenerateAsync(hub, (await LoadAsync(hub, championship.Id)).Stages.Single().Id);

        var game = (await LoadAsync(hub, championship.Id)).Stages.Single().Series.Single().Games[0];
        var match = (await MatchesAsync(hub)).Single();
        var files = await FilesAsync(hub);

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().LinkMatchAsync(game.Id, match.Id, Admin));

        Assert.AreEqual(MatchDeletionError.ChampionshipGame, (await DeleteMatchAsync(hub, match.Id)).Error);
        Assert.AreEqual(MatchDeletionError.ChampionshipGame, (await DeleteFileAsync(hub, files[1].Id)).Error);
        Assert.HasCount(1, await MatchesAsync(hub));
        Assert.HasCount(2, await FilesAsync(hub));

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().ClearResultAsync(game.Id, Admin));

        Assert.IsTrue((await DeleteMatchAsync(hub, match.Id)).Deleted);
        Assert.IsEmpty(await MatchesAsync(hub));
    }

    [TestMethod]
    public async Task ADeletionCutInTheMiddleDeletesNothing()
    {
        using var hub = await ThreeMapsAsync(TimeSpan.FromMinutes(15));

        var match = (await MatchesAsync(hub)).Single();
        var files = await FilesAsync(hub);
        var before = await RankingAsync(hub, match.SeasonId);

        await hub.RunAsync(async services =>
        {
            using var givenUp = new CancellationTokenSource();

            var dbContext = services.GetRequiredService<HubDbContext>();
            var statistics = services.GetRequiredService<IStatisticsService>();

            // The request is given up right after the maps left the database, before the match is rebuilt.
            dbContext.SavedChanges += (_, _) => givenUp.Cancel();

            await Assert.ThrowsAsync<OperationCanceledException>(() => statistics.DeleteFileAsync(files[2].Id, givenUp.Token));
        });

        var after = (await MatchesAsync(hub)).Single();
        var ranking = await RankingAsync(hub, match.SeasonId);

        Assert.HasCount(3, await FilesAsync(hub));
        Assert.AreEqual(match.Id, after.Id);
        Assert.AreEqual(3, after.MapCount);
        Assert.AreEqual(before.Sum(p => p.Wins), ranking.Sum(p => p.Wins));
    }

    [TestMethod]
    public async Task AMatchOrAMapThatDoesNotExistIsNotFound()
    {
        using var hub = await ThreeMapsAsync(TimeSpan.FromMinutes(15));

        var match = (await MatchesAsync(hub)).Single();
        var files = await FilesAsync(hub);

        Assert.AreEqual(MatchDeletionError.NotFound, (await DeleteMatchAsync(hub, match.Id + 1000)).Error);
        Assert.AreEqual(MatchDeletionError.NotFound, (await DeleteFileAsync(hub, files[2].Id + 1000)).Error);
        Assert.HasCount(3, await FilesAsync(hub));
    }

    private static async Task<TestHub> ThreeMapsAsync(TimeSpan apart)
    {
        var hub = new TestHub();
        var server = (await hub.CreateServerAsync()).Server;

        await hub.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", Night, 1, 300, 200));
        await hub.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", Night.Add(apart), 2, 900, 450));
        await hub.UploadAsync(server, StatisticsBuilder.Map("c2m3_coaster", Night.Add(apart * 2), 3, 1500, 700));

        return hub;
    }

    private static Task<MatchDeletionResult> DeleteMatchAsync(TestHub hub, int matchId)
    {
        return hub.RunAsync(services => services.GetRequiredService<IStatisticsService>().DeleteMatchAsync(matchId));
    }

    private static Task<MatchDeletionResult> DeleteFileAsync(TestHub hub, int fileId)
    {
        return hub.RunAsync(services => services.GetRequiredService<IStatisticsService>().DeleteFileAsync(fileId));
    }

    private static Task<List<Match>> MatchesAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Matches.AsNoTracking().OrderBy(m => m.FirstFileDate).ToListAsync());
    }

    private static Task<List<StatisticsFile>> FilesAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().StatisticsFiles.AsNoTracking().OrderBy(f => f.FileDate).ToListAsync());
    }

    private static Task<IReadOnlyList<RankingPlayer>> RankingAsync(TestHub hub, int seasonId)
    {
        return hub.RunAsync(services => services.GetRequiredService<IRankingService>().SeasonAsync(seasonId));
    }
}
