using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string IncidentsAdminUrl = CoreConsts.IncidentsAdminPath;
    public const string IncidentsApiRoute = "api/incidents";
    public const string IncidentsDamageTab = "damage";
    public const string IncidentsDeathsTab = "deaths";
    public const string IncidentsSettingsTab = "settings";
    public const int IncidentsAdminPageSize = 20;
    public const int IncidentMaxRequestBytes = 262144;
    public const string IncidentOffsetFormat = "+0.0 s;-0.0 s;0.0 s";
    public const string IncidentPlayerInvalidMessage = "The incident needs the SteamID64 of a player.";
    public const string IncidentKindInvalidMessage = "The incident needs what happened.";
    public const string IncidentDetailsInvalidMessage = "The incident needs its details.";
    public const string IncidentNotFoundMessage = "The incident was not found, or it was already decided.";
}
