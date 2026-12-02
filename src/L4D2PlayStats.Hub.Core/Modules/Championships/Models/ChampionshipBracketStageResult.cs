namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// The bracket of a knockout stage.
/// </summary>
public class ChampionshipBracketStageResult
{
    /// <summary>Identifier of the stage.</summary>
    /// <example>8</example>
    public required int StageId { get; init; }

    /// <summary>Name of the stage.</summary>
    /// <example>Playoffs</example>
    public required string Name { get; init; }

    /// <summary>The rounds, from the first to the final.</summary>
    public required IReadOnlyList<ChampionshipBracketRoundResult> Rounds { get; init; }

    /// <summary>The series for the third place. Absent when the stage has none.</summary>
    public ChampionshipSeriesResult? ThirdPlace { get; init; }
}
