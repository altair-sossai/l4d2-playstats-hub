namespace L4D2PlayStats.Hub.Core.Modules.Bans.Enums;

/// <summary>
/// Who added a ban, as the bans page shows it.
/// </summary>
public enum BanOrigin
{
    /// <summary>Added through the site, without an administrator named, such as a ban applied when a ban request was approved.</summary>
    Site,

    /// <summary>Added by an administrator, on the site or in a game server.</summary>
    Administrator,

    /// <summary>Added by a vote of the players in a game server.</summary>
    Vote,

    /// <summary>Added by a game server.</summary>
    GameServer,

    /// <summary>Imported from a ban list of a game server.</summary>
    Import,

    /// <summary>Added by a rule, such as the one of the players who abandon a match, without anyone deciding it.</summary>
    AutomaticRule
}
