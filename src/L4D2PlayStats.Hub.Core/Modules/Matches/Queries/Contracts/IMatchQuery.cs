using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Queries.Contracts;

/// <summary>
/// Reads the matches and the statistics of their maps. Shared by the matches pages, the in-game matches page, the recent matches of the player page and the public API.
/// </summary>
public interface IMatchQuery
{
    /// <summary>A page of matches with their teams and maps, the newest first, for the match cards of the site.</summary>
    Task<Page<MatchResult>> ListAsync(MatchFilter filter, CancellationToken cancellationToken = default);
    /// <summary>A match with its teams and maps. Null when the match does not exist.</summary>
    Task<MatchResult?> FindAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>The statistics files sent by the server of the match between its first and its last map, in the order they were written.</summary>
    Task<IReadOnlyList<MatchStatisticsResult>> StatisticsAsync(MatchResult match, CancellationToken cancellationToken = default);
    /// <summary>A match with the statistics files of its maps. Null when the match does not exist.</summary>
    Task<MatchWithStatistics?> FindWithStatisticsAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>The match whose first or last statistics file has the given date, for the addresses of the old site. Null when there is none.</summary>
    Task<int?> FindIdAsync(DateTime firstFileDate, DateTime lastFileDate, CancellationToken cancellationToken = default);
    /// <summary>The statistics file of the match written at the given date, for the addresses of the old site. Null when there is none.</summary>
    Task<int?> FindFileIdAsync(int matchId, DateTime fileDate, CancellationToken cancellationToken = default);
    /// <summary>A page of matches as summaries, the newest first, with the players recorded in each team. A page past the last one has no items.</summary>
    Task<Page<MatchSummaryResult>> SummariesAsync(MatchFilter filter, CancellationToken cancellationToken = default);
    /// <summary>A match with the statistics of each player and its maps, as the match page shows. Null when the match does not exist.</summary>
    Task<MatchDetailsResult?> DetailsAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>The statistics of one map of a match, as the map page shows. Null when the match does not exist or the file is not one of its maps.</summary>
    Task<MatchMapDetailsResult?> MapAsync(int id, int fileId, CancellationToken cancellationToken = default);
}
