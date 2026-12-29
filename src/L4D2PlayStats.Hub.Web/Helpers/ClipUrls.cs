namespace L4D2PlayStats.Hub.Web.Helpers;

public static class ClipUrls
{
    public static string Page(int clipId)
    {
        return $"{AppConsts.ClipsUrl}/{clipId}";
    }

    public static string Player(long communityId)
    {
        return QueryUrl.Build(AppConsts.ClipsUrl, (AppConsts.SearchQuery, communityId));
    }

    public static string List(string? search, int page)
    {
        return QueryUrl.Build(AppConsts.ClipsUrl, (AppConsts.SearchQuery, search), (AppConsts.AdminPageQuery, page));
    }

    public static string Mine(int page)
    {
        return AdminListUrls.Page(AppConsts.ClipsMineUrl, page);
    }

    public static string Admin(string? search, int page)
    {
        return QueryUrl.Build(AppConsts.ClipsAdminUrl, (AppConsts.SearchQuery, search), (AppConsts.AdminTabQuery, AppConsts.ClipsListTab), (AppConsts.AdminPageQuery, page));
    }
}
