namespace L4D2PlayStats.Hub.Core.Modules.Players.Models;

/// <summary>
/// Another Steam account that connected to the game servers from the same address as the player.
/// </summary>
public class PlayerRelatedAccountResult
{
    /// <summary>The other account.</summary>
    public required PlayerReferenceResult Player { get; init; }

    /// <summary>When the other account last connected to a game server, in UTC.</summary>
    public required DateTime LastConnectedAt { get; init; }

    /// <summary>How many times the other account connected to the game servers.</summary>
    /// <example>37</example>
    public required long ConnectionCount { get; init; }
}
