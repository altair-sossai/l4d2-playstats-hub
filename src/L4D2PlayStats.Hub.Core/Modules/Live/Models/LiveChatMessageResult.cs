using L4D2PlayStats.Hub.Core.Modules.Live.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Live.Models;

/// <summary>
/// A chat message of a game server, or of the chat of its live page.
/// </summary>
public class LiveChatMessageResult
{
    /// <summary>Team of the author when the message was sent, or <c>External</c> for a message sent from the live page of the site.</summary>
    /// <example>Survivor</example>
    public required LiveTeam Team { get; init; }

    /// <summary>True for a message sent to everyone; false for a message sent only to the team of the author.</summary>
    /// <example>true</example>
    public required bool IsPublic { get; init; }

    /// <summary>Author of the message.</summary>
    public required LivePlayerResult Player { get; init; }

    /// <summary>True when the author is an administrator of the game server.</summary>
    /// <example>false</example>
    public required bool IsAdmin { get; init; }

    /// <summary>Text of the message.</summary>
    /// <example>gg</example>
    public string? Text { get; init; }
}
