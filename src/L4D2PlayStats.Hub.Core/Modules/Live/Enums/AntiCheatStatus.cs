namespace L4D2PlayStats.Hub.Core.Modules.Live.Enums;

/// <summary>
/// Whether the game server requires the anti-cheat client.
/// </summary>
public enum AntiCheatStatus
{
    /// <summary>The anti-cheat is off: anyone can play.</summary>
    Disabled = 0,

    /// <summary>The anti-cheat is on: only players running the validated client can play.</summary>
    Enabled = 1,

    /// <summary>The anti-cheat is on but its service cannot be reached, so nobody is being blocked right now.</summary>
    ApiUnavailable = 2
}
