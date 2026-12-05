namespace L4D2PlayStats.Hub.Core.Modules.Bans.Enums;

/// <summary>
/// What a ban blocks. A ban can block several things.
/// </summary>
[Flags]
public enum BanScopes
{
    /// <summary>Nothing.</summary>
    None = 0,

    /// <summary>Joining the game servers.</summary>
    Servers = 1,

    /// <summary>Writing in the chat of the live page.</summary>
    SiteChat = 2,

    /// <summary>Voting in the community ranking.</summary>
    CommunityVotes = 4,

    /// <summary>Asking for bans.</summary>
    BanRequests = 8,

    /// <summary>Voting on ban requests.</summary>
    BanVotes = 16,

    /// <summary>Asking for a change of name.</summary>
    NameRequests = 32,

    /// <summary>Buying skins.</summary>
    SkinPurchases = 64,

    /// <summary>Taking part in championships.</summary>
    Championships = 128,

    /// <summary>Showing streaming channels on the site.</summary>
    StreamChannels = 256
}
