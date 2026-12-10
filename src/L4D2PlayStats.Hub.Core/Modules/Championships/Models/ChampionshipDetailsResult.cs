using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// A championship with its settings, rules, podium, stages, campaigns and participants. The teams, standings, bracket, games and statistics have their own endpoints.
/// </summary>
public class ChampionshipDetailsResult : ChampionshipSummaryResult
{
    /// <summary>Game configuration used in the games, such as the name of the competitive config. Absent when it is not set.</summary>
    /// <example>ZoneMod 2.8.9</example>
    public string? GameConfiguration { get; init; }

    /// <summary>Number of players of each team in a game.</summary>
    /// <example>4</example>
    public required int PlayersPerGame { get; init; }

    /// <summary>Maximum number of players in a team, substitutes included.</summary>
    /// <example>5</example>
    public required int RosterSize { get; init; }

    /// <summary>True when the teams may have substitutes.</summary>
    public required bool Substitutes { get; init; }

    /// <summary>Maximum number of participants. Absent when there is no limit.</summary>
    /// <example>40</example>
    public int? MaxParticipants { get; init; }

    /// <summary>Places still free for participants. Absent when there is no limit.</summary>
    /// <example>8</example>
    public int? PlacesLeft { get; init; }

    /// <summary>True when players can ask to join the championship on the site while it gathers its participants.</summary>
    public required bool JoinRequests { get; init; }

    /// <summary>True when the players must use the anti-cheat of the site in the games.</summary>
    public required bool AntiCheatRequired { get; init; }

    /// <summary>How the participants are split into teams.</summary>
    /// <example>Snake</example>
    public required ChampionshipDraftMethod DraftMethod { get; init; }

    /// <summary>Address of the first broadcast in <see cref="Broadcasts"/>, kept for older clients. Absent when there is none.</summary>
    /// <example>https://www.twitch.tv/example</example>
    public string? StreamUrl { get; init; }

    /// <summary>The channels where the games are streamed live, in the order the administration chose. Empty when there are none.</summary>
    public required IReadOnlyList<ChampionshipBroadcastResult> Broadcasts { get; init; }

    /// <summary>Address of the recorded videos of the games. Absent when there is none.</summary>
    /// <example>https://www.youtube.com/@example</example>
    public string? VideosUrl { get; init; }

    /// <summary>Why the championship was cancelled. Present only when it was cancelled and a reason was given.</summary>
    public string? CancelReason { get; init; }

    /// <summary>The rules in the languages they were written in. Absent when there are no rules.</summary>
    public ChampionshipRulesResult? Rules { get; init; }

    /// <summary>The first three places. Present only when the championship is finished and its last stage decided a champion.</summary>
    public ChampionshipPodiumResult? Podium { get; init; }

    /// <summary>Addresses of the images of the gallery, relative to the site. Empty when there are none.</summary>
    public required IReadOnlyList<string> GalleryUrls { get; init; }

    /// <summary>The stages, in the order they are played.</summary>
    public required IReadOnlyList<ChampionshipStageResult> Stages { get; init; }

    /// <summary>Names of the campaigns that can be played in the championship, in alphabetical order.</summary>
    public required IReadOnlyList<string> Campaigns { get; init; }

    /// <summary>The participants, in the order they were added.</summary>
    public required IReadOnlyList<PlayerReferenceResult> Participants { get; init; }
}
