using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Enums;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Extensions;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Settings;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Core.BanReports;

[TestClass]
public class BanReportTests
{
    private const long Alice = 76561198000000001;
    private const long Accused = 76561198000000002;
    private const long Second = 76561198000000003;
    private const long Third = 76561198000000004;
    private const long Stranger = 76561198000000009;
    private static readonly BanActor Administrator = new(HubWebFactory.Administrator, "Admin");
    private static readonly BanProposal Proposal = new(BanScopes.Servers, 1440, null, "Griefing");

    [TestMethod]
    public async Task ARequestWaitsForTheAdministrationAndTellsOnlyTheAdministrators()
    {
        using var hub = await CreateAsync();

        var report = await AskAsync(hub, Alice, Accused, "  He killed the whole team. https://example.com/clip  ");

        Assert.AreEqual(BanReportStatus.Pending, report.Status);
        Assert.AreEqual("He killed the whole team. https://example.com/clip", report.Reason);
        Assert.IsNull(report.PublishedAtUtc);
        Assert.AreEqual("{0} asked for the ban of {1}.", (await TextsAsync(hub, HubWebFactory.Administrator, true)).First());
        Assert.IsEmpty(await TextsAsync(hub, Second, false));
        Assert.AreEqual(0, (await hub.RunAsync(services => Reports(services).PublicPageAsync(BanReportListFilter.Open, 1, 20))).Total);
        Assert.AreEqual(1, await hub.RunAsync(services => Reports(services).WaitingAsync()));
    }

    [TestMethod]
    public async Task ThePlayerAndTheReasonAreMandatoryAndTheReasonIsCutAtTheLimit()
    {
        using var hub = await CreateAsync();

        Assert.AreEqual(CoreConsts.BanReportReasonMessage, await RefusedAsync(hub, Alice, Accused, "   "));
        Assert.AreEqual(CoreConsts.BanReportInvalidPlayerMessage, await RefusedAsync(hub, Alice, 12, "Reason"));
        Assert.AreEqual(CoreConsts.BanReportInvalidPlayerMessage, await RefusedAsync(hub, Alice, null, "Reason"));
        Assert.AreEqual(CoreConsts.BanReportSelfMessage, await RefusedAsync(hub, Alice, Alice, "Reason"));

        var report = await AskAsync(hub, Alice, Accused, new string('x', 5000));

        Assert.AreEqual(2000, report.Reason.Length);
    }

    [TestMethod]
    public async Task OnlyAPlayerOfTheSameMatchCanAskTogetherOrAgainst()
    {
        using var hub = await CreateAsync();

        var never = await RefusedAsync(hub, Stranger, Accused, "Reason");

        await AskAsync(hub, Alice, Accused, "Played together");
        await AskAsync(hub, Alice, Third, "Played against");

        Assert.AreEqual(CoreConsts.BanReportNeverPlayedMessage, never);
    }

    [TestMethod]
    public async Task ThereIsOneOpenRequestForEachAccusedPlayer()
    {
        using var hub = await CreateAsync();

        var first = await AskAsync(hub, Alice, Accused, "First");
        var second = await RefusedAsync(hub, Second, Accused, "Second");

        await hub.RunAsync(services => Reports(services).CancelAsync(first.Id, Alice));
        await AskAsync(hub, Second, Accused, "Second");

        Assert.AreEqual(CoreConsts.BanReportAlreadyOpenMessage, second);
    }

    [TestMethod]
    public async Task TwoRequestsAtTheSameTimeAboutTheSamePlayerLeaveOnlyOne()
    {
        using var hub = await CreateAsync();

        var results = await Task.WhenAll(new[] { Alice, Second, Third }.Select(async requester =>
        {
            try
            {
                await AskAsync(hub, requester, Accused, "At the same time");

                return true;
            }
            catch (BanReportException)
            {
                return false;
            }
        }));

        Assert.AreEqual(1, results.Count(sent => sent));
        Assert.AreEqual(1, await hub.RunAsync(services => Reports(services).WaitingAsync()));
    }

