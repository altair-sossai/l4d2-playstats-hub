using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Helpers;

public static class BanLists
{
    public static BanListQuery Public(string? search)
    {
        return new BanListQuery(PlayerSearch.Of(search), BanListFilter.Active, BanScopes.Servers);
    }
}
