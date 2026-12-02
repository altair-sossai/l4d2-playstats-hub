namespace L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

/// <summary>
/// A criterion that breaks a tie in points in the standings, applied in the order the stage lists them.
/// </summary>
public enum ChampionshipTiebreaker
{
    /// <summary>The larger point difference: points scored minus points conceded minus penalties.</summary>
    Difference,

    /// <summary>More points scored in the games.</summary>
    ScoreFor,

    /// <summary>The better result in the series between the tied teams.</summary>
    HeadToHead,

    /// <summary>More series won.</summary>
    Wins
}
