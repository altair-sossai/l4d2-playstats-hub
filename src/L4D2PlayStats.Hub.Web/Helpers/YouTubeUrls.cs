namespace L4D2PlayStats.Hub.Web.Helpers;

public static class YouTubeUrls
{
    public static string Watch(string videoId, int startInSeconds)
    {
        return QueryUrl.Build($"{AppConsts.YouTubeWatchUrl}{videoId}", (AppConsts.YouTubeStartParameter, $"{startInSeconds}s"));
    }
}
