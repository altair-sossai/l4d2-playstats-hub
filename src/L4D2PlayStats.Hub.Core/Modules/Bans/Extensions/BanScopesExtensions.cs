using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;

public static class BanScopesExtensions
{
    private static readonly Dictionary<BanScopes, HubModule?> Modules = new()
    {
        [BanScopes.Servers] = HubModule.Bans,
        [BanScopes.SiteChat] = HubModule.SiteChat,
        [BanScopes.CommunityVotes] = HubModule.CommunityRanking,
        [BanScopes.BanRequests] = HubModule.BanRequests,
        [BanScopes.BanVotes] = HubModule.BanRequests,
        [BanScopes.NameRequests] = null,
        [BanScopes.SkinPurchases] = HubModule.SkinShop,
        [BanScopes.Championships] = HubModule.Championships,
        [BanScopes.StreamChannels] = HubModule.StreamChannels
    };

    public static IEnumerable<BanScopes> Each(this BanScopes scopes)
    {
        return Modules.Keys.Where(scope => scopes.HasFlag(scope));
    }

    public static BanScopes AvailableBanScopes(this ModuleSettings modules)
    {
        return Modules.Where(pair => pair.Value == null || modules.IsEnabled(pair.Value.Value)).Select(pair => pair.Key).Join();
    }

    public static BanScopes Join(this IEnumerable<BanScopes> scopes)
    {
        return scopes.Aggregate(BanScopes.None, (joined, scope) => joined | scope);
    }
}
