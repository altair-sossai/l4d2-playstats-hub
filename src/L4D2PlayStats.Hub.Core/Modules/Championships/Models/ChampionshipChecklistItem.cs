using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// One step of the checklist of a captain. <paramref name="TeamId"/> is the team that acts on the step, <paramref name="Task"/> is set when that is the team of the captain.
/// </summary>
public record ChampionshipChecklistItem(
    ChampionshipChecklistStep Step,
    ChampionshipChecklistState State,
    ChampionshipCaptainTask? Task = null,
    int? TeamId = null,
    int? GameNumber = null,
    int? CampaignId = null,
    DateTime? DateUtc = null);
