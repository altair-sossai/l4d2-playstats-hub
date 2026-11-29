namespace L4D2PlayStats.Hub.Core.Modules.Bans.Enums;

[Flags]
public enum BanScopes
{
    None = 0,
    Servers = 1,
    SiteChat = 2,
    CommunityVotes = 4,
    BanRequests = 8,
    BanVotes = 16,
    NameRequests = 32,
    SkinPurchases = 64,
    Championships = 128
}
