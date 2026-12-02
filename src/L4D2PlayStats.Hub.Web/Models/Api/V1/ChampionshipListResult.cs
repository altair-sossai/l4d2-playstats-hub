using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Web.Models.Api.V1;

/// <summary>
/// The championships of the community, as on the championships page: the ones in progress and a page of the finished and cancelled ones.
/// </summary>
public class ChampionshipListResult
{
    /// <summary>Every published championship that is not finished or cancelled, the one that starts last first. It is not paged.</summary>
    public required IReadOnlyList<ChampionshipSummaryResult> Current { get; init; }

    /// <summary>A page of the finished and cancelled championships, the one that ended last first.</summary>
    public required PageResult<ChampionshipSummaryResult> History { get; init; }
}
