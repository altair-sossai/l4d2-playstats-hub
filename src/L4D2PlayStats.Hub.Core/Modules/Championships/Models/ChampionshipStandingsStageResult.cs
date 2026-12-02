using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// The standings of a league stage, one table for each group.
/// </summary>
public class ChampionshipStandingsStageResult
{
    /// <summary>Identifier of the stage.</summary>
    /// <example>7</example>
    public required int StageId { get; init; }

    /// <summary>Name of the stage.</summary>
    /// <example>Group stage</example>
    public required string Name { get; init; }

    /// <summary>Number of teams of each group that move on to the next stage. 0 when this is the last stage.</summary>
    /// <example>2</example>
    public required int Qualifiers { get; init; }

    /// <summary>Points for a series won.</summary>
    /// <example>3</example>
    public required int PointsForWin { get; init; }

    /// <summary>Points for a series drawn.</summary>
    /// <example>1</example>
    public required int PointsForDraw { get; init; }

    /// <summary>Points for a series lost.</summary>
    /// <example>0</example>
    public required int PointsForLoss { get; init; }

    /// <summary>Criteria that break ties in points, in the order they are applied.</summary>
    public required IReadOnlyList<ChampionshipTiebreaker> Tiebreakers { get; init; }

    /// <summary>The groups, in their order.</summary>
    public required IReadOnlyList<ChampionshipStandingsGroupResult> Groups { get; init; }
}
