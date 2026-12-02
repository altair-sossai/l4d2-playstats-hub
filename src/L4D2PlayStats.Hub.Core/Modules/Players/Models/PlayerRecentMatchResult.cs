namespace L4D2PlayStats.Hub.Core.Modules.Players.Models;

/// <summary>
/// Summary of a recent match of the period.
/// </summary>
public class PlayerRecentMatchResult
{
    /// <summary>Identifier of the match.</summary>
    /// <example>1532</example>
    public required int Id { get; init; }

    /// <summary>Name of the campaign. Absent when the maps do not belong to a known campaign.</summary>
    /// <example>Dark Carnival</example>
    public string? Campaign { get; init; }

    /// <summary>When the first map started, in UTC. Absent for matches recorded before the start time was kept.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>When the last map ended, in UTC. Absent for matches recorded before the end time was kept.</summary>
    public DateTime? EndedAt { get; init; }

    /// <summary>Number of maps played.</summary>
    /// <example>5</example>
    public required int MapCount { get; init; }

    /// <summary>Final score of team A.</summary>
    /// <example>2850</example>
    public required int TeamAScore { get; init; }

    /// <summary>Final score of team B.</summary>
    /// <example>2410</example>
    public required int TeamBScore { get; init; }

    /// <summary>Address of the match page on the site, relative to the site.</summary>
    /// <example>/matches/1532</example>
    public required string Url { get; init; }
}
