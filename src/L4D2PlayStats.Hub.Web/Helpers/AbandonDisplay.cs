using L4D2PlayStats.Hub.Core.Modules.Abandons.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using Microsoft.Extensions.Localization;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class AbandonDisplay
{
    private const int HoursInDay = 24;

    public static string Kind(AbandonKind kind)
    {
        return kind switch
        {
            AbandonKind.Spectators => "Went to the spectators",
            AbandonKind.Away => "Moved to the spectators for being away",
            AbandonKind.ConnectionLost => "Lost the connection",
            _ => "Left the server"
        };
    }

    public static string Reason(AbandonKind kind)
    {
        return kind switch
        {
            AbandonKind.Spectators => "Abandoned the match: went to the spectators and did not come back",
            AbandonKind.Away => "Abandoned the match: was away and did not come back",
            AbandonKind.ConnectionLost => "Abandoned the match: lost the connection and did not come back",
            _ => "Abandoned the match: left the server and did not come back"
        };
    }

    public static string Ban(int hours, IStringLocalizer<SharedResource> localizer)
    {
        if (hours == 0)
            return localizer["No ban"].Value;

        if (hours % HoursInDay != 0)
            return localizer["{0} h", hours].Value;

        var days = hours / HoursInDay;

        return days == 1 ? localizer["1 day"].Value : localizer["{0} days", days].Value;
    }
}
