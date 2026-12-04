using L4D2PlayStats.Hub.Core.Modules.Administrators.Enums;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class AdministratorUrls
{
    public static string Admin(AdministratorListFilter access, int page)
    {
        return QueryUrl.Build(AppConsts.AdminAdministratorsUrl, (AppConsts.AdministratorsAccessQuery, access == AdministratorListFilter.All ? null : access.ToString().ToLowerInvariant()), (AppConsts.AdminPageQuery, page));
    }
}
