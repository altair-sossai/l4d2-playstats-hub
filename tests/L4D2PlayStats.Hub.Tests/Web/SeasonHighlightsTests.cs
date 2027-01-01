using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Models.Ranking;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class SeasonHighlightsTests
{
    private const int MinimumGames = 20;

    [TestMethod]
    public void TheAwardsCountInTotalAndTheDamagesPerGame()
    {
        var regular = Player(1, 100, 100000, 90);
        var precise = Player(2, 20, 40000, 30);
        var highlights = SeasonHighlights.Of([regular, precise], MinimumGames);

        var mvp = Highlight(highlights, SeasonHighlightStatistic.MvpSiDamage);
        var tank = Highlight(highlights, SeasonHighlightStatistic.TankDamage);

        CollectionAssert.AreEqual(new[] { regular, precise }, mvp.Leaders.ToArray());
        CollectionAssert.AreEqual(new[] { precise, regular }, tank.Leaders.ToArray());
        Assert.AreEqual(90, mvp.Column.Value(regular));
        Assert.AreEqual(2000, tank.Column.Value(precise));
    }

    [TestMethod]
    public void APlayerWithFewGamesIsOnlyLeftOutOfTheAverages()
    {
        var regular = Player(1, 20, 20000, 5);
        var lucky = Player(2, 1, 9000, 6);
        var highlights = SeasonHighlights.Of([regular, lucky], MinimumGames);
        var everyone = SeasonHighlights.Of([regular, lucky], 1);

        Assert.AreSame(lucky, Highlight(highlights, SeasonHighlightStatistic.MvpSiDamage).Leaders[0]);
        CollectionAssert.AreEqual(new[] { regular }, Highlight(highlights, SeasonHighlightStatistic.TankDamage).Leaders.ToArray());
        Assert.AreSame(lucky, Highlight(everyone, SeasonHighlightStatistic.TankDamage).Leaders[0]);
    }

    [TestMethod]
    public void AHighlightWithoutLeadersIsNotListed()
    {
        var highlights = SeasonHighlights.Of([Player(1, 5, 20000, 5)], MinimumGames);

        Assert.IsFalse(highlights.Any(highlight => highlight.Column.Statistic is SeasonHighlightStatistic.TankDamage or SeasonHighlightStatistic.Skeets));
    }

    [TestMethod]
    public void OnlyTheThreeBestHaveAPlaceAndATieGoesToWhoPlayedLess()
    {
        var first = Player(1, 30, 0, 9);
        var second = Player(2, 20, 0, 7);
        var third = Player(3, 30, 0, 7);
        var fourth = Player(4, 40, 0, 7);
        var highlights = SeasonHighlights.Of([first, fourth, third, second], MinimumGames);

        Assert.AreEqual(1, SeasonHighlights.Place(highlights, SeasonHighlightStatistic.MvpSiDamage, first));
        Assert.AreEqual(2, SeasonHighlights.Place(highlights, SeasonHighlightStatistic.MvpSiDamage, second));
        Assert.AreEqual(3, SeasonHighlights.Place(highlights, SeasonHighlightStatistic.MvpSiDamage, third));
        Assert.IsNull(SeasonHighlights.Place(highlights, SeasonHighlightStatistic.MvpSiDamage, fourth));
        Assert.IsNull(SeasonHighlights.Place(highlights, SeasonHighlightStatistic.Skeets, first));
    }

    [TestMethod]
    public void TheWinStreakIsAHighlight()
    {
        var player = Player(1, 3, 0, 0);

        player.Results.AddRange([MatchOutcome.Win, MatchOutcome.Win, MatchOutcome.Loss]);

        var highlight = Highlight(SeasonHighlights.Of([player], MinimumGames), SeasonHighlightStatistic.WinStreak);

        Assert.AreEqual(2, highlight.Column.Value(player));
    }

    private static SeasonHighlight Highlight(List<SeasonHighlight> highlights, SeasonHighlightStatistic statistic)
    {
        return highlights.Single(highlight => highlight.Column.Statistic == statistic);
    }

    private static RankingPlayer Player(int position, int games, int tankDamage, int mvpSiDamage)
    {
        return new RankingPlayer(position)
        {
            Position = position,
            Wins = games,
            TankDamage = tankDamage,
            MvpSiDamage = mvpSiDamage
        };
    }
}
