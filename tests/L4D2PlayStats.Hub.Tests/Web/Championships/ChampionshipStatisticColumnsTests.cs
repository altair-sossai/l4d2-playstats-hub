using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Web.Helpers;

namespace L4D2PlayStats.Hub.Tests.Web.Championships;

[TestClass]
public class ChampionshipStatisticColumnsTests
{
    [TestMethod]
    public void TheHighlightsListTheTopPlayersOfEachCategoryAndSkipTheEmptyOnes()
    {
        var rows = new List<ChampionshipPlayerStatistics> { Row(1, "Ana", 2, 900, 3), Row(2, "Bia", 1, 1200, 0), Row(3, "Caio", 2, 300, 1), Row(4, "Duda", 1, 100, 0) };

        var highlights = ChampionshipStatisticColumns.Highlights(rows, 3);
        var damage = highlights.Single(highlight => highlight.Column.Key == "si-damage");
        var skeets = highlights.Single(highlight => highlight.Column.Key == "skeets");

        CollectionAssert.AreEqual(new long[] { 2, 1, 3 }, damage.Leaders.Select(row => row.CommunityId).ToArray());
        CollectionAssert.AreEqual(new long[] { 1, 3 }, skeets.Leaders.Select(row => row.CommunityId).ToArray());
        Assert.IsFalse(highlights.Any(highlight => highlight.Column.Key == "tank-wipes"));
        Assert.IsFalse(highlights.Any(highlight => highlight.Column.Key == "deaths"));
    }

    [TestMethod]
    public void TheTableSortsByTotalOrPerGameAndKeepsTheOrderForAnUnknownColumn()
    {
        var rows = new List<ChampionshipPlayerStatistics> { Row(1, "Ana", 2, 900, 3), Row(2, "Bia", 1, 600, 0), Row(3, "Caio", 3, 1200, 1) };
        var column = ChampionshipStatisticColumns.Find("si-damage")!;

        CollectionAssert.AreEqual(new long[] { 3, 1, 2 }, ChampionshipStatisticColumns.Sort(rows, "si-damage", false, false).Select(row => row.CommunityId).ToArray());
        CollectionAssert.AreEqual(new long[] { 2, 1, 3 }, ChampionshipStatisticColumns.Sort(rows, "si-damage", false, true).Select(row => row.CommunityId).ToArray());
        CollectionAssert.AreEqual(new long[] { 2, 1, 3 }, ChampionshipStatisticColumns.Sort(rows, "games", true, false).Select(row => row.CommunityId).ToArray());
        CollectionAssert.AreEqual(new long[] { 1, 2, 3 }, ChampionshipStatisticColumns.Sort(rows, "bogus", false, false).Select(row => row.CommunityId).ToArray());
        Assert.AreEqual(450m, column.Of(rows[0], true));
        Assert.AreEqual(400m, column.Of(rows[2], true));
    }

    private static ChampionshipPlayerStatistics Row(long communityId, string name, int games, int siDamage, int skeets)
    {
        var row = new ChampionshipPlayerStatistics { CommunityId = communityId, Name = name, Games = games };

        row.Totals.SiDamage = siDamage;
        row.Totals.Skeets = skeets;

        return row;
    }
}
