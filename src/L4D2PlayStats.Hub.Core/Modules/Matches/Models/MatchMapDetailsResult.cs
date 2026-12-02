using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

/// <summary>
/// The statistics of one map of a match, as the map page of the site shows: the score, each round half with the numbers of every survivor and infected player, and the players connected to the server.
/// </summary>
public class MatchMapDetailsResult
{
    /// <summary>Identifier of the match.</summary>
    /// <example>1532</example>
    public required int MatchId { get; init; }

    /// <summary>Identifier of the statistics file of the map.</summary>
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
    /// <example>300</example>
    public int? TeamAScore { get; init; }

    /// <summary>Score of team B at the end of the map, adding up every map of the match so far. Absent when the statistics file has no score.</summary>
    /// <example>200</example>
    public int? TeamBScore { get; init; }

    /// <summary>The round halves of the map, in the order they were played: in each one a team plays as survivors and the other as infected. Empty when the statistics file could not be read.</summary>
    public required IReadOnlyList<MatchHalfResult> Halves { get; init; }

    /// <summary>Every player connected to the server when the statistics of the map were written, in the order of the file.</summary>
    public required IReadOnlyList<PlayerReferenceResult> ConnectedPlayers { get; init; }

    /// <summary>Address of the map page on the site, relative to the site.</summary>
    /// <example>/matches/1532/statistics/8841</example>
    public required string Url { get; init; }
}
