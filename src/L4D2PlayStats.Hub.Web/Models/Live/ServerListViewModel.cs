namespace L4D2PlayStats.Hub.Web.Models.Live;

public class ServerListViewModel
{
    public IReadOnlyList<ServerCardViewModel> Servers { get; init; } = [];

    public ServerCardViewModel? Busiest => Servers
        .Where(server => server.AnyPlayerConnected)
        .OrderByDescending(server => server.Players)
        .FirstOrDefault() ?? Servers.FirstOrDefault();

    public ServerCardViewModel? Main => Servers
        .OrderByDescending(server => server.Players)
        .ThenByDescending(server => server.Online)
        .FirstOrDefault();

    public string? PlayersBadge
    {
        get
        {
            var playing = Servers.Select(PlayersOf).OfType<string>().ToList();

            return playing.Count == 0 ? null : string.Join(" · ", playing);
        }
    }

    public static string? PlayersOf(ServerCardViewModel server)
    {
        return server.AnyPlayerConnected ? $"{server.Players}/{server.MaxPlayers}" : null;
    }
}
