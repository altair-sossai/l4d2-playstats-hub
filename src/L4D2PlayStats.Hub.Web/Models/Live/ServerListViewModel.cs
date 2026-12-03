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
}
