using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class BanUrls
{
    public static string Admin(string? search, string tab, int page, BanScopes scope = BanScopes.None)
    {
        var pageQuery = tab switch
        {
            AppConsts.BansEndedTab => AppConsts.BansEndedPageQuery,
            AppConsts.BansAlertsTab => AppConsts.BansAlertsPageQuery,
            _ => AppConsts.AdminPageQuery
        };

        return QueryUrl.Build(AppConsts.BansAdminUrl, (AppConsts.SearchQuery, search), (AppConsts.BansScopeQuery, Scope(scope)), (AppConsts.AdminTabQuery, tab == AppConsts.BansActiveTab ? null : tab), (pageQuery, page));
    }

    public static string Add(long communityId, BanScopes scope)
    {
        return QueryUrl.Build(AppConsts.BansAdminUrl, (AppConsts.BansAddQuery, communityId), (AppConsts.BansScopeQuery, Scope(scope)));
    }

    public static string Page(int banId)
    {
        return $"{AppConsts.BansUrl}/{banId}";
    }

    public static string Public(string? search, int page)
    {
        return QueryUrl.Build(AppConsts.BansUrl, (AppConsts.SearchQuery, search), (AppConsts.AdminPageQuery, page));
    }

    private static string? Scope(BanScopes scope)
    {
        return scope == BanScopes.None ? null : scope.ToString();
    }
}
