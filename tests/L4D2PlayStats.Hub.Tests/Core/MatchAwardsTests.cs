using L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;
using L4D2PlayStats.Hub.Tests.Support;

namespace L4D2PlayStats.Hub.Tests.Core;

[TestClass]
public class MatchAwardsTests
{
    [TestMethod]
    public void APlayerWithNothingIsNeverTheMvpOrTheLvp()
    {
        var half = StatisticsBuilder.Sample().Statistics.Halves[0];

        foreach (var player in half.Players)
        {
            player.FfGiven = 0;
            player.Common = 0;
        }

        var awards = MatchAwards.Of(half);

        Assert.IsNull(awards.LvpFfGiven);
        Assert.IsNull(awards.MvpCommon);
    }

    [TestMethod]
    public void TheMvpsComeFirstAndTheLvpLast()
    {
        var half = StatisticsBuilder.Sample().Statistics.Halves[0];
        var lvp = half.Players[0];

        foreach (var player in half.Players)
            player.FfGiven = 0;

        lvp.FfGiven = 25;

        var awards = MatchAwards.Of(half);
        var survivors = MatchAwards.Survivors(half, awards);

        Assert.AreSame(lvp, awards.LvpFfGiven);
        Assert.AreSame(half.Players.Where(player => player.SiDamage > 0).MaxBy(player => player.SiDamage), awards.MvpSiDamage);
        Assert.AreSame(awards.MvpSiDamage, survivors[0]);

        if (awards.MvpSiDamage != lvp && awards.MvpCommon != lvp)
            Assert.AreSame(lvp, survivors[^1]);
    }
}
