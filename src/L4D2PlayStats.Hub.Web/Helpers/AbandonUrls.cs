namespace L4D2PlayStats.Hub.Web.Helpers;

public static class AbandonUrls
{
    public static string Admin(string? search, int page)
    {
        return QueryUrl.Build(AppConsts.AbandonsAdminUrl, (AppConsts.SearchQuery, search), (AppConsts.AdminTabQuery, AppConsts.AbandonsListTab), (AppConsts.AdminPageQuery, page));
    }
}
