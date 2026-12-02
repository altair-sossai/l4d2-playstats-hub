using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipCampaignLists
{
    public static List<ChampionshipCampaignOption> Allowed(Championship championship, IEnumerable<ChampionshipCampaignOption> campaigns)
    {
        return CampaignRules.Allowed(championship, campaigns).OrderBy(campaign => campaign.Name).ToList();
    }

    public static List<ChampionshipCampaignOption> Playable(Championship championship, IEnumerable<ChampionshipCampaignOption> campaigns)
    {
        var allowed = Allowed(championship, campaigns);

        return championship.Stages.Count == 0 ? allowed : ChampionshipStages.Ordered(championship).SelectMany(stage => CampaignRules.Eligible(stage, allowed)).DistinctBy(campaign => campaign.Id).OrderBy(campaign => campaign.Name).ToList();
    }
}
