using L4D2PlayStats.Hub.Core.Modules.Community.Enums;
using L4D2PlayStats.Hub.Core.Modules.Community.Models;
using L4D2PlayStats.Hub.Core.Modules.Community.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Community.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Community.Settings;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Community;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Localization;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web.Controllers;

[RequireModule(HubModule.CommunityRanking)]
[AutoValidateAntiforgeryToken]
public class CommunityController(
    ISettingsService settingsService,
    ICommunityQuery communityQuery,
    ICommunityVoteService communityVoteService,
    ISiteClock siteClock,
    IStringLocalizer<SharedResource> localizer,
    ICurrentUser currentUser) : HubControllerBase
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        ViewBag.Community = AppConsts.ActiveMenu;
    }

    [HttpGet("/community")]
    [OutputCache(PolicyName = AppConsts.PageCachePolicy, Tags = [AppConsts.CommunityCacheTag])]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var settings = await settingsService.GetAsync<CommunityRankingSettings>(cancellationToken);
        var rows = await communityQuery.RankingRowsAsync(page, AppConsts.CommunityRankingPageSize, cancellationToken);

        var model = new CommunityRankingViewModel
        {
            Players = new PagedListModel<CommunityRankingRow>(rows),
            MinimumComparisons = settings.MinimumComparisonsToBeListed,
            MinimumMatches = settings.MinimumMatchesToBeCandidate,
            Settings = settings,
            Patents = modules.IsEnabled(HubModule.Ranking)
        };

        return View(model);
    }

    [HttpGet(AppConsts.CommunityVotesPage)]
    public async Task<IActionResult> Votes(long? voter, long? player, int page, CancellationToken cancellationToken)
    {
        var moderate = await currentUser.IsAdministratorAsync();
        var votes = await communityQuery.VotesPageAsync(voter, player, moderate, page, CoreConsts.CommunityVotesPageSize, cancellationToken);

        var model = new CommunityVotesViewModel
        {
            Votes = votes.Votes,
            VoterId = votes.VoterId,
            VoterName = votes.VoterName,
            PlayerId = votes.PlayerId,
            PlayerName = votes.PlayerName,
            PlayerRating = votes.PlayerRating,
            Participants = votes.Participants,
            ShowVoters = votes.ShowVoters,
            Moderate = moderate,
            TimeZone = await siteClock.ZoneAsync(cancellationToken)
        };

        return View(model);
    }

    [HttpGet(AppConsts.CommunityPlayersSearchUrl)]
    public async Task<IActionResult> Players(string? role, string? q, int page = 1, CancellationToken cancellationToken = default)
    {
        var voters = string.Equals(role, AppConsts.CommunityVoterRole, StringComparison.OrdinalIgnoreCase);
        var participants = await communityQuery.ParticipantsAsync(voters, q, await currentUser.IsAdministratorAsync(), page, CoreConsts.PlayerDirectoryPageSize, cancellationToken);
        var timeZone = await siteClock.ZoneAsync(cancellationToken);
        var label = voters ? localizer["Last vote"].Value : localizer["Last compared"].Value;

        var players = participants.Items.Select(participant => new
        {
            communityId = participant.CommunityId.ToString(),
            name = participant.Name,
            steamId = SteamIds.SteamId(participant.CommunityId),
            avatarUrl = PlayerUrls.Avatar(participant.CommunityId),
            lastSeen = Display.DateTime((voters ? participant.LastVotedAtUtc : participant.LastComparedAtUtc)!.Value, timeZone),
            lastSeenLabel = label
        });

        return Ok(new { page = participants.Number, total = participants.Total, hasMore = participants.HasMore, players });
    }

    [HttpGet(AppConsts.CommunityVotePage)]
    public async Task<IActionResult> Vote(CancellationToken cancellationToken)
    {
        return View(await ModelAsync(null, cancellationToken));
    }

    [HttpPost(AppConsts.CommunityVotePage)]
    public async Task<IActionResult> Submit(CommunityVoteForm form, CancellationToken cancellationToken)
    {
        var voterId = currentUser.CommunityId;

        var refusal = voterId == null
            ? null
            : Refusal(await communityVoteService.VoteAsync(voterId.Value, form.Left, form.Right, form.Outcome, cancellationToken));

        if (Request.Headers.ContainsKey(AppConsts.HtmxRequestHeader))
            return PartialView("_Ballot", await ModelAsync(refusal, cancellationToken));

        if (refusal != null)
            Error(refusal);

        return Redirect(AppConsts.CommunityVotePage);
    }

    private async Task<CommunityVoteViewModel> ModelAsync(string? refusal, CancellationToken cancellationToken)
    {
        var voterId = currentUser.CommunityId;

        return new CommunityVoteViewModel
        {
            Ballot = voterId == null ? null : await communityVoteService.BallotAsync(voterId.Value, cancellationToken),
            Refusal = refusal,
            Settings = await settingsService.GetAsync<CommunityRankingSettings>(cancellationToken)
        };
    }

    private static string? Refusal(CommunityVoteResult result)
    {
        return result switch
        {
            CommunityVoteResult.NotOffered => "That pair is not the one waiting for your answer. Here is the current one.",
            CommunityVoteResult.InvalidOutcome => "Choose one of the answers.",
            CommunityVoteResult.Paused => PauseTexts.Paused(SiteAction.CommunityVotes),
            _ => null
        };
    }
}
