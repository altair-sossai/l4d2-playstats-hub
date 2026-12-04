using L4D2PlayStats.Hub.Core.Modules.Administrators.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Administrators.Extensions;

public static class AdministratorQueryExtensions
{
    public static IQueryable<Administrator> Filter(this IQueryable<Administrator> query, AdministratorListFilter filter)
    {
        return filter switch
        {
            AdministratorListFilter.Site => query.Where(administrator => administrator.SiteAccess),
            AdministratorListFilter.Servers => query.Where(administrator => administrator.ServerFlags != null),
            _ => query
        };
    }
}