    [TestMethod]
    public async Task EachPlayerHasAConfigurableNumberOfOpenRequests()
    {
        using var hub = await CreateAsync();

        var first = await AskAsync(hub, Alice, Accused, "One");
        await AskAsync(hub, Alice, Second, "Two");

        Assert.AreEqual(CoreConsts.BanReportLimitMessage, await RefusedAsync(hub, Alice, Third, "Three"));

        await RefuseAsync(hub, first.Id, "No proof");
        await AskAsync(hub, Alice, Third, "Three");
        await SettingsAsync(hub, new BanReportSettings { OpenPerPlayer = 1 });

        Assert.AreEqual(CoreConsts.BanReportLimitMessage, await RefusedAsync(hub, Second, Accused, "One", Alice));
    }

    [TestMethod]
    public async Task ABlockedPlayerCannotAskAndThePendingRequestsCanBeRefusedTogether()
    {
        using var hub = await CreateAsync();

        await AskAsync(hub, Alice, Accused, "One");
        await AskAsync(hub, Alice, Second, "Two");
        await hub.RunAsync(services => services.BanAsync(Alice, BanScopes.BanRequests, "Abuse"));

        var refused = await hub.RunAsync(services => Reports(services).RefusePendingOfAsync(Alice, "Blocked", Administrator));

        Assert.AreEqual(2, refused);
        Assert.AreEqual(CoreConsts.BanReportBlockedMessage, await RefusedAsync(hub, Alice, Third, "Three"));
        Assert.AreEqual(0, await hub.RunAsync(services => Reports(services).WaitingAsync()));
    }

    [TestMethod]
    public async Task APausedSiteABannedPlayerAndTooFewMatchesAreRefused()
    {
        using var hub = await CreateAsync();

        await PauseTests.PauseAsync(hub, SiteAction.BanRequests);
        Assert.AreEqual(CoreConsts.BanReportPausedMessage, await RefusedAsync(hub, Alice, Accused, "Reason"));
        await PauseTests.ResumeAsync(hub, SiteAction.BanRequests);

        await SettingsAsync(hub, new BanReportSettings { MinimumMatchesToAsk = 5 });
        Assert.AreEqual(CoreConsts.BanReportTooFewMatchesMessage, await RefusedAsync(hub, Alice, Accused, "Reason"));
        await SettingsAsync(hub, new BanReportSettings());

        await hub.RunAsync(services => services.BanAsync(Accused, BanScopes.Servers, "Cheating"));
        Assert.AreEqual(CoreConsts.BanReportAlreadyBannedMessage, await RefusedAsync(hub, Alice, Accused, "Reason"));
    }

    [TestMethod]
    public async Task ARefusalNeedsAReasonStaysPrivateAndMakesEveryoneWait()
    {
        using var hub = await CreateAsync();

        var report = await AskAsync(hub, Alice, Accused, "Reason");
        var empty = await Assert.ThrowsExactlyAsync<BanReportException>(() => RefuseAsync(hub, report.Id, " "));

        await RefuseAsync(hub, report.Id, "No proof");

        var again = await Assert.ThrowsExactlyAsync<BanReportException>(() => RefuseAsync(hub, report.Id, "No proof"));
        var closed = await FindAsync(hub, report.Id);

        Assert.AreEqual(CoreConsts.BanReportRefusalMessage, empty.Message);
        Assert.AreEqual(CoreConsts.BanReportClosedMessage, again.Message);
        Assert.AreEqual(BanReportStatus.Refused, closed.Status);
        Assert.AreEqual("No proof", closed.Decision);
        Assert.IsNull(closed.PublishedAtUtc);
        Assert.AreEqual("The administration refused your request for the ban of {0}: {1}", (await TextsAsync(hub, Alice, false)).Single());
        Assert.IsEmpty(await TextsAsync(hub, Second, false));
        Assert.AreEqual(0, (await hub.RunAsync(services => Reports(services).PublicPageAsync(BanReportListFilter.Closed, 1, 20))).Total);
        Assert.AreEqual(CoreConsts.BanReportTooSoonMessage, await RefusedAsync(hub, Second, Accused, "Again"));

        hub.Clock.Advance(TimeSpan.FromDays(31));

        await AskAsync(hub, Second, Accused, "Again");
    }

