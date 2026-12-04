namespace L4D2PlayStats.Hub.Web.Helpers;

public static class PunishmentUrls
{
    public static string Admin(string? search, string tab = AppConsts.PunishmentsActiveTab, int page = 1)
    {
        var pageQuery = tab == AppConsts.PunishmentsRemovedTab ? AppConsts.PunishmentsRemovedPageQuery : AppConsts.AdminPageQuery;

        return QueryUrl.Build(AppConsts.PunishmentsAdminUrl, (AppConsts.SearchQuery, search), (AppConsts.AdminTabQuery, tab == AppConsts.PunishmentsActiveTab ? null : tab), (pageQuery, page > 1 ? page : null));
    }

    public static string Add(long communityId)
    {
        return QueryUrl.Build(AppConsts.PunishmentsAdminUrl, (AppConsts.PunishmentsAddQuery, communityId));
    }

    public static string Player(long communityId)
    {
        return $"{PlayerUrls.Details(communityId)}#{AppConsts.PunishmentsTabAnchor}";
    }
}
