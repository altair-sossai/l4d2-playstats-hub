using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using Microsoft.Extensions.Localization;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class PenaltyDisplay
{
    private const int HoursInDay = 24;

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
