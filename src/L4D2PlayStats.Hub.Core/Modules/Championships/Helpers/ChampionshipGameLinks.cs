using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipGameLinks
{
    public static List<ChampionshipGameLink> Ordered(ChampionshipGame game)
    {
        return game.Links.OrderBy(link => link.Order).ThenBy(link => link.Id).ToList();
    }

    public static string? Link(ChampionshipGameLinkType type, string? value)
    {
        var url = ChampionshipBroadcasts.Link(value);

        if (url == null)
            return null;

        var hosts = Hosts(type);

        if (hosts.Count > 0 && !hosts.Contains(new Uri(url).Host, StringComparer.OrdinalIgnoreCase))
            throw new ChampionshipException(type switch
            {
                ChampionshipGameLinkType.YouTube => "This is not a link to YouTube.",
                ChampionshipGameLinkType.Twitch => "This is not a link to Twitch.",
                _ => "This is not a link to Kick."
            });

        return url;
    }

    public static IReadOnlyList<string> Hosts(ChampionshipGameLinkType type)
    {
        return type switch
        {
            ChampionshipGameLinkType.YouTube => [.. AppConsts.YouTubeHosts, AppConsts.YouTubeShortHost],
            ChampionshipGameLinkType.Twitch => [.. AppConsts.TwitchHosts, AppConsts.TwitchClipsHost],
            ChampionshipGameLinkType.Kick => AppConsts.KickHosts,
            _ => []
        };
    }
}
