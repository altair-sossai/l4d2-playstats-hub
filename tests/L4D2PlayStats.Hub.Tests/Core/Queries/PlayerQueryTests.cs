using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core.Queries;

[TestClass]
public class PlayerQueryTests
{
    private const long Stranger = 76561198000000999;
    private const long Smurf = 76561198000000998;
    private const string HomeAddress = "200.100.50.1";

    private static readonly DateTime Night = new(2026, 11, 14, 21, 0, 0);

    [TestMethod]
    public async Task TheDetailsOfARankedPlayerHaveEveryBlockOfThePlayerPage()
    {
        using var hub = new TestHub();

        await RankingQueryTests.UploadMatchAsync(hub, Night);

        var details = await DetailsAsync(hub, StatisticsBuilder.PlayerA1);

        Assert.IsNotNull(details);
        Assert.AreEqual(RankingPeriodKind.Season, details.Period.Kind);
        Assert.AreEqual(StatisticsBuilder.PlayerA1.ToString(CultureInfo.InvariantCulture), details.Ranking.Player.CommunityId);
        Assert.IsNotEmpty(details.PreviousNames);
        CollectionAssert.AreEqual(new[] { MatchOutcome.Win }, details.MatchHistory.ToList());
        Assert.AreEqual("Dark Carnival", details.Campaigns.Single().Name);
        Assert.AreEqual(1, details.Campaigns.Single().Games);
        Assert.HasCount(7, details.Relations);
        Assert.AreEqual(3, details.Relations.Count(relation => relation.Together.Games > 0));
        Assert.AreEqual(4, details.Relations.Count(relation => relation.Against.Games > 0));
        Assert.IsTrue(details.Relations.All(relation => relation.Position != null));
        Assert.AreEqual("/matches/" + details.RecentMatches.Single().Id, details.RecentMatches.Single().Url);
        Assert.AreEqual(2, details.RecentMatches.Single().MapCount);
    }

    [TestMethod]
    public async Task APlayerOutsideTheRankingHasNoDetails()
    {
        using var hub = new TestHub();

        await RankingQueryTests.UploadMatchAsync(hub, Night);

        Assert.IsNull(await DetailsAsync(hub, Stranger));
    }

    [TestMethod]
    public async Task TheRelatedAccountsFollowThePrivacySettings()
    {
        using var hub = new TestHub();

        await RankingQueryTests.UploadMatchAsync(hub, Night);
        await ConnectAsync(hub, StatisticsBuilder.PlayerA1, "Main");
        await ConnectAsync(hub, Smurf, "Smurf account");

        var everyone = await DetailsAsync(hub, StatisticsBuilder.PlayerA1);

        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new PrivacySettings { RelatedAccounts = RelatedAccountsVisibility.Administrators }));

        var visitor = await DetailsAsync(hub, StatisticsBuilder.PlayerA1);
        var period = await hub.RunAsync(services => services.GetRequiredService<IRankingQuery>().CurrentAsync());
        var administrator = await hub.RunAsync(services => services.GetRequiredService<IPlayerQuery>().FindAsync(period, StatisticsBuilder.PlayerA1, null, true));

        Assert.AreEqual("Smurf account", everyone!.RelatedAccounts!.Single().Player.Name);
        Assert.AreEqual(Smurf.ToString(CultureInfo.InvariantCulture), everyone.RelatedAccounts!.Single().Player.CommunityId);
        Assert.AreEqual(DateTimeKind.Utc, everyone.RelatedAccounts!.Single().LastConnectedAt.Kind);
        Assert.IsNull(visitor!.RelatedAccounts);
        Assert.HasCount(1, administrator!.RelatedPlayers!);
    }

    [TestMethod]
    public async Task TwoPlayersAreComparedWithTheirMatchesTogetherAndAgainst()
    {
        using var hub = new TestHub();

        await RankingQueryTests.UploadMatchAsync(hub, Night);

        var opponent = StatisticsBuilder.Sample().Survivors('B')[0];
        var teammate = StatisticsBuilder.Sample().Survivors('A').First(id => id != StatisticsBuilder.PlayerA1);
        var period = await hub.RunAsync(services => services.GetRequiredService<IRankingQuery>().CurrentAsync());
        var against = await hub.RunAsync(services => services.GetRequiredService<IPlayerQuery>().CompareAsync(period, StatisticsBuilder.PlayerA1, opponent));
        var together = await hub.RunAsync(services => services.GetRequiredService<IPlayerQuery>().CompareAsync(period, StatisticsBuilder.PlayerA1, teammate));
        var stranger = await hub.RunAsync(services => services.GetRequiredService<IPlayerQuery>().CompareAsync(period, StatisticsBuilder.PlayerA1, Stranger));

        Assert.AreEqual(opponent.ToString(CultureInfo.InvariantCulture), against!.Second.Player.CommunityId);
        Assert.AreEqual(1, against.HeadToHead!.Against.Games);
        Assert.AreEqual(1, against.HeadToHead.Against.Wins);
        Assert.AreEqual(0, against.HeadToHead.Together.Games);
        Assert.AreEqual(1, together!.HeadToHead!.Together.Wins);
        Assert.AreEqual("Dark Carnival", against.Campaigns.Single().Name);
        Assert.IsNotNull(against.Campaigns.Single().First);
        Assert.IsNotNull(against.Campaigns.Single().Second);
        Assert.HasCount(1, against.RecentMatches);
        Assert.IsNull(stranger);
    }

    private static Task<PlayerDetailsResult?> DetailsAsync(TestHub hub, long communityId)
    {
        return hub.RunAsync(async services =>
        {
            var period = await services.GetRequiredService<IRankingQuery>().CurrentAsync();

            return await services.GetRequiredService<IPlayerQuery>().DetailsAsync(period, communityId);
        });
    }

    private static Task ConnectAsync(TestHub hub, long communityId, string name)
    {
        var command = new PlayerConnectionCommand { CommunityId = communityId.ToString(CultureInfo.InvariantCulture), IpAddress = HomeAddress, Name = name };

        return hub.RunAsync(services => services.GetRequiredService<IPlayerConnectionService>().RegisterAsync(command));
    }
}