    [TestMethod]
    public async Task ADirectBanAppliesTheBanPublishesTheRequestAndTellsEveryone()
    {
        using var hub = await CreateAsync();

        var report = await AskAsync(hub, Alice, Accused, "Reason");

        await hub.RunAsync(services => Reports(services).BanAsync(report.Id, Proposal with { Scopes = BanScopes.Servers | BanScopes.SiteChat }, "Clear case", Administrator));

        var closed = await FindAsync(hub, report.Id);
        var ban = await hub.RunAsync(services => services.BanOfAsync(Accused, BanScopes.Servers));

        Assert.AreEqual(BanReportStatus.Banned, closed.Status);
        Assert.IsNotNull(closed.PublishedAtUtc);
        Assert.AreEqual("Clear case", closed.Decision);
        Assert.AreEqual(report.Id, ban!.ReportId);
        Assert.AreEqual(BanScopes.Servers | BanScopes.SiteChat, ban.Scopes);
        Assert.AreEqual("Griefing", ban.Reason);
        Assert.AreEqual(hub.Clock.UtcNow.AddDays(1), ban.EndsAtUtc);
        Assert.AreEqual("{0} was banned by the administration after a request.", (await TextsAsync(hub, Second, false)).Single());
        Assert.AreEqual(1, (await hub.RunAsync(services => Reports(services).PublicPageAsync(BanReportListFilter.Closed, 1, 20))).Total);
    }

    [TestMethod]
    public async Task TheAccusedAdministratorDoesNotDecideTheirOwnRequest()
    {
        using var hub = await CreateAsync();

        var report = await AskAsync(hub, Alice, Accused, "Reason");
        var actor = new BanActor(Accused, "Accused");
        var refuse = await Assert.ThrowsExactlyAsync<BanReportException>(() => hub.RunAsync(services => Reports(services).RefuseAsync(report.Id, "No", actor)));
        var vote = await Assert.ThrowsExactlyAsync<BanReportException>(() => hub.RunAsync(services => Reports(services).OpenVoteAsync(report.Id, Proposal, 72, actor)));

        Assert.AreEqual(CoreConsts.BanReportOwnDecisionMessage, refuse.Message);
        Assert.AreEqual(CoreConsts.BanReportOwnDecisionMessage, vote.Message);
    }

    [TestMethod]
    public async Task AVoteNeedsWhatToBlockAnEndAndHours()
    {
        using var hub = await CreateAsync();

        var report = await AskAsync(hub, Alice, Accused, "Reason");

        Assert.AreEqual(CoreConsts.BanReportScopesMessage, (await Assert.ThrowsExactlyAsync<BanReportException>(() => OpenAsync(hub, report.Id, Proposal with { Scopes = BanScopes.None }))).Message);
        Assert.AreEqual(CoreConsts.BanReportEndMessage, (await Assert.ThrowsExactlyAsync<BanReportException>(() => OpenAsync(hub, report.Id, Proposal with { EndsAtUtc = hub.Clock.UtcNow.AddDays(-1) }))).Message);
        Assert.AreEqual(CoreConsts.BanReportHoursMessage, (await Assert.ThrowsExactlyAsync<BanReportException>(() => OpenAsync(hub, report.Id, Proposal, 0))).Message);
    }

    [TestMethod]
    public async Task AnOpenVoteIsPublicAndEveryoneIsAskedToVote()
    {
        using var hub = await CreateAsync();

        var report = await VotingAsync(hub);
        var open = await hub.RunAsync(services => Reports(services).PublicPageAsync(BanReportListFilter.Open, 1, 20));

        Assert.AreEqual(report.Id, open.Items.Single().Id);
        Assert.AreEqual("The community is voting on the ban of {0}. Read the request and vote in favor or against.", (await TextsAsync(hub, Stranger, false)).Single());
        Assert.AreEqual(hub.Clock.UtcNow.AddHours(72), report.VotingEndsAtUtc);
        Assert.AreEqual(3, report.MinimumVotes);
        Assert.AreEqual(60, report.MinimumPercent);
    }

