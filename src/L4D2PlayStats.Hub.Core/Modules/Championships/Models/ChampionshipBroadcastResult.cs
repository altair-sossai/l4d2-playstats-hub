namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// A channel where the games of a championship are streamed live.
/// </summary>
public class ChampionshipBroadcastResult
{
    /// <summary>Name of the broadcast, as the administration wrote it.</summary>
    /// <example>Official Twitch</example>
    public required string Title { get; init; }

    /// <summary>Address of the channel.</summary>
    /// <example>https://www.twitch.tv/example</example>
    public required string Url { get; init; }
}
