using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;

public interface IChampionshipProgressService
{
    void Apply(Championship championship, ChampionshipSeries series, IReadOnlyList<ChampionshipCampaignOption> campaigns);
    int? DrawVeto(Championship championship, ChampionshipStage stage, ChampionshipSeries series, bool teamA, IReadOnlyList<ChampionshipCampaignOption> campaigns);
    int? DrawPick(Championship championship, ChampionshipStage stage, ChampionshipSeries series, ChampionshipGame game, IReadOnlyList<ChampionshipCampaignOption> campaigns);
    void DrawCampaign(Championship championship, ChampionshipStage stage, ChampionshipSeries series, ChampionshipGame game, IReadOnlyList<ChampionshipCampaignOption> campaigns);
}
