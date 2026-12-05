namespace L4D2PlayStats.Hub.Web.Helpers;

public static class StreamChannelUrls
{
    public static string Requests(string? search, int page)
    {
        return QueryUrl.Build(AppConsts.StreamChannelsAdminUrl, (AppConsts.SearchQuery, search), (AppConsts.AdminTabQuery, AppConsts.StreamChannelsRequestsTab), (AppConsts.StreamChannelsRequestsPageParameter, page));
    }

    public static string Channels(string? search, int page)
    {
        return QueryUrl.Build(AppConsts.StreamChannelsAdminUrl, (AppConsts.SearchQuery, search), (AppConsts.AdminTabQuery, AppConsts.StreamChannelsListTab), (AppConsts.AdminPageQuery, page));
    }
}
