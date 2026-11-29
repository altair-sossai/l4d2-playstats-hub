namespace L4D2PlayStats.Hub.Web.Helpers;

public static class CommunityAdminUrls
{
    private static readonly string[] Tabs = [AppConsts.CommunitySettingsTab, AppConsts.CommunityVotersTab, AppConsts.PauseTab, AppConsts.CommunityMaintenanceTab];

    public static string Tab(string? tab, int page)
    {
        if (tab != null && Tabs.Contains(tab, StringComparer.OrdinalIgnoreCase))
            return tab.ToLowerInvariant();

        return page > 1 ? AppConsts.CommunityVotersTab : AppConsts.CommunitySettingsTab;
    }

    public static string Of(string tab)
    {
        return QueryUrl.Build(AppConsts.AdminCommunityUrl, (AppConsts.AdminTabQuery, tab));
    }

    public static string Voters(int page)
    {
        return QueryUrl.Build(AppConsts.AdminCommunityUrl, (AppConsts.AdminTabQuery, AppConsts.CommunityVotersTab), (AppConsts.AdminPageQuery, page));
    }
}
