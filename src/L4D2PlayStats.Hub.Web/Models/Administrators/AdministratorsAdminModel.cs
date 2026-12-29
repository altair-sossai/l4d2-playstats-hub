using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Administrators;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Enums;

namespace L4D2PlayStats.Hub.Web.Models.Administrators;

public class AdministratorsAdminModel
{
    public Page<Administrator> Administrators { get; init; } = null!;
    public AdministratorListFilter Access { get; init; }
    public long? Current { get; init; }
    public bool ServersEnabled { get; init; }
    public string ReturnUrl { get; init; } = AppConsts.AdminAdministratorsUrl;
    public TimeZoneInfo TimeZone { get; init; } = TimeZoneInfo.Utc;
}
