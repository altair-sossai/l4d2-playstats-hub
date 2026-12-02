using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Players;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipPlayers
{
    public static string Name(IReadOnlyDictionary<long, PlayerProfile> profiles, IReadOnlyDictionary<long, string> names, long communityId)
    {
        var profile = profiles.GetValueOrDefault(communityId);

        return profile?.DisplayName ?? profile?.Name ?? names.GetValueOrDefault(communityId) ?? communityId.ToString(CultureInfo.InvariantCulture);
    }

    public static int? Hours(IReadOnlyDictionary<long, PlayerProfile> profiles, long communityId)
    {
        var minutes = profiles.GetValueOrDefault(communityId)?.Left4Dead2Minutes;

        return minutes == null ? null : minutes / AppConsts.MinutesPerHour;
    }
}
