namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string PublicApiRoute = "api/v1";
    public const string PublicApiPath = "/api/v1";
    public const string PublicApiDocsPath = "/api/docs";
    public const string PublicApiDocumentName = "v1";
    public const string PublicApiDocumentRoute = "/api/{documentName}/openapi.json";
    public const string PublicApiDocumentPath = "/api/v1/openapi.json";
    public const string PublicApiTitle = "L4D2 PlayStats Hub API";
    public const string PublicApiPolicy = "PublicApi";
    public const int PublicApiCacheInSeconds = 60;
    public const string PublicApiRequestsPerMinuteSetting = "Hub:PublicApiRequestsPerMinute";
    public const int PublicApiRequestsPerMinute = 120;
    public const string PublicApiUnknownClient = "unknown";
    public const int PublicApiDefaultPageSize = 25;
    public const int PublicApiMaxPageSize = 100;
    public const string PublicApiJsonContentType = "application/json";
    public const string PublicApiProblemContentType = "application/problem+json";
    public const string PublicApiRankingTag = "Ranking";
    public const string PublicApiPlayersTag = "Players";
    public const string PublicApiPatentsTag = "Patents";
    public const string PublicApiRootPrefix = "";
    public const string PublicApiSeasonParameter = "season";
    public const string PublicApiYearParameter = "year";
    public const string PublicApiPeriodParameter = "period";
    public const string PublicApiPageParameter = "page";
    public const string PublicApiPageSizeParameter = "pageSize";
    public const string PublicApiOrderByParameter = "orderBy";
    public const string PublicApiAscendingParameter = "asc";
    public const string PublicApiCommunityIdParameter = "communityId";
    public const string PublicApiOtherCommunityIdParameter = "otherCommunityId";
    public const string PublicApiPeriodConflictMessage = "Use only one of season, year and period.";
    public const string PublicApiPeriodValueMessage = "The only value accepted by period is all-time.";
    public const string PublicApiPageMessage = "page must be 1 or more.";
    public const string PublicApiPageSizeMessage = "pageSize must be between 1 and 100.";
    public const string PublicApiOrderByMessage = "orderBy must be one of the statistics listed in the documentation.";
    public const string PublicApiCommunityIdMessage = "{0} must be a SteamID64, such as 76561198000000001.";
    public const string PublicApiSamePlayerMessage = "otherCommunityId must be a different player.";
    public const string PublicApiPeriodNotFoundMessage = "The season or the year does not exist or has not started yet.";
    public const string PublicApiPlayerNotFoundMessage = "The player is not ranked in the period.";
    public const string PublicApiPlayersNotFoundMessage = "Both players must be ranked in the period.";
    public const string PublicApiRateLimitMessage = "Too many requests. Wait for the number of seconds in the Retry-After header and try again.";
    public const string PublicApiTraceIdExtension = "traceId";
    public const char PublicApiLineBreak = '\n';
    public static readonly string[] PublicApiDocumentationFiles = ["L4D2PlayStats.Hub.Web.xml", "L4D2PlayStats.Hub.Core.xml"];
    public static readonly string[] PublicApiRedundantContentTypes = ["text/plain", "text/json", "application/*+json"];
}
