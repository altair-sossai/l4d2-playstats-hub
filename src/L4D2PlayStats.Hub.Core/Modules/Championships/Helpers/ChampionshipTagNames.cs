namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipTagNames
{
    public static string Compose(string tag, string name)
    {
        var prefix = tag + AppConsts.ChampionshipTeamTagSeparator;

        if (name.StartsWith(prefix, StringComparison.Ordinal))
            return name;

        var room = Math.Max(AppConsts.ForcedNameMaxLength - prefix.Length, 0);
        var clipped = name.Length > room ? name[..room].TrimEnd() : name;

        return prefix + clipped;
    }

    public static bool IsActive(DateTime scheduledAtUtc, int minutesBefore, int hoursAfter, DateTime nowUtc)
    {
        return nowUtc >= scheduledAtUtc.AddMinutes(-minutesBefore) && nowUtc <= scheduledAtUtc.AddHours(hoursAfter);
    }
}
