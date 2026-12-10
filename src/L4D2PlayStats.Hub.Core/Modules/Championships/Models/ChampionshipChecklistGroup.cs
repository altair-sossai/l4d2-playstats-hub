using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// The steps of the team (no series) or of one series of the team, in the order they are done.
/// </summary>
public record ChampionshipChecklistGroup(ChampionshipSeries? Series, List<ChampionshipChecklistItem> Items)
{
    public int Done => Items.Count(item => item.State == ChampionshipChecklistState.Done);

    public int Counted => Items.Count(item => item.State is not (ChampionshipChecklistState.Optional or ChampionshipChecklistState.Upcoming));

    public bool OursPending => Items.Any(item => item.State == ChampionshipChecklistState.Ours);

    public bool TheirsPending => Items.Any(item => item.State == ChampionshipChecklistState.Theirs);
}
