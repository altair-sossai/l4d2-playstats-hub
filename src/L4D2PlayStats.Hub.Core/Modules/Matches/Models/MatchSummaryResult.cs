using L4D2PlayStats.Hub.Core.Modules.Matches.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

/// <summary>
/// A match: a campaign played map after map by two teams on a game server, as listed on the matches page of the site.
/// </summary>
public class MatchSummaryResult
{
    /// <summary>Identifier of the match. Use it in <c>GET /api/v1/matches/{id}</c>.</summary>
    /// <example>1532</example>
    public required int Id { get; init; }

    /// <summary>The game server the match was played on.</summary>
    public required MatchServerResult Server { get; init; }

    /// <summary>Identifier of the season the match belongs to (<c>seasonId</c> in <c>GET /api/v1/periods</c>).</summary>
    /// <example>12</example>
    public required int SeasonId { get; init; }

    /// <summary>Name of the campaign. Absent when the maps do not belong to a known campaign (a custom campaign).</summary>
    /// <example>Dark Carnival</example>
    public string? Campaign { get; init; }

    /// <summary>Name of the game configuration loaded on the server during the match. Absent when the statistics files did not record one.</summary>
    /// <example>zonemod</example>
    public string? ConfigurationName { get; init; }

    /// <summary>True when the match counts for the ranking (competitive). False for a casual match, which changes no experience.</summary>
    public required bool Competitive { get; init; }

    /// <summary>Number of players in each team, such as 4 for a 4 versus 4 match.</summary>
    /// <example>4</example>
    public required int TeamSize { get; init; }

    /// <summary>Number of maps played.</summary>
    /// <example>5</example>
    public required int MapCount { get; init; }

    /// <summary>When the first map started, in UTC. For matches recorded before the start time was kept, the time of the statistics file of the first map, read in the time zone of the site.</summary>
    public required DateTime StartedAt { get; init; }

    /// <summary>When the last map ended, in UTC. Absent for matches recorded before the end time was kept.</summary>
    public DateTime? EndedAt { get; init; }

    /// <summary>Time of the statistics file of the last map, in UTC, read in the time zone of the site. Lists of matches are sorted by it, the newest first.</summary>
    public required DateTime LastMapAt { get; init; }

    /// <summary>The two teams, team A first.</summary>
    public required IReadOnlyList<MatchSummaryTeamResult> Teams { get; init; }

    /// <summary>The team with the higher final score. Absent when the match ended in a draw.</summary>
    public MatchTeamCode? Winner { get; init; }

    /// <summary>Address of the match page on the site, relative to the site.</summary>
    /// <example>/matches/1532</example>
    public required string Url { get; init; }
}
