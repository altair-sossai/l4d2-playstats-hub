namespace L4D2PlayStats.Hub.Web.Models.Live;

public class ServerListViewModel
{
    public IReadOnlyList<ServerCardViewModel> Servers { get; init; } = [];

    public ServerCardViewModel? OnlyServerWithPlayers
    {
        get
        {
            var playing = Servers.Where(server => server.AnyPlayerConnected).Take(2).ToList();

            return playing.Count == 1 ? playing[0] : null;
        }
    }

    public ServerCardViewModel? Main => Servers
        .OrderByDescending(server => server.Players)
        .ThenByDescending(server => server.Online)
        .FirstOrDefault();

    public string? PlayersBadge
    {
        get
        {
            var playing = Servers.Where(server => server.AnyPlayerConnected).ToList();

            return playing.Count switch
            {
                0 => null,
                1 => PlayersOf(playing[0]),
                _ => string.Join(" · ", playing.Select(server => server.Players))
            };
        }
    }

    public static string? PlayersOf(ServerCardViewModel server)
    {
        return server.AnyPlayerConnected ? $"{server.Players}/{server.MaxPlayers}" : null;
    }
}
