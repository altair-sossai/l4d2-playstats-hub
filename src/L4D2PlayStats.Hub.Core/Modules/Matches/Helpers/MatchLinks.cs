namespace L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;

public static class MatchLinks
{
    public static string Page(int matchId)
    {
        return $"{AppConsts.MatchesPath}/{matchId}";
    }

    public static string Map(int matchId, int fileId)
    {
        return $"{Page(matchId)}{AppConsts.MatchStatisticsUrlSegment}{fileId}";
    }
}
