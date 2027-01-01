using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Settings.Helpers;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class Display
{
    public static string Percent(decimal value)
    {
        return (value * 100).ToString("0", CultureInfo.CurrentCulture) + "%";
    }

    public static string Number(decimal value)
    {
        return value.ToString("N0", CultureInfo.CurrentCulture);
    }

    public static string PerGame(int value, int games)
    {
        return games == 0 ? "-" : (value / (decimal)games).ToString("N1", CultureInfo.CurrentCulture);
    }

    public static string Duration(DateTime? start, DateTime? end)
    {
        if (start == null || end == null || end < start)
            return "-";

        var elapsed = end.Value - start.Value;

        return elapsed.TotalHours >= 1 ? $"{(int)elapsed.TotalHours}h {elapsed.Minutes:00}m" : $"{elapsed.Minutes}m";
    }

    public static string VideoPosition(int seconds)
    {
        var position = TimeSpan.FromSeconds(seconds);

        return position.TotalHours >= 1 ? $"{(int)position.TotalHours}:{position.Minutes:00}:{position.Seconds:00}" : $"{position.Minutes}:{position.Seconds:00}";
    }

    public static string TimeLeft(DateTime end, DateTime now)
    {
        var left = end > now ? end - now : TimeSpan.Zero;

        if (left.TotalDays >= 1)
            return $"{(int)left.TotalDays}d {left.Hours}h";

        return left.TotalHours >= 1 ? $"{left.Hours}h {left.Minutes}m" : $"{left.Minutes}m";
    }

    public static string Date(DateTime utc, TimeZoneInfo timeZone)
    {
        return SiteTime.FromUtc(utc, timeZone).ToString(AppConsts.ShortDateFormat, CultureInfo.CurrentCulture);
    }

    public static string DateTime(DateTime utc, TimeZoneInfo timeZone)
    {
        return SiteTime.FromUtc(utc, timeZone).ToString(AppConsts.ShortDateTimeFormat, CultureInfo.CurrentUICulture);
    }

    public static string WeekdayDateTime(DateTime utc, TimeZoneInfo timeZone)
    {
        var local = SiteTime.FromUtc(utc, timeZone);

        return $"{local.ToString(AppConsts.WeekdayFormat, CultureInfo.CurrentUICulture)} {local.ToString(AppConsts.ShortDateTimeFormat, CultureInfo.CurrentUICulture)}";
    }
}
