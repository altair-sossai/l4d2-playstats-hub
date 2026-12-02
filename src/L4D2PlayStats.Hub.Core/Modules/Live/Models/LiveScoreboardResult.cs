namespace L4D2PlayStats.Hub.Core.Modules.Live.Models;

/// <summary>
/// Scores of the match being played.
/// </summary>
public class LiveScoreboardResult
{
    /// <summary>Score of the team playing as survivors.</summary>
    /// <example>812</example>
    public required int SurvivorScore { get; init; }

    /// <summary>Score of the team playing as infected.</summary>
    /// <example>640</example>
    public required int InfectedScore { get; init; }

    /// <summary>Difference between the two scores, always 0 or more.</summary>
    /// <example>172</example>
    public required int Difference { get; init; }

    /// <summary>Bonus points the survivors still have in the map, from their health.</summary>
    /// <example>180</example>
    public required int Bonus { get; init; }

    /// <summary>Maximum bonus points of the map.</summary>
    /// <example>400</example>
    public required int MaxBonus { get; init; }

    /// <summary>How far the survivors went in the map, from 0 to 1.</summary>
    /// <example>0.5</example>
    public required decimal CurrentProgress { get; init; }

    /// <summary>Progress points the survivors have earned in the map so far.</summary>
    /// <example>200</example>
    public required int CurrentProgressPoints { get; init; }

    /// <summary>True while a tank is alive in the map.</summary>
    /// <example>false</example>
    public required bool IsTankInPlay { get; init; }

    /// <summary>True when the tank of the map has been killed.</summary>
    /// <example>false</example>
    public required bool TankIsDead { get; init; }
}
