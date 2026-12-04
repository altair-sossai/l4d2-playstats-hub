using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Administrators;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;

namespace L4D2PlayStats.Hub.Web.Models.Administrators;

public class ServerAdministratorItem(Administrator administrator)
{
    public string CommunityId { get; } = administrator.CommunityId.ToString(CultureInfo.InvariantCulture);
    public string SteamId { get; } = SteamIds.SteamId(administrator.CommunityId);
    public string Name { get; } = administrator.Name ?? administrator.CommunityId.ToString(CultureInfo.InvariantCulture);
    public string Flags { get; } = administrator.ServerFlags ?? string.Empty;
    public int Immunity { get; } = administrator.ServerImmunity;
}
