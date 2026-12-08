using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Queue.Models;

namespace L4D2PlayStats.Hub.Web.Models.Queue;

public class QueueServerResult(QueueState state)
{
    public IReadOnlyList<QueueServerPlayer> Players { get; } = state.Players.Select(p => new QueueServerPlayer(Text(p.CommunityId), p.ExpiresIn)).ToList();
    public IReadOnlyList<string> TeamA { get; } = state.TeamA.Select(Text).ToList();
    public IReadOnlyList<string> TeamB { get; } = state.TeamB.Select(Text).ToList();
    public int WinningTeam { get; } = state.WinningTeam is { } team ? (int)team : AppConsts.QueueNoWinner;

    private static string Text(long communityId)
    {
        return communityId.ToString(CultureInfo.InvariantCulture);
    }
}
