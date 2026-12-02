using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Web.Models.Live;

namespace L4D2PlayStats.Hub.Web.Models.AntiCheat;

public class AntiCheatLiveServerResult(ServerCardViewModel card)
{
    public string PublicId { get; } = card.Server.PublicId;
    public string Name { get; } = card.Name;
    public string? Address { get; } = card.ServerIp;
    public string? Description { get; } = card.Description;
    public bool Online { get; } = card.Online;
    public string? Map { get; } = card.Map;
    public int MaxPlayers { get; } = card.MaxPlayers;
    public bool InReadyUp { get; } = card.Snapshot.Round?.IsInReady ?? true;
    public List<AntiCheatLivePlayerResult> Survivors { get; } = Players(card.Snapshot.Survivors);
    public List<AntiCheatLivePlayerResult> Infected { get; } = Players(card.Snapshot.Infecteds);
    public List<AntiCheatLivePlayerResult> Spectators { get; } = Players(card.Snapshot.Spectators);

    private static List<AntiCheatLivePlayerResult> Players(IEnumerable<LivePlayer> players)
    {
        return [.. players.Where(player => !player.IsBot).Select(player => new AntiCheatLivePlayerResult(player))];
    }
}
