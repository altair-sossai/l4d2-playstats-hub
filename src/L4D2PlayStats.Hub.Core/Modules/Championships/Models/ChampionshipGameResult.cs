using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// A game of a series: one campaign played in versus mode.
/// </summary>
public class ChampionshipGameResult
{
    /// <summary>Number of the game in the series, starting at 1.</summary>
    /// <example>1</example>
    public required int Number { get; init; }

    /// <summary>State of the game.</summary>
    /// <example>Played</example>
    public required ChampionshipGameStatus Status { get; init; }

    /// <summary>Name of the campaign. Absent while it is not chosen.</summary>
    /// <example>Dark Carnival</example>
    public string? Campaign { get; init; }

    /// <summary>How the campaign was chosen. Absent while it is not chosen.</summary>
    /// <example>Pick</example>
    public ChampionshipCampaignSource? CampaignSource { get; init; }

    /// <summary>Identifier of the team that picked the campaign. Present only for picked campaigns.</summary>
    /// <example>42</example>
    public int? PickedByTeamId { get; init; }

    /// <summary>Score of the first team of the series in the game, before penalties. 0 while the game is pending.</summary>
    /// <example>2850</example>
    public required int TeamAScore { get; init; }

    /// <summary>Score of the second team of the series in the game, before penalties. 0 while the game is pending.</summary>
    /// <example>2410</example>
    public required int TeamBScore { get; init; }

    /// <summary>Points taken from the score of the first team as a penalty.</summary>
    /// <example>0</example>
    public required int TeamAPenalty { get; init; }

    /// <summary>Points taken from the score of the second team as a penalty.</summary>
    /// <example>0</example>
    public required int TeamBPenalty { get; init; }

    /// <summary>Final score of the first team: the score minus the penalty. The team with the higher total wins the game.</summary>
    /// <example>2850</example>
    public required int TeamATotal { get; init; }

    /// <summary>Final score of the second team: the score minus the penalty.</summary>
    /// <example>2410</example>
    public required int TeamBTotal { get; init; }

    /// <summary>True when the game is a replay of an earlier one.</summary>
    public required bool Replay { get; init; }

    /// <summary>When the game was played, in UTC. Absent while it is not played.</summary>
    public DateTime? PlayedAt { get; init; }

    /// <summary>Identifier of the match recorded by the game server for this game. Absent when the result was typed or the game is not played.</summary>
    /// <example>1532</example>
    public int? MatchId { get; init; }

    /// <summary>Address of the match page on the site, relative to the site. Present only with <c>matchId</c>.</summary>
    /// <example>/matches/1532</example>
    public string? MatchUrl { get; init; }

    /// <summary>Where the result came from. Absent while there is no result.</summary>
    /// <example>Match</example>
    public ChampionshipResultSource? ResultSource { get; init; }

    /// <summary>Notes of the administrators about the game. Absent when there are none.</summary>
    public string? Notes { get; init; }

    /// <summary>Recordings of the game, in the order chosen by the administration. Empty when there are none.</summary>
    public required IReadOnlyList<ChampionshipGameLinkResult> Links { get; init; }
}
