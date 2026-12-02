using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// A series between two teams: one or more games, won by the team that wins more than half of them.
/// </summary>
public class ChampionshipSeriesResult
{
    /// <summary>Identifier of the series, used by <c>GET /api/v1/championships/{slug}/series/{id}</c>.</summary>
    /// <example>120</example>
    public required int Id { get; init; }

    /// <summary>Identifier of the stage of the series.</summary>
    /// <example>7</example>
    public required int StageId { get; init; }

    /// <summary>Name of the stage of the series.</summary>
    /// <example>Group stage</example>
    public required string StageName { get; init; }

    /// <summary>Number of the round in the stage, starting at 1.</summary>
    /// <example>2</example>
    public required int Round { get; init; }

    /// <summary>Number of rounds of the stage. In a knockout stage the round equal to it is the final.</summary>
    /// <example>3</example>
    public required int RoundCount { get; init; }

    /// <summary>True for the series for the third place of a knockout stage.</summary>
    public required bool ThirdPlace { get; init; }

    /// <summary>Name of the group of a league. Absent in knockout stages.</summary>
    /// <example>A</example>
    public string? Group { get; init; }

    /// <summary>Number of games of the series: a team needs to win more than half of them.</summary>
    /// <example>3</example>
    public required int BestOf { get; init; }

    /// <summary>State of the series.</summary>
    /// <example>Finished</example>
    public required ChampionshipSeriesStatus Status { get; init; }

    /// <summary>The first team. Absent while it is not known.</summary>
    public ChampionshipTeamReferenceResult? TeamA { get; init; }

    /// <summary>The second team. Absent while it is not known or when the series is a bye.</summary>
    public ChampionshipTeamReferenceResult? TeamB { get; init; }

    /// <summary>Games won by the first team that count for the series.</summary>
    /// <example>2</example>
    public required int WinsA { get; init; }

    /// <summary>Games won by the second team that count for the series.</summary>
    /// <example>1</example>
    public required int WinsB { get; init; }

    /// <summary>Identifier of the team that won the series. Absent while it is not over, or when a league series ended in a draw.</summary>
    /// <example>42</example>
    public int? WinnerTeamId { get; init; }

    /// <summary>True when the series was decided without playing (walkover).</summary>
    public required bool Walkover { get; init; }

    /// <summary>When the series is scheduled to start, in UTC. Absent when the date is not set.</summary>
    public DateTime? ScheduledAt { get; init; }

    /// <summary>Deadline to play the series, in UTC. Absent when there is none.</summary>
    public DateTime? Deadline { get; init; }

    /// <summary>Notes of the administrators about the series. Absent when there are none.</summary>
    public string? Notes { get; init; }

    /// <summary>Campaign vetoed by the first team. Present only when the stage uses vetoes and the team vetoed one.</summary>
    /// <example>Dead Center</example>
    public string? TeamAVeto { get; init; }

    /// <summary>Campaign vetoed by the second team. Present only when the stage uses vetoes and the team vetoed one.</summary>
    /// <example>No Mercy</example>
    public string? TeamBVeto { get; init; }

    /// <summary>Address of the series page on the site, relative to the site.</summary>
    /// <example>/championships/summer-cup-2026/series/120</example>
    public required string Url { get; init; }

    /// <summary>The games of the series, by number.</summary>
    public required IReadOnlyList<ChampionshipGameResult> Games { get; init; }
}
