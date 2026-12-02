using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Community.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Community.Models;
using L4D2PlayStats.Hub.Core.Modules.Community.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Community.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Community.Settings;
using L4D2PlayStats.Hub.Core.Modules.Patents.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Community.Queries;

public class CommunityQuery(
    ISettingsService settingsService,
    ICommunityRankingService communityRankingService,
    ICommunityPlayerService communityPlayerService,
    IRankingService rankingService,
    IPatentService patentService) : ICommunityQuery
{
    public async Task<Page<CommunityRankingRow>> RankingRowsAsync(int page, int size, CancellationToken cancellationToken = default)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var entries = await communityRankingService.PageAsync(page, size, cancellationToken);

        if (!modules.IsEnabled(HubModule.Ranking))
            return entries.Map(entry => new CommunityRankingRow(entry, null));

        var players = await rankingService.CurrentAsync(cancellationToken);
        var experience = players.ToDictionary(player => player.CommunityId, player => player.Experience);
        var scale = await patentService.ScaleAsync(cancellationToken);

        return entries.Map(entry => new CommunityRankingRow(entry, scale.For(experience.GetValueOrDefault(entry.CommunityId))));
    }

    public async Task<Page<CommunityRankingEntryResult>> RankingAsync(int page, int size, CancellationToken cancellationToken = default)
    {
        var rows = await RankingRowsAsync(page, size, cancellationToken);

        return ResultPages.Requested(rows, page, CommunityResults.Entry);
    }

    public async Task<CommunityVotesPage> VotesPageAsync(long? voterId, long? playerId, bool revealVoters, int page, int size, CancellationToken cancellationToken = default)
    {
        var showVoters = await ShowsVotersAsync(revealVoters, cancellationToken);
        var voter = showVoters ? voterId : null;
        var votes = await communityRankingService.VotesPageAsync(voter, playerId, page, size, cancellationToken);
        var participants = await communityRankingService.VoteParticipantsAsync(cancellationToken);
        var filtered = new[] { voter, playerId }.Where(id => id != null).Select(id => id!.Value).ToList();
        var names = await communityPlayerService.NamesAsync(filtered, cancellationToken);
        var rating = playerId == null ? null : await communityRankingService.RatingAsync(playerId.Value, cancellationToken);

        return new CommunityVotesPage
        {
            Votes = votes,
            ShowVoters = showVoters,
            VoterId = voter,
            VoterName = voter == null ? null : names[voter.Value],
            PlayerId = playerId,
            PlayerName = playerId == null ? null : names[playerId.Value],
            PlayerRating = rating,
            Participants = participants
        };
    }

    public async Task<Page<CommunityVoteEntryResult>> VotesAsync(long? voterId, long? playerId, int page, int size, CancellationToken cancellationToken = default)
    {
        var showVoters = await ShowsVotersAsync(false, cancellationToken);
        var votes = await communityRankingService.VotesPageAsync(showVoters ? voterId : null, playerId, page, size, cancellationToken);

        return ResultPages.Requested(votes, page, vote => CommunityResults.Vote(vote, showVoters));
    }

    public async Task<Page<CommunityVoteParticipant>> ParticipantsAsync(bool voters, string? search, bool revealVoters, int page, int size, CancellationToken cancellationToken = default)
    {
        if (voters && !await ShowsVotersAsync(revealVoters, cancellationToken))
            return Page<CommunityVoteParticipant>.Empty(size);

        return await communityRankingService.ParticipantsAsync(voters, PlayerSearch.Of(search), page, size, cancellationToken);
    }

    public async Task<bool> ShowsVotersAsync(bool revealVoters, CancellationToken cancellationToken = default)
    {
        var settings = await settingsService.GetAsync<CommunityRankingSettings>(cancellationToken);

        return settings.ShowVoterNames || revealVoters;
    }
}
