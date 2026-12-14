using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Matches;
using L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Matches.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Matches.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core;

[TestClass]
public class TankWipeTests
{
    private static readonly DateTime Night = new(2026, 11, 14, 21, 0, 0);

    [TestMethod]
    public async Task EachTankWipeOfTheMatchCountsForThePlayerWhoWasTheTank()
    {
        using var hub = new TestHub();

        var server = (await hub.CreateServerAsync()).Server;
        var expected = await UploadTwoMapsAsync(hub, server);
        var rows = await RowsAsync(hub);

        Assert.IsNotEmpty(expected);

        foreach (var row in rows)
            Assert.AreEqual(expected.GetValueOrDefault(row.CommunityId), row.TankWipes, $"Player {row.CommunityId}");

        var match = await hub.RunAsync(services => services.GetRequiredService<IMatchQuery>().FindAsync(rows[0].MatchId));

        foreach (var team in match!.Teams)
        {
            Assert.AreEqual(team.Players.Sum(player => player.TankWipes), team.TankWipes);

            if (team.TankWipes > 0)
                Assert.AreEqual(1m, Math.Round(team.Players.Sum(player => player.TankWipesPercentage), 6));
        }
    }

    [TestMethod]
    public async Task TheBackfillCountsTheTankWipesOfStoredMatchesOnlyOnce()
    {
        using var hub = new TestHub();

        var server = (await hub.CreateServerAsync()).Server;
        var expected = await UploadTwoMapsAsync(hub, server);

        await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().MatchPlayers.ExecuteUpdateAsync(setters => setters.SetProperty(p => p.TankWipes, 0)));

        var updated = await hub.RunAsync(services => services.GetRequiredService<IMatchBuildService>().BackfillTankWipesAsync());
        var rows = await RowsAsync(hub);

        Assert.AreEqual(expected.Count, updated);

        foreach (var row in rows)
            Assert.AreEqual(expected.GetValueOrDefault(row.CommunityId), row.TankWipes);

        await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().MatchPlayers.ExecuteUpdateAsync(setters => setters.SetProperty(p => p.TankWipes, 0)));

        Assert.AreEqual(0, await hub.RunAsync(services => services.GetRequiredService<IMatchBuildService>().BackfillTankWipesAsync()));
        Assert.IsTrue((await RowsAsync(hub)).All(row => row.TankWipes == 0));
    }

    [TestMethod]
    public async Task EachMapKeepsWhoWipedTheSurvivorsOfEachTeam()
    {
        using var hub = new TestHub();

        var server = (await hub.CreateServerAsync()).Server;

        await UploadTwoMapsAsync(hub, server);

        var (byA, byB) = SampleWipers();
        var files = await FilesAsync(hub);
        var match = await hub.RunAsync(services => services.GetRequiredService<IMatchQuery>().FindAsync(files[0].MatchId!.Value));

        Assert.HasCount(2, files);

        foreach (var file in files)
        {
            Assert.AreEqual(byA, file.TankWipeByTeamA);
            Assert.AreEqual(byB, file.TankWipeByTeamB);
        }

        foreach (var map in match!.Maps)
        {
            Assert.AreEqual(byA, map.TankWipeBy('A'));
            Assert.AreEqual(byB, map.TankWipeBy('B'));
        }

        Assert.IsTrue(match.PlayerNames.ContainsKey(byA));
        Assert.IsTrue(match.PlayerNames.ContainsKey(byB));
    }

    [TestMethod]
    public async Task TheBackfillFillsInWhoWipedOnTheStoredFiles()
    {
        using var hub = new TestHub();

        var server = (await hub.CreateServerAsync()).Server;

        await UploadTwoMapsAsync(hub, server);
        await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().StatisticsFiles.ExecuteUpdateAsync(setters => setters.SetProperty(f => f.TankWipeByTeamA, (long?)null).SetProperty(f => f.TankWipeByTeamB, (long?)null)));

        var changed = await hub.RunAsync(services => services.GetRequiredService<IMatchBuildService>().BackfillTankWipesAsync());
        var (byA, byB) = SampleWipers();
        var files = await FilesAsync(hub);

        Assert.AreEqual(files.Count, changed);
        Assert.IsTrue(files.All(file => file.TankWipeByTeamA == byA && file.TankWipeByTeamB == byB));
    }

    private static (long ByA, long ByB) SampleWipers()
    {
        var statistics = StatisticsBuilder.Sample().Statistics;
        var byB = long.Parse(statistics.HalfOf('A')!.TankWipe!.CommunityId!);
        var byA = long.Parse(statistics.HalfOf('B')!.TankWipe!.CommunityId!);

        return (byA, byB);
    }

    private static Task<List<L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.StatisticsFile>> FilesAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().StatisticsFiles.AsNoTracking().OrderBy(f => f.FileDate).ToListAsync());
    }

    private static async Task<Dictionary<long, int>> UploadTwoMapsAsync(TestHub hub, GameServer server)
    {
        var first = StatisticsBuilder.Map("c2m1_highway", Night, 1, 300, 200);
        var last = StatisticsBuilder.Map("c2m2_fairgrounds", Night.AddMinutes(15), 2, 600, 500);

        await hub.UploadAsync(server, first);
        await hub.UploadAsync(server, last);

        return TankWipes.Count([first.Statistics, last.Statistics]);
    }

    private static Task<List<MatchPlayer>> RowsAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().MatchPlayers.AsNoTracking().OrderBy(p => p.Id).ToListAsync());
    }
}
