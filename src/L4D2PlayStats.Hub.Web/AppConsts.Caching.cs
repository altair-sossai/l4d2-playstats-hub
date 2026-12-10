namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string PageCachePolicy = "Pages";
    public const string ServerSummaryCachePolicy = "ServerSummary";
    public const int ServerSummaryCacheInSeconds = 3;
    public const string PageCacheTag = "pages";
    public const string CommunityCacheTag = "community";
    public const string ContentCacheTag = "content";
    public const string ContentCacheKey = "content";
    public const int PageCacheInSeconds = 60;
    public const string PageCacheAllQueryKeys = "*";
    public const string PageCacheCultureKey = "culture";
    public const string PageCacheThemeKey = "theme";
    public const string PageCacheInGameKey = "ingame";
    public const string PageCacheDataKey = "data";
    public const string PageCacheDraftKey = "draft";
    public const string PageCacheDraftSeparator = ",";
    public const string PageCacheNextGameKey = "next-game";
    public const string PageCacheNextGameWaiting = "waiting";
    public const string PageCacheNextGameSoon = "soon";
    public const string PageCacheNextGameLive = "live";
    public static readonly string[] PageCacheRefusedCacheControls = ["no-store", "no-cache", "private"];
    public const string StaticFileVersionParameter = "v";
    public const string VersionedStaticFileCacheControl = "public, max-age=31536000, immutable";
    public const string UnversionedCodeCacheControl = "no-cache";
    public const string UnversionedStaticFileCacheControl = "public, max-age=3600";
    public const string SecretPageCacheControl = "no-cache, no-store";
    public static readonly string[] CodeExtensions = [".css", ".js"];
}
