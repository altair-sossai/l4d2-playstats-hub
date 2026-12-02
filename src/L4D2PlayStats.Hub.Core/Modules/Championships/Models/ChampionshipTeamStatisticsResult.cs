namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// The results of a team in every stage of a championship.
/// </summary>
public class ChampionshipTeamStatisticsResult
{
    /// <summary>The team.</summary>
    public required ChampionshipTeamReferenceResult Team { get; init; }

    /// <summary>Series won.</summary>
    /// <example>5</example>
    public required int SeriesWins { get; init; }

    /// <summary>Series drawn.</summary>
    /// <example>1</example>
    public required int SeriesDraws { get; init; }

    /// <summary>Series lost.</summary>
    /// <example>2</example>
    public required int SeriesLosses { get; init; }

    /// <summary>Games won.</summary>
    /// <example>11</example>
    public required int GameWins { get; init; }

    /// <summary>Games lost.</summary>
    /// <example>6</example>
    public required int GameLosses { get; init; }

    /// <summary>Points scored in the games played, before penalties.</summary>
    /// <example>40210</example>
    public required int Scored { get; init; }

    /// <summary>Points conceded in the games played, before penalties.</summary>
    /// <example>35120</example>
    public required int Conceded { get; init; }
}
