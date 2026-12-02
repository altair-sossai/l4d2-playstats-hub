using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Seasons;
using L4D2PlayStats.Hub.Web.Helpers;

namespace L4D2PlayStats.Hub.Web.Models.Players;

public class PlayerPeriodModel(RankingPeriodSelection selection)
{
    public RankingPeriodSelection Selection { get; } = selection;
    public Season? Season => Selection.Season;
    public int? Year => Selection.Year;
    public bool AllTime => Selection.AllTime;
    public Season CurrentSeason => Selection.CurrentSeason;
    public IReadOnlyList<PlayerPeriodOption> Options { get; } = [.. selection.Options.Select(option => new PlayerPeriodOption(option, OptionQuery(option, selection.CurrentSeason)))];
    public bool IsCurrent => Selection.IsCurrent;
    public bool HasChoices => Options.Count > 1;

    public string? Query
    {
        get
        {
            if (AllTime)
                return PlayerUrls.AllTimeQuery();

            if (Year != null)
                return PlayerUrls.YearQuery(Year.Value);

            return Season == null || IsCurrent ? null : PlayerUrls.SeasonQuery(Season.Id);
        }
    }

    private static string? OptionQuery(RankingPeriodOption option, Season current)
    {
        return option.Kind switch
        {
            RankingPeriodKind.AllTime => PlayerUrls.AllTimeQuery(),
            RankingPeriodKind.Year => PlayerUrls.YearQuery(option.Year!.Value),
            _ => option.Season!.Id == current.Id ? null : PlayerUrls.SeasonQuery(option.Season.Id)
        };
    }
}
