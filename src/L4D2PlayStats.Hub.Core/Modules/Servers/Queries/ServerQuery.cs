using L4D2PlayStats.Hub.Core.Modules.Campaigns.Models;
using L4D2PlayStats.Hub.Core.Modules.Campaigns.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Servers.Queries;

public class ServerQuery(IGameServerService gameServerService, IGameServerPresence presence, ILiveDataService liveDataService, ICampaignService campaignService) : IServerQuery
{
    public async Task<IReadOnlyList<ServerResult>> ListAsync(CancellationToken cancellationToken = default)
    {
        var catalog = await campaignService.GetCatalogAsync(cancellationToken);
        var servers = await gameServerService.ListEnabledAsync(cancellationToken);

        return [.. servers.Select(server => Summary(server, liveDataService.Snapshot(server), catalog))];
    }

    public async Task<ServerLiveResult?> LiveAsync(string publicId, CancellationToken cancellationToken = default)
    {
        var server = await gameServerService.FindEnabledAsync(publicId, cancellationToken);
        if (server == null)
            return null;

        var catalog = await campaignService.GetCatalogAsync(cancellationToken);
        var snapshot = liveDataService.Snapshot(server);

        return new ServerLiveResult
        {
            Server = Summary(server, snapshot, catalog),
            Round = snapshot.Round == null ? null : LiveResults.Round(snapshot.Round),
            Scoreboard = snapshot.Scoreboard == null ? null : LiveResults.Scoreboard(snapshot.Scoreboard),
            Survivors = [.. snapshot.Survivors.Select(LiveResults.Survivor)],
            Infected = [.. snapshot.Infecteds.Select(LiveResults.Infected)],
            Spectators = [.. snapshot.Spectators.Select(LiveResults.Player)],
            Broadcast = server.BroadcastDelayInSeconds == null
                ? null
                : new ServerBroadcastResult
                {
                    DelayInSeconds = server.BroadcastDelayInSeconds.Value
                }
        };
    }

    public async Task<IReadOnlyList<LiveFeedItemResult>?> FeedAsync(string publicId, long after, CancellationToken cancellationToken = default)
    {
        var server = await gameServerService.FindEnabledAsync(publicId, cancellationToken);
        if (server == null)
            return null;

        return [.. liveDataService.FeedAfter(server, after).Select(LiveResults.FeedItem)];
    }

    private ServerResult Summary(GameServer server, LiveSnapshot snapshot, CampaignCatalog catalog)
    {
        var status = presence.GetStatus(server);
        var map = status.Signal?.Map;

        return new ServerResult
        {
            PublicId = server.PublicId,
            Name = LiveServerFacts.Name(server, status),
            Description = server.Description,
            Address = server.Address,
            AlternativeAddress = server.AlternativeAddress,
            ConnectUrl = LiveServerFacts.ConnectUrl(server),
            State = status.State,
            Map = map,
            Campaign = LiveServerFacts.Campaign(catalog, map),
            Configuration = snapshot.Configuration?.Name,
            TeamSize = snapshot.Configuration?.TeamSize,
            MaxPlayers = LiveServerFacts.MaxPlayers(status, snapshot),
            SurvivorScore = snapshot.Scoreboard?.SurvivorScore,
            InfectedScore = snapshot.Scoreboard?.InfectedScore,
            Players = snapshot.PlayerCount
        };
    }
}
