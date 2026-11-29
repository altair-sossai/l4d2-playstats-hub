namespace L4D2PlayStats.Hub.Web.Helpers;

public static class BanReportUrls
{
    public static string Page(string tab, int page)
    {
        var pageQuery = tab switch
        {
            AppConsts.BanReportsClosedTab => AppConsts.BanReportsClosedPageQuery,
            AppConsts.BanReportsMineTab => AppConsts.BanReportsMinePageQuery,
            _ => AppConsts.AdminPageQuery
        };

        return QueryUrl.Build(AppConsts.BanReportsUrl, (AppConsts.AdminTabQuery, tab == AppConsts.BanReportsOpenTab ? null : tab), (pageQuery, page));
    }

    public static string Details(int reportId)
    {
        return $"{AppConsts.BanReportsUrl}/{reportId}";
    }

    public static string Votes(int reportId, int page = 1)
    {
        return QueryUrl.Build(Details(reportId), (AppConsts.AdminTabQuery, AppConsts.BanReportsVotesTab), (AppConsts.AdminPageQuery, page));
    }

    public static string AdminPage(string? search, int page)
    {
        return QueryUrl.Build(AppConsts.BanReportsAdminUrl, (AppConsts.SearchQuery, search), (AppConsts.AdminPageQuery, page));
    }

    public static string Admin(int reportId, string action)
    {
        return $"{AppConsts.BanReportsAdminUrl}/{reportId}/{action}";
    }

    public static string Ask(long communityId)
    {
        return QueryUrl.Build(AppConsts.BanReportsUrl, (AppConsts.BanReportPlayerQuery, communityId));
    }
}
