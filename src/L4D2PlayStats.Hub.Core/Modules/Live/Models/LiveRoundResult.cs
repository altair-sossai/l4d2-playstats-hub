using L4D2PlayStats.Hub.Core.Modules.Live.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Live.Models;

/// <summary>
/// State of the round being played.
/// </summary>
public class LiveRoundResult
{
    /// <summary>True while the players get ready and the round has not started.</summary>
    /// <example>false</example>
    public required bool IsInReady { get; init; }

    /// <summary>True while the game is paused.</summary>
    /// <example>false</example>
    public required bool IsInPause { get; init; }

    /// <summary>False in the first half of the map, when the first team plays as survivors; true in the second half.</summary>
    /// <example>false</example>
    public required bool InSecondHalf { get; init; }

    /// <summary>Progress points the survivors earn by reaching the end of the map.</summary>
    /// <example>400</example>
    public required int MaxChapterProgressPoints { get; init; }

    /// <summary>Point of the map where the tank spawns, from 0 to 1. 0 when there is no tank in this map.</summary>
    /// <example>0.62</example>
    public required decimal TankPercent { get; init; }

    /// <summary>Point of the map where the witch spawns, from 0 to 1. 0 when there is no witch in this map.</summary>
    /// <example>0.35</example>
    public required decimal WitchPercent { get; init; }

    /// <summary>Whether the server requires the anti-cheat client. Absent when the server did not send it.</summary>
    /// <example>Enabled</example>
    public AntiCheatStatus? AntiCheat { get; init; }
}
