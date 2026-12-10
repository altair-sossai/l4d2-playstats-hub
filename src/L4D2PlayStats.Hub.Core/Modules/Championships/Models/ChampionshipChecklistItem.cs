using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

public record ChampionshipChecklistItem(
    ChampionshipChecklistStep Step,
    ChampionshipChecklistState State,
    ChampionshipCaptainTask? Task = null,
    int? TeamId = null,
    int? GameNumber = null,
    int? CampaignId = null,
    DateTime? DateUtc = null);
