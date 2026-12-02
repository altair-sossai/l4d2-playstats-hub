using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// A stage of a championship: a league (round robin) or a bracket (knockout).
/// </summary>
public class ChampionshipStageResult
{
    /// <summary>Identifier of the stage.</summary>
    /// <example>7</example>
    public required int Id { get; init; }

    /// <summary>Order of the stage, starting at 1.</summary>
    /// <example>1</example>
    public required int Order { get; init; }

    /// <summary>Name of the stage.</summary>
    /// <example>Group stage</example>
    public required string Name { get; init; }

    /// <summary>Format of the stage.</summary>
    /// <example>RoundRobin</example>
    public required ChampionshipStageType Type { get; init; }

    /// <summary>Number of games of each series: a team needs to win more than half of them.</summary>
    /// <example>3</example>
    public required int BestOf { get; init; }

    /// <summary>Number of games of the final of a knockout stage.</summary>
    /// <example>5</example>
    public required int FinalBestOf { get; init; }

    /// <summary>Number of times the teams of a group play each other in a league (1 or 2).</summary>
    /// <example>1</example>
    public required int Legs { get; init; }

    /// <summary>Number of groups of a league.</summary>
    /// <example>2</example>
    public required int GroupCount { get; init; }

    /// <summary>Points for a series won in a league.</summary>
    /// <example>3</example>
    public required int PointsForWin { get; init; }

    /// <summary>Points for a series drawn in a league.</summary>
    /// <example>1</example>
    public required int PointsForDraw { get; init; }

    /// <summary>Points for a series lost in a league.</summary>
    /// <example>0</example>
    public required int PointsForLoss { get; init; }

    /// <summary>Criteria that break ties in points in the standings, in the order they are applied.</summary>
    public required IReadOnlyList<ChampionshipTiebreaker> Tiebreakers { get; init; }

    /// <summary>Number of teams of each group that move on to the next stage. 0 when this is the last stage.</summary>
    /// <example>2</example>
    public required int Qualifiers { get; init; }

    /// <summary>True when a knockout stage has a series for the third place.</summary>
    public required bool ThirdPlace { get; init; }

    /// <summary>How the campaigns of the games are chosen.</summary>
    /// <example>Picks</example>
    public required ChampionshipCampaignRule CampaignRule { get; init; }

    /// <summary>True when each team vetoes a campaign before the series.</summary>
    public required bool Veto { get; init; }

    /// <summary>True when the series of the stage were already generated.</summary>
    public required bool Generated { get; init; }

    /// <summary>True when the series were generated and every one of them is over.</summary>
    public required bool Finished { get; init; }
}
