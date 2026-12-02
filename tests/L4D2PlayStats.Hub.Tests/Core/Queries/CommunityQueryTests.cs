using L4D2PlayStats.Hub.Core.Modules.Community.Enums;
using L4D2PlayStats.Hub.Core.Modules.Community.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Community.Settings;
using L4D2PlayStats.Hub.Core.Modules.Patents.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Community.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core.Queries;

[TestClass]
public class CommunityQueryTests
{
    [TestMethod]
    public async Task TheRankingIsTheOneOfTheCommunityPageWithThePatentOfTheSeason()
    {
        using var community = await VotedAsync();

        var expected = await community.RankingAsync();
        var ranking = await QueryAsync(community, query => query.RankingAsync(1, 100));
        var rows = await QueryAsync(community, query => query.RankingRowsAsync(1, 100));
        var season = await community.Hub.RunAsync(services => services.GetRequiredService<IRankingService>().CurrentAsync());
        var scale = await community.Hub.RunAsync(services => services.GetRequiredService<IPatentService>().ScaleAsync());
        var first = ranking.Items[0];
        var experience = season.FirstOrDefault(player => player.CommunityId == expected[0].CommunityId)?.Experience ?? 0;

        Assert.IsNotEmpty(expected);
        Assert.AreEqual(expected.Count, ranking.Total);
        CollectionAssert.AreEqual(expected.Select(entry => entry.CommunityId.ToString()).ToList(), ranking.Items.Select(entry => entry.Player.CommunityId).ToList());
        CollectionAssert.AreEqual(expected.Select(entry => entry.Position).ToList(), ranking.Items.Select(entry => entry.Position).ToList());
        Assert.AreEqual(Math.Round((decimal)expected[0].Rating, 2), first.Rating);
        Assert.AreEqual(Math.Round((decimal)expected[0].Deviation, 2), first.Deviation);
        Assert.AreEqual(expected[0].Comparisons, first.Comparisons);
        Assert.AreEqual(expected[0].Wins + expected[0].Draws + expected[0].Losses, first.Wins + first.Draws + first.Losses);
        Assert.AreEqual(scale.For(experience).Level, first.Patent!.Level);
        Assert.AreEqual(rows.Items[0].Patent!.Level, first.Patent.Level);
        Assert.AreEqual($"/avatar/{expected[0].CommunityId}", first.Player.AvatarUrl);
    }

    [TestMethod]
    public async Task WithoutTheCompetitiveRankingThereAreNoPatents()
    {
        using var community = await VotedAsync();

        await community.SaveAsync(new ModuleSettings { Ranking = false, CommunityRanking = true });

        var ranking = await QueryAsync(community, query => query.RankingAsync(1, 100));
        var rows = await QueryAsync(community, query => query.RankingRowsAsync(1, 100));

        Assert.IsNotEmpty(ranking.Items);
        Assert.IsTrue(ranking.Items.All(entry => entry.Patent == null));
        Assert.IsTrue(rows.Items.All(row => row.Patent == null));
    }

    [TestMethod]
    public async Task APagePastTheLastOneHasNoItems()
    {
        using var community = await VotedAsync();

        var ranking = await QueryAsync(community, query => query.RankingAsync(50, 2));
        var votes = await QueryAsync(community, query => query.VotesAsync(null, null, 500, 2));
        var rows = await QueryAsync(community, query => query.RankingRowsAsync(50, 2));

        Assert.IsEmpty(ranking.Items);
        Assert.AreEqual(50, ranking.Number);
        Assert.IsGreaterThan(0, ranking.Total);
        Assert.IsEmpty(votes.Items);
        Assert.AreEqual(500, votes.Number);
        Assert.AreEqual(rows.TotalPages, rows.Number);
        Assert.IsNotEmpty(rows.Items);
    }

