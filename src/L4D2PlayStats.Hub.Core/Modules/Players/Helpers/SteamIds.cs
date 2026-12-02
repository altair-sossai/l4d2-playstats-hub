using System.Globalization;
namespace L4D2PlayStats.Hub.Core.Modules.Players.Helpers;

public static class SteamIds
{
    public static string ProfileUrl(long communityId)
    {
        return $"{AppConsts.SteamProfileUrl}{communityId}";
    }

    public static string SteamId(long communityId)
    {
        var accountId = communityId - AppConsts.SteamCommunityIdBase;

        return $"STEAM_1:{accountId % 2}:{accountId / 2}";
    }

    public static string DisplaySteamId(long communityId)
    {
        var accountId = communityId - AppConsts.SteamCommunityIdBase;

        return $"STEAM_0:{accountId % 2}:{accountId / 2}";
    }

    public static string Steam3(long communityId)
    {
        return $"[U:1:{communityId - AppConsts.SteamCommunityIdBase}]";
    }

    public static bool IsValid(long communityId)
    {
        return communityId > AppConsts.SteamCommunityIdBase;
    }

    public static bool TryParse(string? value, out long communityId)
    {
        return long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out communityId) && IsValid(communityId);
    }
}
