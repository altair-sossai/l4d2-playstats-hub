namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string BanReportsUrl = "/bans/requests";
    public const string BanReportsAdminUrl = "/admin/bans/requests";
    public const string BanReportPlayersUrl = "/api/ban-requests/players";
    public const string BanReportCheckUrl = "/api/ban-requests/check";
    public const string BanReportClipsUrl = "/api/ban-requests/clips";
    public const string BanReportsListTab = "requests";
    public const string BanReportsSettingsTab = "settings";
    public const string BanReportsOpenTab = "open";
    public const string BanReportsClosedTab = "closed";
    public const string BanReportsMineTab = "mine";
    public const string BanReportsClosedPageQuery = "closedPage";
    public const string BanReportsMinePageQuery = "minePage";
    public const string BanReportPlayerQuery = "player";
    public const string BanReportClipQuery = "clip";
    public const string BanReportAskQuery = "ask";
    public const string BanReportsOpenPageQuery = "openPage";
    public const string BanReportRulesTempData = "BanReportRules";
    public const int BanReportsPageSize = 20;
    public const int BanReportClipsCount = 20;
    public const int BanReportExcerptLength = 160;
    public const int BanReportRefreshIntervalInSeconds = 60;
    public const string LinkPattern = @"https?://[^\s<>""']+";
    public static readonly char[] LinkTrailing = ['.', ',', ';', ':', '!', '?', ')', ']'];
}
