using L4D2PlayStats.Hub.Core.Modules.Live.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Live.Models;

/// <summary>
/// An item of the feed of a game server: a chat message or a play of the match, in the order they happened.
/// </summary>
public class LiveFeedItemResult
{
    /// <summary>Position of the item in the feed, growing with each new item. Pass the highest one received as <c>after</c> to get only the newer items.</summary>
    /// <example>42</example>
    public required long Sequence { get; init; }

    /// <summary>When it happened, in UTC.</summary>
    public required DateTime At { get; init; }

    /// <summary>Whether the item is a chat message or a play.</summary>
    /// <example>Message</example>
    public required LiveFeedItemKind Kind { get; init; }

    /// <summary>The chat message. Present only when <c>kind</c> is <c>Message</c>.</summary>
    public LiveChatMessageResult? Message { get; init; }

    /// <summary>The play. Present only when <c>kind</c> is <c>Event</c>.</summary>
    public LiveEventResult? Event { get; init; }
}
