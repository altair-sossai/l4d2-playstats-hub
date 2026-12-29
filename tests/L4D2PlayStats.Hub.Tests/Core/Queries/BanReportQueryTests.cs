using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Enums;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Settings;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core.Queries;

[TestClass]
public class BanReportQueryTests
{
    private const long Alice = 76561198000000001;
    private const long Accused = 76561198000000002;
    private const long Second = 76561198000000003;
    private const long Third = 76561198000000004;
    private static readonly BanActor Administrator = new(HubWebFactory.Administrator, "Admin");

    [TestMethod]
    public async Task APendingRequestIsNotPublic()
    {
        using var hub = await CreateAsync(true);

        var report = await AskAsync(hub);

        Assert.IsNull(await PublicAsync(hub, report));
        Assert.IsNull(await hub.RunAsync(services => services.GetRequiredService<IBanReportQuery>().PublicAsync(999)));
    }

    [TestMethod]
    public async Task AnOpenVoteShowsTheProposalTheTallyAndTheVoters()
    {
        using var hub = await CreateAsync(true);

        var report = await AskAsync(hub);

        await hub.RunAsync(services => services.GetRequiredService<IBanReportService>().OpenVoteAsync(report, new BanProposal(BanScopes.Servers | BanScopes.SiteChat, 1440, null, "Griefing"), 72, Administrator));
        await VoteAsync(hub, report, Alice, true);
        await VoteAsync(hub, report, Second, true);
        await VoteAsync(hub, report, Third, false);

        var request = await PublicAsync(hub, report);
        var names = await hub.RunAsync(services => services.GetRequiredService<IPlayerNameService>().NamesAsync([Accused]));
        var voting = request!.Voting!;
        var lastFileDate = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Matches.MaxAsync(match => match.LastFileDate));
        var timeZone = await hub.RunAsync(services => services.GetRequiredService<ISiteClock>().ZoneAsync());

        Assert.AreEqual(BanReportStatus.Voting, request.Status);
        Assert.AreEqual(Accused.ToString(), request.Player.CommunityId);
        Assert.AreEqual(names[Accused], request.Player.Name);
        Assert.AreEqual(Alice.ToString(), request.RequestedBy.CommunityId);
        Assert.AreEqual("He blocked the door.", request.Reason);
        Assert.AreEqual(1, request.MatchesTogether);
        Assert.AreEqual(0, request.MatchesAgainst);
        Assert.AreEqual(SiteTime.ToUtc(lastFileDate, timeZone), request.LastMatchAt);
        Assert.AreEqual(DateTimeKind.Utc, request.LastMatchAt!.Value.Kind);
        Assert.AreEqual(DateTimeKind.Utc, request.RequestedAt.Kind);
        Assert.AreEqual(DateTimeKind.Utc, voting.StartedAt.Kind);
        Assert.IsTrue(voting.Voters!.All(voter => voter.VotedAt.Kind == DateTimeKind.Utc));
        CollectionAssert.AreEqual(new[] { BanScopes.Servers, BanScopes.SiteChat }, request.Proposal!.Scopes.ToList());
        Assert.AreEqual(1440, request.Proposal.DurationInMinutes);
        Assert.IsFalse(request.Proposal.IsPermanent);
        Assert.AreEqual("Griefing", request.Proposal.Reason);
        Assert.AreEqual(2, voting.InFavor);
        Assert.AreEqual(1, voting.Against);
        Assert.AreEqual(67, voting.InFavorPercent);
        Assert.AreEqual(33, voting.AgainstPercent);
        Assert.AreEqual(0, voting.MissingVotes);
        Assert.AreEqual(3, voting.MinimumVotes);
        Assert.IsFalse(voting.IsPaused);
        Assert.IsNull(voting.ClosedAt);
        Assert.HasCount(3, voting.Voters!);
        Assert.AreEqual(Third.ToString(), voting.Voters!.Single(voter => voter.InFavor == false).Player.CommunityId);
        Assert.IsNull(request.ClosedAt);
    }

    [TestMethod]
    public async Task TheVotersStayHiddenWhenTheSiteHidesTheirNames()
    {
        using var hub = await CreateAsync(false);

        var report = await AskAsync(hub);

        await hub.RunAsync(services => services.GetRequiredService<IBanReportService>().OpenVoteAsync(report, new BanProposal(BanScopes.Servers, null, null, null), 72, Administrator));
        await VoteAsync(hub, report, Alice, true);

        var request = await PublicAsync(hub, report);

        Assert.AreEqual(1, request!.Voting!.InFavor);
        Assert.IsNull(request.Voting.Voters);
        Assert.IsTrue(request.Proposal!.IsPermanent);
        Assert.IsNull(request.Proposal.DurationInMinutes);
        Assert.IsNull(request.Proposal.Reason);
    }

    [TestMethod]
    public async Task AnAnnulledVoteHasNoSide()
    {
        using var hub = await CreateAsync(true);

        var report = await AskAsync(hub);

        await hub.RunAsync(services => services.GetRequiredService<IBanReportService>().OpenVoteAsync(report, new BanProposal(BanScopes.Servers, 1440, null, null), 72, Administrator));
        await VoteAsync(hub, report, Second, true);

        var votes = await hub.RunAsync(services => services.GetRequiredService<IBanReportVoteService>().AllAsync(report));

        await hub.RunAsync(services => services.GetRequiredService<IBanReportVoteService>().AnnulAsync(report, votes[0].Id, true, HubWebFactory.Administrator));

        var voter = (await PublicAsync(hub, report))!.Voting!.Voters!.Single();

        Assert.IsTrue(voter.IsAnnulled);
        Assert.IsNull(voter.InFavor);
    }

    [TestMethod]
    public async Task ARefusedRequestHasTheAnswerButNoVote()
    {
        using var hub = await CreateAsync(true);

        var report = await AskAsync(hub);

        await hub.RunAsync(services => services.GetRequiredService<IBanReportService>().OpenVoteAsync(report, new BanProposal(BanScopes.Servers, 60, null, null), 72, Administrator));
        await hub.RunAsync(services => services.GetRequiredService<IBanReportService>().RefuseAsync(report, "Not enough proof.", Administrator));

        var request = await PublicAsync(hub, report);

        Assert.AreEqual(BanReportStatus.Refused, request!.Status);
        Assert.AreEqual("Not enough proof.", request.Answer);
        Assert.IsNotNull(request.ClosedAt);
        Assert.IsNotNull(request.Voting);
    }

    private static Task<BanRequestResult?> PublicAsync(TestHub hub, int report)
    {
        return hub.RunAsync(services => services.GetRequiredService<IBanReportQuery>().PublicAsync(report));
    }

    private static async Task<int> AskAsync(TestHub hub)
    {
        var report = await hub.RunAsync(services => services.GetRequiredService<IBanReportService>().AskAsync(Alice, "Player 1", Accused, "He blocked the door.", null));

        return report.Id;
    }

    private static Task VoteAsync(TestHub hub, int report, long voter, bool inFavor)
    {
        return hub.RunAsync(services => services.GetRequiredService<IBanReportVoteService>().VoteAsync(report, voter, inFavor));
    }

    private static async Task<TestHub> CreateAsync(bool showVoterNames)
    {
        var hub = new TestHub();

        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, Bans = true, BanRequests = true }));
        await hub.RunAsync(services => services.PlayAsync(new DateTime(2026, 11, 14, 21, 0, 0), [Alice, Accused], [Second, Third]));
        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new BanReportSettings { MinimumVotes = 3, ShowVoterNames = showVoterNames }));

        return hub;
    }
}