    [TestMethod]
    public async Task TheVotesInProgressTakeTheNewRulesOnlyWhenAsked()
    {
        using var hub = await CreateAsync();

        var report = await VotingAsync(hub);

        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new BanReportSettings { MinimumVotes = 4, MinimumPercent = 75 }));

        var kept = await hub.RunAsync(services => Reports(services).FindAsync(report.Id));
        var own = await hub.RunAsync(services => Reports(services).ApplyRulesAsync(new BanActor(Accused, "Accused")));
        var changed = await hub.RunAsync(services => Reports(services).ApplyRulesAsync(new BanActor(Stranger, "Administrator")));
        var again = await hub.RunAsync(services => Reports(services).ApplyRulesAsync(new BanActor(Stranger, "Administrator")));
        var now = await hub.RunAsync(services => Reports(services).FindAsync(report.Id));

        Assert.AreEqual(60, kept!.MinimumPercent);
        Assert.AreEqual(0, own);
        Assert.AreEqual(1, changed);
        Assert.AreEqual(0, again);
        Assert.AreEqual(75, now!.MinimumPercent);
        Assert.AreEqual(4, now.MinimumVotes);
        Assert.IsTrue(now.IsApprovedBy(new BanReportTally(3, 1)));
        Assert.IsFalse(now.IsApprovedBy(new BanReportTally(2, 1)));
        Assert.AreEqual(1, now.MissingVotes(new BanReportTally(2, 1)));
        Assert.AreEqual(0, now.MissingVotes(new BanReportTally(5, 1)));
    }

    [TestMethod]
    public async Task EachPlayerVotesOnceAndCanChangeTheVote()
    {
        using var hub = await CreateAsync();

        var report = await VotingAsync(hub);

        await VoteAsync(hub, report.Id, Alice, true);
        await VoteAsync(hub, report.Id, Second, true);
        await VoteAsync(hub, report.Id, Alice, false);
        await VoteAsync(hub, report.Id, Alice, false);

        var tally = await TallyAsync(hub, report.Id);
        var mine = await hub.RunAsync(services => Votes(services).OfVoterAsync(report.Id, Alice));
        var listed = await hub.RunAsync(services => Votes(services).AllOfVoterAsync([report.Id, 999], Second));
        var others = await hub.RunAsync(services => Votes(services).AllOfVoterAsync([report.Id], Third));

        Assert.AreEqual(new BanReportTally(1, 1), tally);
        Assert.AreEqual(50, tally.YesPercent);
        Assert.IsTrue(listed.Single().Value);
        Assert.IsEmpty(others);
        Assert.IsFalse(mine!.InFavor);
        Assert.IsNotNull(mine.ChangedAtUtc);
    }

    [TestMethod]
    public async Task TheAccusedTheBannedAndWhoNeverPlayedDoNotVote()
    {
        using var hub = await CreateAsync();

        var report = await VotingAsync(hub);

        await hub.RunAsync(services => services.BanAsync(Second, BanScopes.Servers, "Cheating"));
        await hub.RunAsync(services => services.BanAsync(Third, BanScopes.BanVotes, "Fake accounts"));

        Assert.AreEqual(CoreConsts.BanReportAccusedVoteMessage, await VoteRefusedAsync(hub, report.Id, Accused));
        Assert.AreEqual(CoreConsts.BanReportBannedVoteMessage, await VoteRefusedAsync(hub, report.Id, Second));
        Assert.AreEqual(CoreConsts.BanReportBannedVoteMessage, await VoteRefusedAsync(hub, report.Id, Third));
        Assert.AreEqual(CoreConsts.BanReportVoteTooFewMatchesMessage, await VoteRefusedAsync(hub, report.Id, Stranger));
        Assert.AreEqual(CoreConsts.BanReportNotFoundMessage, await VoteRefusedAsync(hub, 999, Alice));
    }

    [TestMethod]
    public async Task AnApprovedVoteWaitsForTheAdministrationToApplyTheBan()
    {
        using var hub = await CreateAsync();

        var report = await VotingAsync(hub);

        foreach (var voter in new[] { Alice, Second, Third })
            await VoteAsync(hub, report.Id, voter, voter != Third);

        Assert.AreEqual(0, await RefreshAsync(hub));

        hub.Clock.Advance(TimeSpan.FromHours(73));

        Assert.AreEqual(CoreConsts.BanReportNotVotingMessage, await VoteRefusedAsync(hub, report.Id, Alice));
        Assert.AreEqual(1, await RefreshAsync(hub));

        var waiting = await FindAsync(hub, report.Id);

        Assert.AreEqual(BanReportStatus.AwaitingDecision, waiting.Status);
        Assert.IsNull(await hub.RunAsync(services => services.BanOfAsync(Accused, BanScopes.Servers)));
        Assert.Contains("The community voted in favor of the ban of {0}. Apply the ban or refuse it.", await TextsAsync(hub, HubWebFactory.Administrator, true));

        await hub.RunAsync(services => Reports(services).BanAsync(report.Id, Proposal, null, Administrator));

        Assert.AreEqual(BanReportStatus.Banned, (await FindAsync(hub, report.Id)).Status);
        Assert.IsNotNull(await hub.RunAsync(services => services.BanOfAsync(Accused, BanScopes.Servers)));
        Assert.AreEqual("{0} was banned after the vote of the community.", (await TextsAsync(hub, Second, false)).First());
    }

    [TestMethod]
    [DataRow(2, 0)]
    [DataRow(1, 2)]
    public async Task AVoteWithoutTheMinimumOrTheMajorityIsRejected(int yes, int no)
    {
        using var hub = await CreateAsync();

        var report = await VotingAsync(hub);
        var voters = new[] { Alice, Second, Third };

        for (var index = 0; index < yes + no; index++)
            await VoteAsync(hub, report.Id, voters[index], index < yes);

        hub.Clock.Advance(TimeSpan.FromHours(73));
        await RefreshAsync(hub);

        Assert.AreEqual(BanReportStatus.Rejected, (await FindAsync(hub, report.Id)).Status);
        Assert.AreEqual("The vote on the ban of {0} ended and the player was not banned.", (await TextsAsync(hub, Stranger, false)).First());
        Assert.IsNull(await hub.RunAsync(services => services.BanOfAsync(Accused, BanScopes.Servers)));
        Assert.AreEqual(CoreConsts.BanReportTooSoonMessage, await RefusedAsync(hub, Second, Accused, "Again"));
    }

    [TestMethod]
    public async Task TheAdministrationEndsAVoteBeforeTimeAndAnnulledVotesDoNotCount()
    {
        using var hub = await CreateAsync();

        var report = await VotingAsync(hub);

        foreach (var voter in new[] { Alice, Second, Third })
            await VoteAsync(hub, report.Id, voter, true);

        var votes = await hub.RunAsync(services => Votes(services).PageAsync(report.Id, 1, 20));
        var fake = votes.Items.Single(vote => vote.VoterId == Third);

        await hub.RunAsync(services => Votes(services).AnnulAsync(report.Id, fake.Id, true, HubWebFactory.Administrator));

        Assert.AreEqual(new BanReportTally(2, 0, 1), await TallyAsync(hub, report.Id));
        Assert.AreEqual(CoreConsts.BanReportVoteAnnulledMessage, await VoteRefusedAsync(hub, report.Id, Third));

        await hub.RunAsync(services => Votes(services).AnnulAsync(report.Id, fake.Id, false, HubWebFactory.Administrator));
        await hub.RunAsync(services => Reports(services).CloseVoteAsync(report.Id, Administrator));

        Assert.AreEqual(BanReportStatus.AwaitingDecision, (await FindAsync(hub, report.Id)).Status);
    }

    [TestMethod]
    public async Task APauseOfTheVotesStopsTheTimeOfTheVote()
    {
        using var hub = await CreateAsync();

        var report = await VotingAsync(hub);
        var ends = report.VotingEndsAtUtc!.Value;

        hub.Clock.Advance(TimeSpan.FromHours(10));
        await PauseTests.PauseAsync(hub, SiteAction.BanVotes);
        await RefreshAsync(hub);

        Assert.AreEqual(CoreConsts.BanReportVotesPausedMessage, await VoteRefusedAsync(hub, report.Id, Alice));

        hub.Clock.Advance(TimeSpan.FromHours(100));

        Assert.AreEqual(0, await RefreshAsync(hub));

        await PauseTests.ResumeAsync(hub, SiteAction.BanVotes);
        await VoteAsync(hub, report.Id, Alice, true);
        await RefreshAsync(hub);

        var resumed = await FindAsync(hub, report.Id);

        Assert.AreEqual(BanReportStatus.Voting, resumed.Status);
        Assert.AreEqual(ends.AddHours(100), resumed.VotingEndsAtUtc);
        Assert.IsNull(resumed.VotingPausedAtUtc);
    }

    [TestMethod]
    public async Task ARequestIsClosedWhenThePlayerIsBannedInAnotherWay()
    {
        using var hub = await CreateAsync();

        var report = await AskAsync(hub, Alice, Accused, "Reason");

        await hub.RunAsync(services => services.GetRequiredService<IBanService>().CaptureAsync(new GameBanCommand { Player = Accused.ToString(), Minutes = 0, Reason = "Cheating" }, "Server"));

        Assert.AreEqual(1, await RefreshAsync(hub));
        Assert.AreEqual(BanReportStatus.Superseded, (await FindAsync(hub, report.Id)).Status);
        Assert.AreEqual("Your request for the ban of {0} was closed: the player is already banned.", (await TextsAsync(hub, Alice, false)).Single());
    }

    [TestMethod]
    public async Task AVoteWaitsForItsDeadlineWhateverTheVotesAndTheBans()
    {
        using var hub = await CreateAsync();

        var report = await VotingAsync(hub);

        foreach (var voter in new[] { Alice, Second, Third })
            await VoteAsync(hub, report.Id, voter, true);

        await hub.RunAsync(services => services.GetRequiredService<IBanService>().CaptureAsync(new GameBanCommand { Player = Accused.ToString(), Minutes = 10080, Reason = "Trolling" }, "Server"));

        hub.Clock.Advance(TimeSpan.FromHours(71));

        Assert.AreEqual(0, await RefreshAsync(hub));
        Assert.AreEqual(BanReportStatus.Voting, (await FindAsync(hub, report.Id)).Status);

        hub.Clock.Advance(TimeSpan.FromHours(1));

        Assert.AreEqual(1, await RefreshAsync(hub));
        Assert.AreEqual(BanReportStatus.AwaitingDecision, (await FindAsync(hub, report.Id)).Status);
    }

    [TestMethod]
    public async Task AVoteEndsWithTheMinimumVotesOnlyWhenItWasChosen()
    {
        using var hub = await CreateAsync();

        await SettingsAsync(hub, new BanReportSettings { EndsAtMinimumVotes = true });

        var report = await VotingAsync(hub);

        await VoteAsync(hub, report.Id, Alice, true);
        await VoteAsync(hub, report.Id, Second, true);

        Assert.AreEqual(0, await RefreshAsync(hub));

        await VoteAsync(hub, report.Id, Third, true);

        Assert.AreEqual(1, await RefreshAsync(hub));
        Assert.AreEqual(BanReportStatus.AwaitingDecision, (await FindAsync(hub, report.Id)).Status);

        await hub.RunAsync(services => Reports(services).ReopenVoteAsync(report.Id, Administrator));

        Assert.AreEqual(0, await RefreshAsync(hub));
        Assert.IsFalse((await FindAsync(hub, report.Id)).EndsAtMinimumVotes);

        await hub.RunAsync(services => Reports(services).ApplyRulesAsync(Administrator));

        Assert.AreEqual(1, await RefreshAsync(hub));
    }

    [TestMethod]
    public async Task TheMinimumVotesDoNotEndAPausedVote()
    {
        using var hub = await CreateAsync();

        await SettingsAsync(hub, new BanReportSettings { EndsAtMinimumVotes = true });

        var report = await VotingAsync(hub);

        foreach (var voter in new[] { Alice, Second, Third })
            await VoteAsync(hub, report.Id, voter, false);

        await PauseTests.PauseAsync(hub, SiteAction.BanVotes);

        Assert.AreEqual(0, await RefreshAsync(hub));

        await PauseTests.ResumeAsync(hub, SiteAction.BanVotes);

        Assert.AreEqual(1, await RefreshAsync(hub));
        Assert.AreEqual(BanReportStatus.Rejected, (await FindAsync(hub, report.Id)).Status);
    }

    [TestMethod]
    public async Task AVoteThatEndedEarlyIsOpenedAgainUntilItsDeadline()
    {
        using var hub = await CreateAsync();

        var report = await VotingAsync(hub);

        await VoteAsync(hub, report.Id, Second, true);
        await hub.RunAsync(services => Reports(services).CloseVoteAsync(report.Id, Administrator));

        var closed = await FindAsync(hub, report.Id);
        var own = await Assert.ThrowsExactlyAsync<BanReportException>(() => hub.RunAsync(services => Reports(services).ReopenVoteAsync(report.Id, new BanActor(Accused, "Accused"))));

        await hub.RunAsync(services => Reports(services).ReopenVoteAsync(report.Id, Administrator));

        var reopened = await FindAsync(hub, report.Id);
        var twice = await Assert.ThrowsExactlyAsync<BanReportException>(() => hub.RunAsync(services => Reports(services).ReopenVoteAsync(report.Id, Administrator)));

        Assert.AreEqual(BanReportStatus.Rejected, closed.Status);
        Assert.AreEqual(CoreConsts.BanReportOwnDecisionMessage, own.Message);
        Assert.AreEqual(CoreConsts.BanReportNotReopenMessage, twice.Message);
        Assert.AreEqual(BanReportStatus.Voting, reopened.Status);
        Assert.AreEqual(Accused, reopened.OpenCommunityId);
        Assert.AreEqual(report.VotingEndsAtUtc, reopened.VotingEndsAtUtc);
        Assert.IsNull(reopened.ClosedAtUtc);
        Assert.IsNull(reopened.VotingClosedAtUtc);
        Assert.AreEqual(new BanReportTally(1, 0), await TallyAsync(hub, report.Id));
        Assert.AreEqual("The vote on the ban of {0} was opened again and goes on until its deadline.", (await TextsAsync(hub, Stranger, false)).First());

        await VoteAsync(hub, report.Id, Third, false);
        hub.Clock.Advance(TimeSpan.FromHours(72));
        await RefreshAsync(hub);

        var late = await Assert.ThrowsExactlyAsync<BanReportException>(() => hub.RunAsync(services => Reports(services).ReopenVoteAsync(report.Id, Administrator)));

        Assert.AreEqual(CoreConsts.BanReportNotReopenMessage, late.Message);
    }

    [TestMethod]
    public async Task TheAdministrationSeesTheVotersThatShareAnAddress()
    {
        using var hub = await CreateAsync();

        var report = await VotingAsync(hub);

        await VoteAsync(hub, report.Id, Second, false);
        await VoteAsync(hub, report.Id, Third, false);
        await ConnectAsync(hub, Second, "10.0.0.1");
        await ConnectAsync(hub, Accused, "10.0.0.1");
        await ConnectAsync(hub, Third, "10.0.0.2");

        var related = await hub.RunAsync(services => Votes(services).RelatedAsync(report.Id));

        CollectionAssert.AreEqual(new[] { Accused }, related[Second].ToArray());
        Assert.IsFalse(related.ContainsKey(Third));
    }

    private static async Task<TestHub> CreateAsync()
    {
        var hub = new TestHub();

        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, Bans = true, BanRequests = true }));
        await hub.RunAsync(services => services.PlayAsync(new DateTime(2026, 11, 14, 21, 0, 0), [Alice, Accused], [Second, Third]));
        await SettingsAsync(hub, new BanReportSettings());

        return hub;
    }

    private static Task SettingsAsync(TestHub hub, BanReportSettings settings)
    {
        settings.MinimumVotes = 3;

        return hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(settings));
    }

    private static async Task<BanReport> VotingAsync(TestHub hub)
    {
        var report = await AskAsync(hub, Alice, Accused, "Reason");

        await OpenAsync(hub, report.Id, Proposal);

        return await FindAsync(hub, report.Id);
    }

    private static Task OpenAsync(TestHub hub, int reportId, BanProposal proposal, int hours = 72)
    {
        return hub.RunAsync(services => Reports(services).OpenVoteAsync(reportId, proposal, hours, Administrator));
    }

    private static Task RefuseAsync(TestHub hub, int reportId, string reason)
    {
        return hub.RunAsync(services => Reports(services).RefuseAsync(reportId, reason, Administrator));
    }

    private static Task<BanReport> AskAsync(TestHub hub, long requester, long accused, string reason)
    {
        return hub.RunAsync(services => Reports(services).AskAsync(requester, $"Player {requester % 100}", accused, reason));
    }

    private static async Task<string> RefusedAsync(TestHub hub, long requester, long? accused, string reason, long? first = null)
    {
        if (first != null)
            await AskAsync(hub, requester, first.Value, reason);

        var exception = await Assert.ThrowsExactlyAsync<BanReportException>(() => hub.RunAsync(services => Reports(services).AskAsync(requester, "Player", accused, reason)));

        return exception.Message;
    }

    private static Task VoteAsync(TestHub hub, int reportId, long voter, bool inFavor)
    {
        return hub.RunAsync(services => Votes(services).VoteAsync(reportId, voter, inFavor));
    }

    private static async Task<string> VoteRefusedAsync(TestHub hub, int reportId, long voter)
    {
        var exception = await Assert.ThrowsExactlyAsync<BanReportException>(() => VoteAsync(hub, reportId, voter, true));

        return exception.Message;
    }

    private static Task<BanReportTally> TallyAsync(TestHub hub, int reportId)
    {
        return hub.RunAsync(services => Votes(services).TallyAsync(reportId));
    }

    private static Task<int> RefreshAsync(TestHub hub)
    {
        return hub.RunAsync(services => Reports(services).RefreshAsync());
    }

    private static async Task<BanReport> FindAsync(TestHub hub, int reportId)
    {
        return (await hub.RunAsync(services => Reports(services).FindAsync(reportId)))!;
    }

    private static Task ConnectAsync(TestHub hub, long communityId, string address)
    {
        return hub.RunAsync(services => services.GetRequiredService<IPlayerConnectionService>().RegisterAsync(new PlayerConnectionCommand { CommunityId = communityId.ToString(), IpAddress = address, Name = $"Player {communityId % 100}" }));
    }

    private static async Task<List<string>> TextsAsync(TestHub hub, long communityId, bool administrator)
    {
        var items = await hub.RunAsync(services => services.GetRequiredService<INotificationService>().LatestAsync(communityId, administrator, 50));

        return [.. items.Select(item => item.Text)];
    }

    private static IBanReportService Reports(IServiceProvider services)
    {
        return services.GetRequiredService<IBanReportService>();
    }

    private static IBanReportVoteService Votes(IServiceProvider services)
    {
        return services.GetRequiredService<IBanReportVoteService>();
    }
}
