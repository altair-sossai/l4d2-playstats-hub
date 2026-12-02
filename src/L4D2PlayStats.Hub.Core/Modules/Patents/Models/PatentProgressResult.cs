namespace L4D2PlayStats.Hub.Core.Modules.Patents.Models;

/// <summary>
/// The patent a player has reached and the progress towards the next one.
/// </summary>
public class PatentProgressResult
{
    /// <summary>Patent reached with the current experience.</summary>
    public required PatentResult Current { get; init; }

    /// <summary>Next patent. Absent when the player already has the highest one.</summary>
    public PatentResult? Next { get; init; }

    /// <summary>Progress from the experience of the current patent to the experience of the next one, from 0 to 1. 1 when the highest patent is reached.</summary>
    /// <example>0.42</example>
    public required decimal Progress { get; init; }

    /// <summary>True when the player already has the highest patent.</summary>
    public required bool MaxLevel { get; init; }

    /// <summary>True when the most recent match of the period raised the player to a higher patent.</summary>
    public required bool LevelUp { get; init; }

    /// <summary>True when the most recent match of the period dropped the player to a lower patent.</summary>
    public required bool LevelDrop { get; init; }
}
