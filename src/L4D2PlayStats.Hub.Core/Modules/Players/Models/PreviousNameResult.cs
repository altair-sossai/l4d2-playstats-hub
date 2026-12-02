namespace L4D2PlayStats.Hub.Core.Modules.Players.Models;

/// <summary>
/// A name the player used in the matches of the period.
/// </summary>
public class PreviousNameResult
{
    /// <summary>The name.</summary>
    /// <example>Ellis</example>
    public required string Name { get; init; }

    /// <summary>Matches of the period in which the player used it.</summary>
    /// <example>42</example>
    public required int TimesUsed { get; init; }
}
