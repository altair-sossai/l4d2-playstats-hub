using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipResults
{
    public static ChampionshipSummaryResult Summary(ChampionshipSummary summary)
    {
        return new ChampionshipSummaryResult
        {
            Id = summary.Id,
            Slug = summary.Slug,
            Name = summary.Name,
            Description = ResultTexts.OrNull(summary.Description),
            Status = summary.Status,
            StartsOn = ResultDates.Day(summary.StartsOn),
            EndsOn = ResultDates.Day(summary.EndsOn),
            TeamCount = summary.Teams,
            ParticipantCount = summary.Participants,
            Champion = summary is { ChampionTeamId: not null, Champion: not null }
                ? new ChampionshipTeamReferenceResult { Id = summary.ChampionTeamId.Value, Name = summary.Champion, FlagUrl = summary.ChampionFlag == null ? null : ChampionshipLinks.Flag(summary.ChampionTeamId.Value, summary.ChampionFlag) }
                : null,
            BannerUrl = ChampionshipLinks.Image(summary.Id, summary.BannerImage),
            LogoUrl = ChampionshipLinks.Image(summary.Id, summary.LogoImage),
            Url = ChampionshipLinks.Page(summary.Slug)
        };
    }
}
