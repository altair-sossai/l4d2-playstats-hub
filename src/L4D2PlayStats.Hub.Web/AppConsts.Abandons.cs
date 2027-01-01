using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string AbandonsAdminUrl = CoreConsts.AbandonsAdminPath;
    public const string AbandonsApiRoute = "api/abandons";
    public const string AbandonsListTab = "abandons";
    public const string AbandonsSettingsTab = "settings";
    public const int AbandonsAdminPageSize = 20;
    public const string AbandonPlayerInvalidMessage = "The abandon needs the SteamID64 of a player.";
    public const string AbandonKindInvalidMessage = "The abandon needs how the player left the match.";
    public const string AbandonNotFoundMessage = "The abandon was not found, or it was already undone.";
    public const string RulesUrl = CoreConsts.RulesPath;
    public const string RulesAbandonsUrl = RulesUrl + "#abandons";
    public const string RulesTeamDamageUrl = RulesUrl + "#friendly-fire";
    public const string RulesAdminUrl = "/admin/rules";
}
