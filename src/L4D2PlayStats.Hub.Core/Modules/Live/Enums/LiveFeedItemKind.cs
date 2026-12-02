namespace L4D2PlayStats.Hub.Core.Modules.Live.Enums;

/// <summary>
/// Kind of an item of the feed of a game server.
/// </summary>
public enum LiveFeedItemKind
{
    /// <summary>A chat message, in <c>message</c>.</summary>
    Message,

    /// <summary>A play of the match, in <c>event</c>.</summary>
    Event
}
