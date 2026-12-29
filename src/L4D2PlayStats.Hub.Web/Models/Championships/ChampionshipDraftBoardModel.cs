using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services;

namespace L4D2PlayStats.Hub.Web.Models.Championships;

public class ChampionshipDraftBoardModel
{
    private List<ChampionshipTeam>? _queue;

    public required ChampionshipPageModel Page { get; init; }
    public ChampionshipTeam? Team { get; init; }
    public required Page<long> Free { get; init; }
    public required Func<int, string> FreePageUrl { get; init; }
    public string? PickUrl { get; init; }

    public static ChampionshipDraftBoardModel Create(ChampionshipPageModel page, ChampionshipTeam? team, int freePage, Func<int, string> freePageUrl, string? pickUrl)
    {
        var free = ChampionshipDraftService.Free(page.Championship).OrderByDescending(id => page.Hours(id) ?? -1).ToList();

        return new ChampionshipDraftBoardModel
        {
            Page = page,
            Team = team,
            Free = Page<long>.Of(free, freePage, AppConsts.ChampionshipFreePageSize),
            FreePageUrl = freePageUrl,
            PickUrl = pickUrl
        };
    }

    public Championship Championship => Page.Championship;

    public List<ChampionshipTeam> Order => Championship.Teams.Where(team => team.DraftPosition != null).OrderBy(team => team.DraftPosition).ToList();

    public bool Ordered => Championship.Teams.Count > 0 && Order.Count == Championship.Teams.Count;

    public List<ChampionshipTeam> Queue => _queue ??= ChampionshipDraftService.Queue(Championship, AppConsts.ChampionshipDraftQueueSize);

    public ChampionshipTeam? OnTheClock => Queue.FirstOrDefault();

    public ChampionshipTeam? Next => Queue.Skip(1).FirstOrDefault();

    public bool Live => OnTheClock != null;

    public bool Complete => Ordered && OnTheClock == null;

    public bool Mine => Team != null && OnTheClock?.Id == Team.Id;

    public bool CanPick => Mine && PickUrl != null;

    public int PickNumber => Championship.DraftPicks.Count + 1;

    public int TotalPicks => ChampionshipDraftService.TotalPicks(Championship);

    public int Rounds => Order.Count == 0 ? 0 : DraftOrder.Round(Math.Max(0, TotalPicks - 1), Order.Count);

    public int Round(int pickNumber)
    {
        return DraftOrder.Round(pickNumber - 1, Order.Count);
    }

    public List<ChampionshipDraftPick> Picks => Championship.DraftPicks.OrderByDescending(pick => pick.Number).ToList();

    public int? PickOf(long communityId)
    {
        return Championship.DraftPicks.FirstOrDefault(pick => pick.CommunityId == communityId)?.Number;
    }

    public List<long> Members(ChampionshipTeam team)
    {
        return team.Members
            .OrderBy(member => member.CommunityId == team.CaptainCommunityId ? 0 : 1)
            .ThenBy(member => PickOf(member.CommunityId) ?? 0)
            .ThenBy(member => member.JoinedAtUtc)
            .Select(member => member.CommunityId)
            .ToList();
    }
}
