using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Enums;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Helpers;

public static class BanNotices
{
    public static IEnumerable<NotificationMessage> Banned(BanScopes scopes)
    {
        return scopes.Each().Select(BannedFrom);
    }

    public static IEnumerable<NotificationMessage> Lifted(BanScopes scopes)
    {
        return scopes.Each().Select(LiftedFrom);
    }

    private static NotificationMessage BannedFrom(BanScopes scope)
    {
        return scope switch
        {
            BanScopes.SiteChat => new NotificationMessage(NotificationTopic.Chat, "You were banned from the chat of the site.", null),
            BanScopes.CommunityVotes => new NotificationMessage(NotificationTopic.Community, "You can no longer vote in the community ranking.", AppConsts.CommunityPath),
            BanScopes.BanRequests => new NotificationMessage(NotificationTopic.Bans, "You can no longer ask for the ban of a player.", AppConsts.BanReportsPath),
            BanScopes.BanVotes => new NotificationMessage(NotificationTopic.Bans, "You can no longer vote on bans.", AppConsts.BanReportsPath),
            BanScopes.NameRequests => new NotificationMessage(NotificationTopic.ForcedNames, "You can no longer ask for a new name.", AppConsts.NameRequestsPath),
            BanScopes.SkinPurchases => new NotificationMessage(NotificationTopic.Skins, "You can no longer buy skins.", AppConsts.SkinsPath),
            BanScopes.Championships => new NotificationMessage(NotificationTopic.Championships, "You can no longer ask to join the championships.", AppConsts.ChampionshipsPath),
            BanScopes.StreamChannels => new NotificationMessage(NotificationTopic.StreamChannels, AppConsts.StreamChannelsBannedMessage, AppConsts.StreamChannelsPath),
            _ => new NotificationMessage(NotificationTopic.Bans, "You were banned from the game servers. The bans page shows the reason and when it ends.", AppConsts.BansPath)
        };
    }

    private static NotificationMessage LiftedFrom(BanScopes scope)
    {
        return scope switch
        {
            BanScopes.SiteChat => new NotificationMessage(NotificationTopic.Chat, "You can use the chat of the site again.", null),
            BanScopes.CommunityVotes => new NotificationMessage(NotificationTopic.Community, "You can vote in the community ranking again.", AppConsts.CommunityPath),
            BanScopes.BanRequests => new NotificationMessage(NotificationTopic.Bans, "You can ask for the ban of a player again.", AppConsts.BanReportsPath),
            BanScopes.BanVotes => new NotificationMessage(NotificationTopic.Bans, "You can vote on bans again.", AppConsts.BanReportsPath),
            BanScopes.NameRequests => new NotificationMessage(NotificationTopic.ForcedNames, "You can ask for a new name again.", AppConsts.NameRequestsPath),
            BanScopes.SkinPurchases => new NotificationMessage(NotificationTopic.Skins, "You can buy skins again.", AppConsts.SkinsPath),
            BanScopes.Championships => new NotificationMessage(NotificationTopic.Championships, "You can ask to join the championships again.", AppConsts.ChampionshipsPath),
            BanScopes.StreamChannels => new NotificationMessage(NotificationTopic.StreamChannels, "You can show your streaming channels again.", AppConsts.StreamChannelsPath),
            _ => new NotificationMessage(NotificationTopic.Bans, "Your ban from the game servers was lifted. You can play again.", null)
        };
    }
}
