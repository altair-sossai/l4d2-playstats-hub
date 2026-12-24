using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Servers;

namespace L4D2PlayStats.Hub.Web.Models.Servers;

public class BroadcastAccountsResult(GameServer server)
{
    public IReadOnlyList<string> Accounts { get; } = server.BroadcastCommunityId == null ? [] : [server.BroadcastCommunityId.Value.ToString(CultureInfo.InvariantCulture)];
}
