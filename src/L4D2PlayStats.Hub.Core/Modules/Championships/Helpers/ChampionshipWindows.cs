namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipWindows
{
    public static bool IsOpen(DateTime scheduledAtUtc, int minutesBefore, int hoursAfter, DateTime nowUtc)
    {
        return nowUtc >= scheduledAtUtc.AddMinutes(-minutesBefore) && nowUtc <= scheduledAtUtc.AddHours(hoursAfter);
    }
}
