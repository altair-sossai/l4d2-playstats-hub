namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string BanReportsUrl = "/bans/requests";
    public const string BanReportsAdminUrl = "/admin/bans/requests";
    public const string BanReportPlayersUrl = "/api/ban-requests/players";
    public const string BanReportCheckUrl = "/api/ban-requests/check";
    public const string BanReportsListTab = "requests";
    public const string BanReportsSettingsTab = "settings";
    public const string BanReportsRequestTab = "request";
    public const string BanReportsVotesTab = "votes";
    public const string BanReportsOpenTab = "open";
    public const string BanReportsClosedTab = "closed";
    public const string BanReportsMineTab = "mine";
    public const string BanReportsClosedPageQuery = "closedPage";
    public const string BanReportsMinePageQuery = "minePage";
    public const string BanReportPlayerQuery = "player";
    public const string BanReportTabsItem = "BanReportTabs";
    public const int BanReportsPageSize = 20;
    public const int BanReportVotesPageSize = 25;
    public const int BanReportExcerptLength = 160;
    public const int BanReportRefreshIntervalInSeconds = 60;
    public const string LinkPattern = @"https?://[^\s<>""']+";
    public static readonly char[] LinkTrailing = ['.', ',', ';', ':', '!', '?', ')', ']'];
}
