namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// A row of a standings table: a team with its points and results in the group.
/// </summary>
public class ChampionshipStandingResult
{
    /// <summary>Position in the group, starting at 1, by points and then by the tiebreakers of the stage.</summary>
    /// <example>1</example>
    public required int Position { get; init; }

    /// <summary>The team.</summary>
    public required ChampionshipTeamReferenceResult Team { get; init; }

    /// <summary>Points: the points of the series won, drawn and lost minus the penalty points.</summary>
    /// <example>9</example>
    public required int Points { get; init; }

    /// <summary>Points taken away by the administrators as a penalty.</summary>
    /// <example>0</example>
    public required int PenaltyPoints { get; init; }

    /// <summary>Series finished.</summary>
    /// <example>3</example>
    public required int Played { get; init; }

    /// <summary>Series won.</summary>
    /// <example>3</example>
    public required int Wins { get; init; }

    /// <summary>Series drawn.</summary>
    /// <example>0</example>
    public required int Draws { get; init; }

    /// <summary>Series lost.</summary>
    /// <example>0</example>
    public required int Losses { get; init; }

    /// <summary>Points scored in the games (the in-game score of the versus mode).</summary>
    /// <example>8420</example>
    public required int ScoreFor { get; init; }

    /// <summary>Points conceded in the games.</summary>
    /// <example>6115</example>
    public required int ScoreAgainst { get; init; }

    /// <summary>Points taken from the score of the team in the games as penalties.</summary>
    /// <example>0</example>
    public required int Penalties { get; init; }

    /// <summary>Point difference: points scored minus points conceded minus penalties.</summary>
    /// <example>2305</example>
    public required int Difference { get; init; }

    /// <summary>True when the position moves the team on to the next stage.</summary>
    public required bool Qualified { get; init; }
}
