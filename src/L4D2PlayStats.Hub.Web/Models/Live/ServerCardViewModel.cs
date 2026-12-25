using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Streams.Models;

namespace L4D2PlayStats.Hub.Web.Models.Live;

public class ServerCardViewModel
{
    public GameServer Server { get; init; } = null!;
    public GameServerStatus Status { get; init; } = null!;
    public LiveSnapshot Snapshot { get; init; } = null!;
    public string? Campaign { get; init; }
    public required string CampaignImage { get; init; }
    public bool AntiCheatPage { get; init; }
    public bool Online => Status.State == GameServerConnectionState.Online;
    public string? Map => Status.Signal?.Map;
    public string Name => LiveServerFacts.Name(Server, Status);
    public string? ServerIp => Server.Address;
    public string? ServerDns => Server.AlternativeAddress;
    public string? Description => Server.Description;
    public int Players => Snapshot.PlayerCount;
    public int MaxPlayers => LiveServerFacts.MaxPlayers(Status, Snapshot);
    public bool AnyPlayerConnected => Snapshot.AnyPlayerConnected;
    public string? ConnectUrl => LiveServerFacts.ConnectUrl(Server);
    public string? BroadcastVideoId => Status.BroadcastVideoId;
    public IReadOnlyDictionary<long, List<StreamChannelLink>> Channels { get; init; } = new Dictionary<long, List<StreamChannelLink>>();

    public IReadOnlyList<LivePlayer> Streamers => Snapshot.Survivors.Cast<LivePlayer>().Concat(Snapshot.Infecteds).Concat(Snapshot.Spectators)
        .Where(player => ChannelsOf(player).Count > 0)
        .DistinctBy(player => player.Id)
        .ToList();

    public IReadOnlyList<StreamChannelLink> ChannelsOf(LivePlayer player)
    {
        return player.Id is { } id && Channels.TryGetValue(id, out var channels) ? channels : [];
    }
}
