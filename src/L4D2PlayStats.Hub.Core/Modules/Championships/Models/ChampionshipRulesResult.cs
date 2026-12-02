namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// The rules of a championship in Markdown. The site shows the version in the language of the reader and falls back to the English one, then the Portuguese one, then the Spanish one.
/// </summary>
public class ChampionshipRulesResult
{
    /// <summary>The rules in English. Absent when they were not written in English.</summary>
    public string? English { get; init; }

    /// <summary>The rules in Portuguese. Absent when they were not written in Portuguese.</summary>
    public string? Portuguese { get; init; }

    /// <summary>The rules in Spanish. Absent when they were not written in Spanish.</summary>
    public string? Spanish { get; init; }
}
