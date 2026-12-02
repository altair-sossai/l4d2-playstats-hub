using System.Net;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Community;
using L4D2PlayStats.Hub.Core.Modules.Community.Enums;
using L4D2PlayStats.Hub.Core.Modules.Community.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Community.Settings;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Community.Support;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;

namespace L4D2PlayStats.Hub.Tests.Web.PublicApi;

[TestClass]
public class PublicApiCommunityTests
{
    private static readonly List<long> TeamA = StatisticsBuilder.Sample().Survivors('A');
    private static readonly List<long> TeamB = StatisticsBuilder.Sample().Survivors('B');

    [TestMethod]
    public async Task TheCommunityRankingIsTheOneOfThePageWithThePatentOfTheSeason()
    {
        using var site = await StartAsync(true);
        using var client = site.Factory.Client();

        var expected = await site.Factory.RunAsync(services => services.GetRequiredService<ICommunityRankingService>().ListAsync());
        var ranking = await JsonAsync(client, "/api/v1/community/ranking?pageSize=100");
        var second = await JsonAsync(client, "/api/v1/community/ranking?pageSize=2&page=2");
        var past = await JsonAsync(client, "/api/v1/community/ranking?pageSize=2&page=99");
        var page = await client.GetStringAsync("/community");
        var first = ranking.GetProperty("items")[0];

        Assert.IsGreaterThan(3, expected.Count);
        Assert.AreEqual(expected.Count, ranking.GetProperty("total").GetInt32());
        CollectionAssert.AreEqual(expected.Select(entry => entry.CommunityId.ToString()).ToList(), Ids(ranking, "player"));
        CollectionAssert.AreEqual(Sorted("position", "player", "rating", "deviation", "comparisons", "wins", "draws", "losses", "patent"), Keys(first));
        CollectionAssert.AreEqual(Sorted("communityId", "steamId", "name", "avatarUrl", "profileUrl"), Keys(first.GetProperty("player")));
        CollectionAssert.AreEqual(Sorted("level", "name", "fullName", "experience", "imageUrl"), Keys(first.GetProperty("patent")));
        Assert.AreEqual(1, first.GetProperty("position").GetInt32());
        Assert.AreEqual(Math.Round((decimal)expected[0].Rating, 2), first.GetProperty("rating").GetDecimal());
        Assert.Contains($"data-player=\"{expected[0].CommunityId}\"", page);
        Assert.Contains($"data-patent=\"{first.GetProperty("patent").GetProperty("fullName").GetString()}\"", page);
        CollectionAssert.AreEqual(new[] { 3, 4 }, second.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("position").GetInt32()).ToList());
        Assert.AreEqual(0, past.GetProperty("items").GetArrayLength());
        Assert.AreEqual(99, past.GetProperty("page").GetInt32());
    }

    [TestMethod]
    public async Task WithoutTheCompetitiveRankingTheCommunityRankingHasNoPatents()
    {
        using var site = await StartAsync(true, false);
        using var client = site.Factory.Client();

        var ranking = await JsonAsync(client, "/api/v1/community/ranking");

        Assert.IsGreaterThan(0, ranking.GetProperty("items").GetArrayLength());
        Assert.IsTrue(ranking.GetProperty("items").EnumerateArray().All(item => !item.TryGetProperty("patent", out _)));
    }

    [TestMethod]
    public async Task TheVotesAreFilteredByVoterAndByComparedPlayer()
    {
        using var site = await StartAsync(true);
        using var client = site.Factory.Client();

        var all = await JsonAsync(client, "/api/v1/community/votes?pageSize=100");
        var byVoter = await JsonAsync(client, $"/api/v1/community/votes?voter={TeamB[0]}&pageSize=100");
        var byPlayer = await JsonAsync(client, $"/api/v1/community/votes?player={TeamA[2]}&pageSize=100");
        var both = await JsonAsync(client, $"/api/v1/community/votes?voter={TeamA[0]}&player={TeamA[2]}");
        var vote = all.GetProperty("items")[0];

        Assert.AreEqual(Votes().Count(item => item.Outcome != CommunityVoteOutcome.UnknownBoth), all.GetProperty("total").GetInt32());
        CollectionAssert.AreEqual(Sorted("id", "voter", "left", "right", "outcome", "votedAt"), Keys(vote));
        Assert.EndsWith("Z", vote.GetProperty("votedAt").GetString()!);
        Assert.AreEqual("SameLevel", vote.GetProperty("outcome").GetString());
        Assert.IsTrue(byVoter.GetProperty("items").EnumerateArray().All(item => item.GetProperty("voter").GetProperty("communityId").GetString() == TeamB[0].ToString()));
        Assert.AreEqual(Votes().Count(item => item.VoterId == TeamB[0]), byVoter.GetProperty("total").GetInt32());
        Assert.AreEqual(Votes().Count(item => item.LeftPlayerId == TeamA[2] || item.RightPlayerId == TeamA[2]), byPlayer.GetProperty("total").GetInt32());
        Assert.AreEqual(Votes().Count(item => item.VoterId == TeamA[0] && (item.LeftPlayerId == TeamA[2] || item.RightPlayerId == TeamA[2])), both.GetProperty("total").GetInt32());
    }

    [TestMethod]
    public async Task TheVotersStayAnonymousForEveryoneWhenTheSiteHidesThem()
    {
        using var site = await StartAsync(false);
        using var visitor = site.Factory.Client();
        using var administrator = site.Factory.Client(HubWebFactory.Administrator);

        var all = await JsonAsync(visitor, "/api/v1/community/votes?pageSize=100");
        var byVoter = await JsonAsync(visitor, $"/api/v1/community/votes?voter={TeamB[0]}&pageSize=100");
        var asAdministrator = await JsonAsync(administrator, "/api/v1/community/votes?pageSize=99");
        var page = await administrator.GetStringAsync("/community/votes");

        Assert.AreEqual(all.GetProperty("total").GetInt32(), byVoter.GetProperty("total").GetInt32());
        Assert.IsTrue(all.GetProperty("items").EnumerateArray().All(item => !item.TryGetProperty("voter", out _)));
        Assert.IsTrue(asAdministrator.GetProperty("items").EnumerateArray().All(item => !item.TryGetProperty("voter", out _)));
        Assert.Contains($"data-block-voter=\"{TeamB[0]}\"", page);
    }

    [TestMethod]
    public async Task AnInvalidFilterIsABadRequest()
    {
        using var site = await StartAsync(true);
        using var client = site.Factory.Client();

        var voter = await ProblemAsync(client, "/api/v1/community/votes?voter=someone", HttpStatusCode.BadRequest);
        var player = await ProblemAsync(client, "/api/v1/community/votes?player=123", HttpStatusCode.BadRequest);
        var size = await ProblemAsync(client, "/api/v1/community/ranking?pageSize=101", HttpStatusCode.BadRequest);

        Assert.IsTrue(voter.GetProperty("errors").TryGetProperty("voter", out _));
        Assert.IsTrue(player.GetProperty("errors").TryGetProperty("player", out _));
        Assert.IsTrue(size.GetProperty("errors").TryGetProperty("pageSize", out _));
    }

    [TestMethod]
    public async Task WithTheCommunityRankingOffEveryEndpointIsNotFound()
    {
        using var site = new CommunityWebSite();
        using var client = site.Factory.Client();

        await site.StartAsync(new CommunityRankingSettings(), false);

        await ProblemAsync(client, "/api/v1/community/ranking", HttpStatusCode.NotFound);
        await ProblemAsync(client, "/api/v1/community/votes", HttpStatusCode.NotFound);
    }

    private static async Task<CommunityWebSite> StartAsync(bool showVoters, bool ranking = true)
    {
        var site = new CommunityWebSite();

        await site.StartAsync(new CommunityRankingSettings { MinimumMatchesToVote = 1, MinimumComparisonsToBeListed = 1, ShowVoterNames = showVoters }, true, ranking);
        await site.Factory.RunAsync(async services =>
        {
            var dbContext = services.GetRequiredService<HubDbContext>();
            var now = DateTime.UtcNow.AddHours(-1);
            var votes = Votes();

            for (var index = 0; index < votes.Count; index++)
                dbContext.Set<CommunityVote>().Add(new CommunityVote
                {
                    VoterId = votes[index].VoterId,
                    LeftPlayerId = votes[index].LeftPlayerId,
                    RightPlayerId = votes[index].RightPlayerId,
                    Outcome = votes[index].Outcome,
                    CreatedAtUtc = now.AddMinutes(index),
                    SiteDay = now.Date
                });

            await dbContext.SaveChangesAsync();
            await services.GetRequiredService<ICommunityRankingService>().RebuildAsync();
        });

        return site;
    }

    private static List<(long VoterId, long LeftPlayerId, long RightPlayerId, CommunityVoteOutcome Outcome)> Votes()
    {
        return
        [
            (TeamA[0], TeamA[1], TeamA[2], CommunityVoteOutcome.Left),
            (TeamA[0], TeamA[2], TeamA[3], CommunityVoteOutcome.Right),
            (TeamA[0], TeamB[0], TeamB[1], CommunityVoteOutcome.Left),
            (TeamA[1], TeamB[2], TeamB[3], CommunityVoteOutcome.Right),
            (TeamA[1], TeamA[0], TeamB[0], CommunityVoteOutcome.UnknownBoth),
            (TeamB[0], TeamA[0], TeamA[3], CommunityVoteOutcome.Left),
            (TeamB[0], TeamB[1], TeamA[2], CommunityVoteOutcome.Right),
            (TeamB[0], TeamB[3], TeamA[1], CommunityVoteOutcome.SameLevel)
        ];
    }

    private static List<string?> Ids(JsonElement page, string property)
    {
        return [.. page.GetProperty("items").EnumerateArray().Select(item => item.GetProperty(property).GetProperty("communityId").GetString())];
    }
}
