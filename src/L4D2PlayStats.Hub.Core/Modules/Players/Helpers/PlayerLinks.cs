namespace L4D2PlayStats.Hub.Core.Modules.Players.Helpers;

public static class PlayerLinks
{
    public static string Avatar(long communityId)
    {
        return $"{AppConsts.PlayerAvatarUrl}{communityId}";
    }
}
