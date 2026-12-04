namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string AdministratorsApiRoute = "api/server-administrators";
    public const string AdministratorsAccessQuery = "access";
    public const string AdministratorsImportedTempData = "AdministratorsImported";
    public const string AdministratorsInvalidTempData = "AdministratorsInvalid";
    public const int AdministratorsInvalidShown = 20;
    public const int AdministratorsInvalidLineMaxLength = 120;
    public const string AdministratorNoAccessMessage = "Choose the site, the game servers or both. To take every access away, remove the administrator.";
    public const string AdministratorInvalidFlagsMessage = "Choose at least one flag for the game servers, and an immunity from 0 to 100.";
    public const string AdministratorOwnSiteAccessMessage = "You cannot take your own access to the site away.";
}
