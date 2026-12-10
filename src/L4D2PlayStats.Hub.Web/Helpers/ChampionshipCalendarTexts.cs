using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class ChampionshipCalendarTexts
{
    public static string Details(IReadOnlyList<ChampionshipBroadcastLink> broadcasts, string? fallback)
    {
        return broadcasts.Count == 0 ? fallback ?? string.Empty : string.Join("\n", broadcasts.Select(broadcast => $"{broadcast.Title}: {broadcast.Url}"));
    }
}
