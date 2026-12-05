using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class BanTexts
{
    public static string Label(BanScopes scope)
    {
        return scope switch
        {
            BanScopes.SiteChat => "Site chat",
            BanScopes.CommunityVotes => "Community votes",
            BanScopes.BanRequests => "Ban requests",
            BanScopes.BanVotes => "Votes on bans",
            BanScopes.NameRequests => "Name requests",
            BanScopes.SkinPurchases => "Skin purchases",
            BanScopes.Championships => "Championships",
            BanScopes.StreamChannels => "Streaming channels",
            _ => "Game servers"
        };
    }

    public static string Action(BanScopes scope)
    {
        return scope switch
        {
            BanScopes.SiteChat => "Write in the site chat",
            BanScopes.CommunityVotes => "Vote in the community ranking",
            BanScopes.BanRequests => "Ask for the ban of a player",
            BanScopes.BanVotes => "Vote on bans",
            BanScopes.NameRequests => "Ask for a new name",
            BanScopes.SkinPurchases => "Buy skins",
            BanScopes.Championships => "Ask to join the championships",
            BanScopes.StreamChannels => "Show streaming channels",
            _ => "Join the game servers"
        };
    }

    public static string Blocked(BanScopes scope)
    {
        return scope switch
        {
            BanScopes.SiteChat => "You have been banned from the chat.",
            BanScopes.CommunityVotes => "You can no longer vote in the community ranking.",
            BanScopes.BanRequests => CoreConsts.BanReportBlockedMessage,
            BanScopes.BanVotes => CoreConsts.BanReportBannedVoteMessage,
            BanScopes.NameRequests => CoreConsts.NameRequestsBannedMessage,
            BanScopes.SkinPurchases => "You can no longer buy skins.",
            BanScopes.Championships => CoreConsts.ChampionshipsBannedMessage,
            BanScopes.StreamChannels => CoreConsts.StreamChannelsBannedMessage,
            _ => "You were banned from the game servers."
        };
    }

    public static string Style(BanScopes scope)
    {
        return scope == BanScopes.Servers ? "danger" : "warning";
    }
}
