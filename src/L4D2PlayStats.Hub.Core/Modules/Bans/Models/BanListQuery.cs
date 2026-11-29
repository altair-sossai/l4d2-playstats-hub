using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Models;

public record BanListQuery(PlayerSearch Search, BanListFilter Filter, BanScopes Scopes = BanScopes.None);