    [TestMethod]
    public async Task TheVotersAreShownAndFilteredOnlyWhenTheSiteShowsThem()
    {
        using var community = await VotedAsync();

        var votes = await community.VotesAsync();
        var voter = votes[0].VoterId;
        var player = votes[0].LeftPlayerId;
        var shown = await QueryAsync(community, query => query.VotesAsync(null, null, 1, 100));
        var byVoter = await QueryAsync(community, query => query.VotesAsync(voter, null, 1, 100));
        var byPlayer = await QueryAsync(community, query => query.VotesAsync(null, player, 1, 100));

        Assert.AreEqual(votes.Count(vote => vote.Outcome is CommunityVoteOutcome.Left or CommunityVoteOutcome.Right or CommunityVoteOutcome.SameLevel), shown.Total);
        Assert.IsTrue(shown.Items.All(vote => vote.Voter != null));
        CollectionAssert.AreEqual(shown.Items.Select(vote => vote.Id).OrderDescending().ToList(), shown.Items.Select(vote => vote.Id).ToList());
        Assert.IsTrue(byVoter.Items.All(vote => vote.Voter!.CommunityId == voter.ToString()));
        Assert.IsLessThan(shown.Total, byVoter.Total);
        Assert.IsTrue(byPlayer.Items.All(vote => vote.Left.CommunityId == player.ToString() || vote.Right.CommunityId == player.ToString()));

        await community.SaveAsync(new CommunityRankingSettings { MinimumMatchesToVote = 1, VotesPerDay = 1000, MinimumComparisonsToBeListed = 1, MaximumComparisonsPerPlayer = 0, ShowVoterNames = false });

        var hidden = await QueryAsync(community, query => query.VotesAsync(voter, null, 1, 100));
        var page = await QueryAsync(community, query => query.VotesPageAsync(voter, null, false, 1, 100));
        var moderated = await QueryAsync(community, query => query.VotesPageAsync(voter, null, true, 1, 100));
        var voters = await QueryAsync(community, query => query.ParticipantsAsync(true, null, false, 1, 100));
        var revealed = await QueryAsync(community, query => query.ParticipantsAsync(true, null, true, 1, 100));
        var compared = await QueryAsync(community, query => query.ParticipantsAsync(false, null, false, 1, 100));

        Assert.AreEqual(shown.Total, hidden.Total);
        Assert.IsTrue(hidden.Items.All(vote => vote.Voter == null));
        Assert.IsFalse(page.ShowVoters);
        Assert.IsNull(page.VoterId);
        Assert.IsNull(page.VoterName);
        Assert.AreEqual(shown.Total, page.Votes.Total);
        Assert.IsTrue(moderated.ShowVoters);
        Assert.AreEqual(voter, moderated.VoterId);
        Assert.AreEqual(byVoter.Total, moderated.Votes.Total);
        Assert.IsNotEmpty(moderated.Participants);
        Assert.AreEqual(0, voters.Total);
        Assert.IsGreaterThan(0, revealed.Total);
        Assert.IsGreaterThan(0, compared.Total);
    }

    [TestMethod]
    public async Task TheVotesPageNamesTheFilteredPlayersAndRatesTheComparedOne()
    {
        using var community = await VotedAsync();

        var votes = await community.VotesAsync();
        var player = votes[0].LeftPlayerId;
        var ratings = await community.RatingsAsync();
        var page = await QueryAsync(community, query => query.VotesPageAsync(votes[0].VoterId, player, false, 1, 30));

        Assert.IsTrue(page.ShowVoters);
        Assert.AreEqual(votes[0].VoterId, page.VoterId);
        Assert.IsFalse(string.IsNullOrEmpty(page.VoterName));
        Assert.AreEqual(player, page.PlayerId);
        Assert.IsFalse(string.IsNullOrEmpty(page.PlayerName));
        Assert.AreEqual(ratings.Single(rating => rating.CommunityId == player).Rating, page.PlayerRating!.Rating);
        Assert.IsTrue(page.Votes.Items.All(vote => vote.VoterId == votes[0].VoterId && (vote.LeftPlayerId == player || vote.RightPlayerId == player)));
    }

    private static async Task<CommunityTestHub> VotedAsync()
    {
        var community = new CommunityTestHub();

        await community.StartAsync(new CommunityRankingSettings { MinimumMatchesToVote = 1, VotesPerDay = 1000, MinimumComparisonsToBeListed = 1, MaximumComparisonsPerPlayer = 0, ShowVoterNames = true });
        await community.SaveAsync(new ModuleSettings { Ranking = true, CommunityRanking = true });
        await community.AnswerEverythingAsync(community.TeamA[0], CommunityVoteOutcome.Left);
        await community.AnswerEverythingAsync(community.TeamB[0], CommunityVoteOutcome.Right);
        await community.AnswerEverythingAsync(community.TeamA[1], CommunityVoteOutcome.SameLevel);

        return community;
    }

    private static Task<T> QueryAsync<T>(CommunityTestHub community, Func<ICommunityQuery, Task<T>> action)
    {
        return community.Hub.RunAsync(services => action(services.GetRequiredService<ICommunityQuery>()));
    }
}
