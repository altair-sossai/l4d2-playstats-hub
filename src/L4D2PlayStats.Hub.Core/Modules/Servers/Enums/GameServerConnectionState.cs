namespace L4D2PlayStats.Hub.Core.Modules.Servers.Enums;

/// <summary>
/// Connection state of a game server with the site.
/// </summary>
public enum GameServerConnectionState
{
    /// <summary>The game server has never contacted the site since it was added.</summary>
    Waiting,

    /// <summary>The game server is sending its data to the site.</summary>
    Online,

    /// <summary>The game server stopped contacting the site. An empty game server hibernates and shows as offline until someone joins.</summary>
    Offline,

    /// <summary>The game server contacted the site with a key that is no longer valid, so its data is refused.</summary>
    InvalidKey
}
