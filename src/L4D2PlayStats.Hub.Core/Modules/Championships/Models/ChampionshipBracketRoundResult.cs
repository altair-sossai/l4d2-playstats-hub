namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// A round of a bracket.
/// </summary>
public class ChampionshipBracketRoundResult
{
    /// <summary>Number of the round, starting at 1. The last round is the final, the one before it the semifinals, and so on.</summary>
    /// <example>1</example>
    public required int Round { get; init; }

    /// <summary>The series of the round, from the top of the bracket to the bottom. Byes are included.</summary>
    public required IReadOnlyList<ChampionshipSeriesResult> Series { get; init; }
}
