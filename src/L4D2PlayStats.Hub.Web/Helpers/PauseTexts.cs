using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class PauseTexts
{
    public static string Title(SiteAction action)
    {
        return action switch
        {
            SiteAction.CommunityVotes => "Votes",
            SiteAction.SkinPurchases => "Purchases",
            SiteAction.SkinEquipment => "Changing skins",
            SiteAction.NameRequests => "Name requests",
            SiteAction.BanRequests => "Ban requests",
            SiteAction.BanVotes => "Votes on bans",
            SiteAction.SiteChat => "Site chat",
            SiteAction.RemoteCommands => "Remote commands",
            _ => "Read-only mode"
        };
    }

    public static string Allowed(SiteAction action)
    {
        return action switch
        {
            SiteAction.CommunityVotes => "Votes allowed",
            SiteAction.SkinPurchases => "Purchases allowed",
            SiteAction.SkinEquipment => "Changing skins allowed",
            SiteAction.NameRequests => "Name requests allowed",
            SiteAction.BanRequests => "Ban requests allowed",
            SiteAction.BanVotes => "Votes on bans allowed",
            SiteAction.SiteChat => "Messages allowed",
            SiteAction.RemoteCommands => "Sending commands allowed",
            _ => "Actions of the players allowed"
        };
    }

    public static string Help(SiteAction action)
    {
        return action switch
        {
            SiteAction.CommunityVotes => "When it is off nobody can vote, and the ranking, the latest votes and !mix keep working.",
            SiteAction.SkinPurchases => "When it is off nobody can buy skins. The shop stays visible, the stars keep adding up and the administration can still gift and refund.",
            SiteAction.SkinEquipment => "When it is off nobody can equip or take off a skin on the site, and a change made in the game is not saved. What is equipped stays equipped.",
            SiteAction.NameRequests => "When it is off nobody can ask for a new name. The requests already made can still be answered or cancelled.",
            SiteAction.BanRequests => "When it is off nobody can open a request. The requests already made and the votes in progress continue.",
            SiteAction.BanVotes => "When it is off nobody can vote on bans, and the time left of the votes in progress stops until you allow them again.",
            SiteAction.SiteChat => "When it is off only the administrators can write in the game chat from the site. The game chat stays visible.",
            SiteAction.RemoteCommands => "When it is off no command can be sent from the site. The log stays visible and the site still tells the servers about bans.",
            _ => "When it is off the site is read only for the players: no votes, purchases, requests, chat messages or captain actions. The administration keeps working."
        };
    }

    public static string Paused(SiteAction action)
    {
        return action switch
        {
            SiteAction.CommunityVotes => "The voting is paused right now.",
            SiteAction.SkinPurchases => "The purchases are paused right now.",
            SiteAction.SkinEquipment => "Changing skins is paused right now.",
            SiteAction.NameRequests => CoreConsts.NameRequestsPausedMessage,
            SiteAction.BanRequests => CoreConsts.BanReportPausedMessage,
            SiteAction.BanVotes => CoreConsts.BanReportVotesPausedMessage,
            SiteAction.SiteChat => "The chat is paused right now.",
            SiteAction.RemoteCommands => "Sending commands is paused right now.",
            SiteAction.ChampionshipCaptains => CoreConsts.CaptainsPausedMessage,
            SiteAction.ChampionshipRequests => CoreConsts.ChampionshipRequestsPausedMessage,
            _ => "The site is read only right now."
        };
    }
}
