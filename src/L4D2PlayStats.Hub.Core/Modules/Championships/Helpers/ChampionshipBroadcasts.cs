using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipBroadcasts
{
    public static List<ChampionshipBroadcast> Ordered(Championship championship)
    {
        return championship.Broadcasts.OrderBy(broadcast => broadcast.Order).ThenBy(broadcast => broadcast.Id).ToList();
    }

    public static List<ChampionshipBroadcastLink> Links(Championship championship)
    {
        return Ordered(championship).Select(broadcast => new ChampionshipBroadcastLink(broadcast.Title, broadcast.Url)).ToList();
    }

    public static bool IsOnAir(DateTime scheduledAtUtc, int minutesBefore, DateTime nowUtc)
    {
        return nowUtc >= scheduledAtUtc.AddMinutes(-minutesBefore) && nowUtc <= scheduledAtUtc.AddHours(AppConsts.ChampionshipNextGameLiveHours);
    }

    public static bool IsOnAir(Championship championship, ChampionshipSeries series, DateTime nowUtc)
    {
        if (series.Finished || series.Bye || championship.Broadcasts.Count == 0)
            return false;

        return series.Games.Any(game => game.IsInProgress) || series.ScheduledAtUtc is { } scheduled && IsOnAir(scheduled, championship.BroadcastMinutesBefore, nowUtc);
    }

    public static string? Link(string? value)
    {
        var trimmed = Text.Clip(value, AppConsts.ChampionshipUrlMaxLength);

        if (trimmed == null)
            return null;

        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            throw new ChampionshipException("Links must start with http:// or https://.");

        return trimmed;
    }
}
