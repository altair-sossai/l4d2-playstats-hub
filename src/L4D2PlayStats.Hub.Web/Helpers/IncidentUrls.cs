namespace L4D2PlayStats.Hub.Web.Helpers;

public static class IncidentUrls
{
    public static string Admin(string tab, string? search, int page)
    {
        return QueryUrl.Build(AppConsts.IncidentsAdminUrl, (AppConsts.SearchQuery, search), (AppConsts.AdminTabQuery, tab), (AppConsts.AdminPageQuery, page));
    }

    public static string Page(int incidentId)
    {
        return $"{AppConsts.IncidentsAdminUrl}/{incidentId}";
    }
}
