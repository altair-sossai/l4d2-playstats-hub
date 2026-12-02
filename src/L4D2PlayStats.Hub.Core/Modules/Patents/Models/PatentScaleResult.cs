namespace L4D2PlayStats.Hub.Core.Modules.Patents.Models;

/// <summary>
/// How experience is earned and the patents it reaches.
/// </summary>
public class PatentScaleResult
{
    /// <summary>Length of a season in months. The experience of every player starts again from zero when a season ends.</summary>
    /// <example>3</example>
    public required int SeasonLengthInMonths { get; init; }

    /// <summary>Experience each event of a match adds or removes.</summary>
    public required ExperienceRulesResult Rules { get; init; }

    /// <summary>Every patent, from the lowest level to the highest.</summary>
    public required IReadOnlyList<PatentResult> Patents { get; init; }
}
