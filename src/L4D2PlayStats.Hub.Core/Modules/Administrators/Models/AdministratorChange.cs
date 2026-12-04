namespace L4D2PlayStats.Hub.Core.Modules.Administrators.Models;

public record AdministratorChange(long CommunityId, string? Name, bool SiteAccess, string? ServerFlags, int ServerImmunity);
