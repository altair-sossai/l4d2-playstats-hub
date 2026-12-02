using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Players;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Queries.Contracts;

/// <summary>
/// Reads the championships. Shared by the championship pages and the public API, which only sees published championships.
/// </summary>
public interface IChampionshipQuery
{
    /// <summary>The championships in progress (every published one not finished or cancelled) and a page of the finished and cancelled ones, the most recent first.</summary>
    Task<ChampionshipListing<ChampionshipSummary>> ListAsync(int page, int size, CancellationToken cancellationToken = default);
    /// <summary>The championships in progress and a page of the history as neutral results. A page past the last one has no items.</summary>
    Task<ChampionshipListing<ChampionshipSummaryResult>> ListResultsAsync(int page, int size, CancellationToken cancellationToken = default);
    /// <summary>The championship with the given address with everything its pages show. Null when it does not exist, or when it is a draft and <paramref name="administrator"/> is false.</summary>
    Task<Championship?> FindVisibleAsync(string slug, bool administrator, CancellationToken cancellationToken = default);
    /// <summary>The profiles of the participants and team members of a championship.</summary>
    Task<Dictionary<long, PlayerProfile>> ProfilesAsync(Championship championship, CancellationToken cancellationToken = default);
    /// <summary>The totals of the players in the games of a championship linked to matches, by MVP awards and then by damage to special infected.</summary>
    Task<List<ChampionshipPlayerStatistics>> PlayerStatisticsAsync(Championship championship, CancellationToken cancellationToken = default);
    /// <summary>A published championship with its settings, rules, podium, stages, campaigns and participants. Null when it does not exist or is a draft.</summary>
    Task<ChampionshipDetailsResult?> DetailsAsync(string slug, CancellationToken cancellationToken = default);
    /// <summary>The teams of a published championship with their players. Null when it does not exist or is a draft.</summary>
    Task<ChampionshipTeamsResult?> TeamsAsync(string slug, CancellationToken cancellationToken = default);
    /// <summary>The standings of the generated league stages of a published championship. Null when it does not exist or is a draft.</summary>
    Task<IReadOnlyList<ChampionshipStandingsStageResult>?> StandingsAsync(string slug, CancellationToken cancellationToken = default);
    /// <summary>The brackets of the generated knockout stages of a published championship. Null when it does not exist or is a draft.</summary>
    Task<IReadOnlyList<ChampionshipBracketStageResult>?> BracketAsync(string slug, CancellationToken cancellationToken = default);
    /// <summary>Every series that is not a bye of the generated stages of a published championship, in the order of the games page. Null when it does not exist or is a draft.</summary>
    Task<IReadOnlyList<ChampionshipSeriesResult>?> GamesAsync(string slug, CancellationToken cancellationToken = default);
    /// <summary>A series of a published championship with its games. Null when the championship does not exist, is a draft or has no such series.</summary>
    Task<ChampionshipSeriesResult?> SeriesAsync(string slug, int seriesId, CancellationToken cancellationToken = default);
    /// <summary>The statistics of the teams and players of a published championship. Null when it does not exist or is a draft.</summary>
    Task<ChampionshipStatisticsResult?> StatisticsAsync(string slug, CancellationToken cancellationToken = default);
}
