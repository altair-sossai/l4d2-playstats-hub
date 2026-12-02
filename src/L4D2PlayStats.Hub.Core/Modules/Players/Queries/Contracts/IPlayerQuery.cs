using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Players.Queries.Contracts;

/// <summary>
/// Reads the details of a ranked player in a period and compares two players. Shared by the player page and the public API.
/// </summary>
public interface IPlayerQuery
{
    /// <summary>The player, the optional second player, their relations, campaigns, recent matches and, when visible, related accounts. Null when the player is not ranked in the period.</summary>
    Task<PlayerDetails?> FindAsync(RankingPeriodSelection period, long communityId, long? compareWith, bool administrator, CancellationToken cancellationToken = default);
    /// <summary>The other accounts seen playing from the same network address as the player. Null when the live server module is off or when the privacy settings show them only to administrators and <paramref name="administrator"/> is false.</summary>
    Task<List<PlayerConnectionResult>?> RelatedAccountsAsync(long communityId, bool administrator, CancellationToken cancellationToken = default);
    /// <summary>The details of a ranked player in the period, as seen by a visitor. Null when the player is not ranked in the period.</summary>
    Task<PlayerDetailsResult?> DetailsAsync(RankingPeriodSelection period, long communityId, CancellationToken cancellationToken = default);
    /// <summary>Two ranked players side by side in the period. Null when either player is not ranked in the period.</summary>
    Task<PlayerComparisonResult?> CompareAsync(RankingPeriodSelection period, long communityId, long otherCommunityId, CancellationToken cancellationToken = default);
}
