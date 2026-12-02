namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

/// <summary>
/// A map of a match: one statistics file sent by the game server at the end of the map.
/// </summary>
public class MatchDetailsMapResult
{
    /// <summary>Identifier of the statistics file of the map. Use it in <c>GET /api/v1/matches/{id}/maps/{fileId}</c>.</summary>
    /// <example>8841</example>
    public required int FileId { get; init; }

    /// <summary>Position of the map in the match, starting at 1.</summary>
    /// <example>1</example>
    public required int Number { get; init; }

    /// <summary>Name of the map in the game. Absent when the statistics file could not be read.</summary>
    /// <example>c2m1_highway</example>
    public string? MapName { get; init; }

    /// <summary>When the map started, in UTC. Absent when the statistics file does not have it.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>When the map ended, in UTC. Absent when the statistics file does not have it.</summary>
    public DateTime? EndedAt { get; init; }

    /// <summary>Score of team A at the end of the map, adding up every map of the match so far. Absent when the statistics file has no score.</summary>
    /// <example>600</example>
    public int? TeamAScore { get; init; }

    /// <summary>Score of team B at the end of the map, adding up every map of the match so far. Absent when the statistics file has no score.</summary>
    /// <example>500</example>
    public int? TeamBScore { get; init; }

    /// <summary>Address of the map page on the site, relative to the site.</summary>
    /// <example>/matches/1532/statistics/8841</example>
    public required string Url { get; init; }
}
