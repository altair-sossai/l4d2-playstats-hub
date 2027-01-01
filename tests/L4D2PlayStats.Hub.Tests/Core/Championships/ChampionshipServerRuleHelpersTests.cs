using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

namespace L4D2PlayStats.Hub.Tests.Core.Championships;

[TestClass]
public class ChampionshipServerRuleHelpersTests
{
    [TestMethod]
    public void WithoutTheFinaleOnlyACampaignOfMoreThanFourMapsLosesItsLastMap()
    {
        Assert.AreEqual(5, ChampionshipFinales.Maps(5, true));
        Assert.AreEqual(4, ChampionshipFinales.Maps(5, false));
        Assert.AreEqual(5, ChampionshipFinales.Maps(6, false));
        Assert.AreEqual(4, ChampionshipFinales.Maps(4, true));
        Assert.AreEqual(4, ChampionshipFinales.Maps(4, false));
        Assert.AreEqual(3, ChampionshipFinales.Maps(3, false));
        Assert.AreEqual(2, ChampionshipFinales.Maps(2, false));
        Assert.AreEqual(0, ChampionshipFinales.Maps(0, false));
    }

    [TestMethod]
    public void TheSeriesFollowsTheChampionshipUnlessItHasItsOwnChoice()
    {
        var championship = new Championship { PlayFinale = false };

        Assert.IsFalse(ChampionshipFinales.Plays(championship, new ChampionshipSeries()));
        Assert.IsTrue(ChampionshipFinales.Plays(championship, new ChampionshipSeries { PlayFinale = true }));
        Assert.IsFalse(ChampionshipFinales.Plays(new Championship(), new ChampionshipSeries { PlayFinale = false }));
        Assert.IsNull(ChampionshipFinales.Value(ChampionshipFinale.Championship));
        Assert.AreEqual(true, ChampionshipFinales.Value(ChampionshipFinale.With));
        Assert.AreEqual(false, ChampionshipFinales.Value(ChampionshipFinale.Without));
    }

    [TestMethod]
    public void TheWindowOpensMinutesBeforeAndClosesHoursAfterTheDate()
    {
        var date = new DateTime(2026, 12, 20, 20, 0, 0, DateTimeKind.Utc);

        Assert.IsFalse(ChampionshipWindows.IsOpen(date, 30, 3, date.AddMinutes(-31)));
        Assert.IsTrue(ChampionshipWindows.IsOpen(date, 30, 3, date.AddMinutes(-30)));
        Assert.IsTrue(ChampionshipWindows.IsOpen(date, 30, 3, date.AddHours(3)));
        Assert.IsFalse(ChampionshipWindows.IsOpen(date, 30, 3, date.AddHours(3).AddMinutes(1)));
    }

    [TestMethod]
    public void NewChampionshipsPlayTheFinaleAndCloseTheSiteChat()
    {
        var championship = new Championship();

        Assert.IsTrue(championship.PlayFinale);
        Assert.IsTrue(championship.CloseSiteChat);
        Assert.IsFalse(championship.RestrictServerAccess);
        Assert.AreEqual(30, championship.ServerMinutesBefore);
        Assert.AreEqual(3, championship.ServerHoursAfter);
    }
}
