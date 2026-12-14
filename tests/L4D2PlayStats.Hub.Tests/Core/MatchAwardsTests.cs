using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Matches;
using L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core;

[TestClass]
public class MatchAwardsTests
{
    private static readonly DateTime Night = new(2026, 11, 14, 21, 0, 0);

    [TestMethod]
    public async Task ARoundWithNothingGivesNoAwardInTheTotalsOfTheMatch()
    {
        var rows = await UploadAsync(player =>
        {
            player.FfGiven = 0;
            player.Common = 0;
            player.SiDamage = 0;
        });

        Assert.IsNotEmpty(rows);
        Assert.AreEqual(0, rows.Sum(row => row.LvpFfGiven));
        Assert.AreEqual(0, rows.Sum(row => row.MvpCommon));
        Assert.AreEqual(0, rows.Sum(row => row.MvpSiDamage));
    }

    [TestMethod]
    public async Task EachRoundGivesOneAwardOfEachKindInTheTotalsOfTheMatch()
    {
        var rows = await UploadAsync(player =>
        {
            player.FfGiven = player.Index;
            player.Common = player.Index;
            player.SiDamage = player.Index;
        });

        Assert.AreEqual(4, rows.Sum(row => row.LvpFfGiven));
        Assert.AreEqual(4, rows.Sum(row => row.MvpCommon));
        Assert.AreEqual(4, rows.Sum(row => row.MvpSiDamage));
    }

    [TestMethod]
    public void TheMvpsComeFirstAndTheLvpLast()
    {
        var half = StatisticsBuilder.Sample().Statistics.Halves[0];
        var lvp = half.Players[0];

        foreach (var player in half.Players)
            player.FfGiven = 0;

        lvp.FfGiven = 25;

        var survivors = MatchAwards.Survivors(half);

        Assert.AreSame(half.MvpSiDamage, survivors[0]);
        Assert.HasCount(half.Players.Count, survivors);

        if (half.MvpSiDamage != lvp && half.MvpCommon != lvp)
            Assert.AreSame(lvp, survivors[^1]);
    }

    private static async Task<List<MatchPlayer>> UploadAsync(Action<L4D2PlayStats.Player> change)
    {
        using var hub = new TestHub();

        var server = (await hub.CreateServerAsync()).Server;
        var maps = new[] { StatisticsBuilder.Map("c2m1_highway", Night, 1, 300, 200), StatisticsBuilder.Map("c2m2_fairgrounds", Night.AddMinutes(15), 2, 600, 500) };

        foreach (var map in maps)
        {
            foreach (var player in map.Statistics.Halves.SelectMany(half => half.Players))
                change(player);

            await hub.UploadAsync(server, map);
        }

        return await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().MatchPlayers.AsNoTracking().ToListAsync());
    }
}
