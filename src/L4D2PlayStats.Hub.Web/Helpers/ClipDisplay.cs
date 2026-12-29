using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Clips;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class ClipDisplay
{
    public static string Offset(Clip clip, DateTime when)
    {
        var seconds = (int)Math.Round((when - clip.MomentAtUtc).TotalSeconds);

        return seconds.ToString(AppConsts.ClipOffsetFormat, CultureInfo.InvariantCulture);
    }
}
