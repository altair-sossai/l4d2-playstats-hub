using System.Globalization;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Modules.Administrators;

namespace L4D2PlayStats.Hub.Web.Models.Administrators;

public class ServerAdministratorsResult
{
    public ServerAdministratorsResult(IEnumerable<Administrator> administrators)
    {
        Administrators = [.. administrators.Select(administrator => new ServerAdministratorItem(administrator))];
        Version = SecretGenerator.Hash(string.Join('\n', Administrators.Select(item => string.Create(CultureInfo.InvariantCulture, $"{item.CommunityId}:{item.Flags}:{item.Immunity}:{item.Name}"))));
    }

    public string Version { get; }
    public IReadOnlyList<ServerAdministratorItem> Administrators { get; }
}
