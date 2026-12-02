using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Community.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Community.Queries.Contracts;

/// <summary>
/// Reads the community ranking and its votes. Shared by the community pages and the public API.
/// </summary>
public interface ICommunityQuery
{
    /// <summary>A page of the community ranking, each player with the patent of the current season when the competitive ranking is turned on.</summary>
    Task<Page<CommunityRankingRow>> RankingRowsAsync(int page, int size, CancellationToken cancellationToken = default);
    /// <summary>A page of the community ranking as neutral results. A page past the last one has no items.</summary>
    Task<Page<CommunityRankingEntryResult>> RankingAsync(int page, int size, CancellationToken cancellationToken = default);
    /// <summary>A page of the latest votes filtered by voter and by compared player, with the names of the filtered players, the rating of the compared player and every participant. The voter filter is dropped when the voters are hidden from the reader.</summary>
    Task<CommunityVotesPage> VotesPageAsync(long? voterId, long? playerId, bool revealVoters, int page, int size, CancellationToken cancellationToken = default);
    /// <summary>A page of the latest votes as an anonymous visitor sees them: the voters and the voter filter only when the site shows the voters. A page past the last one has no items.</summary>
    Task<Page<CommunityVoteEntryResult>> VotesAsync(long? voterId, long? playerId, int page, int size, CancellationToken cancellationToken = default);
    /// <summary>A page of the players who voted (or who were compared), the most recent first. Empty when voters are asked for and they are hidden from the reader.</summary>
    Task<Page<CommunityVoteParticipant>> ParticipantsAsync(bool voters, string? search, bool revealVoters, int page, int size, CancellationToken cancellationToken = default);
    /// <summary>True when the reader sees who cast each vote: the site shows the voters, or <paramref name="revealVoters"/> is true (an administrator).</summary>
    Task<bool> ShowsVotersAsync(bool revealVoters, CancellationToken cancellationToken = default);
}
