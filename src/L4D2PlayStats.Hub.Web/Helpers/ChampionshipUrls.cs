using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Web.Models.Championships;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class ChampionshipUrls
{
    public static string Page(string slug)
    {
        return ChampionshipLinks.Page(slug);
    }

    public static bool IsWithin(string path, string slug)
    {
        var page = Page(slug);
        var trimmed = path.TrimEnd('/');

        return string.Equals(trimmed, page, StringComparison.OrdinalIgnoreCase) || trimmed.StartsWith(page + "/", StringComparison.OrdinalIgnoreCase);
    }

    public static string Series(string slug, int seriesId)
    {
        return ChampionshipLinks.Series(slug, seriesId);
    }

    public static string Captain(string slug)
    {
        return $"{Page(slug)}/{AppConsts.ChampionshipCaptainPath}";
    }

    public static string Draft(string slug)
    {
        return $"{Page(slug)}/{AppConsts.ChampionshipDraftTab}";
    }

    public static string Statistics(string slug, ChampionshipStatisticsView view)
    {
        return QueryUrl.Build($"{Page(slug)}/{AppConsts.ChampionshipStatisticsTab}",
            (AppConsts.ChampionshipStatisticsStatisticQuery, view.Statistic?.ToString()),
            (AppConsts.ChampionshipStatisticsSideQuery, view.Infected ? AppConsts.ChampionshipStatisticsInfectedSide : null),
            (AppConsts.ChampionshipStatisticsPerGameQuery, view.PerGame ? "true" : null),
            (AppConsts.ChampionshipStatisticsSortQuery, view.Sort),
            (AppConsts.ChampionshipStatisticsAscQuery, view.Asc ? "true" : null));
    }

    public static string DraftBoard(string slug)
    {
        return $"{Page(slug)}/{AppConsts.ChampionshipDraftBoardPath}";
    }

    public static string CaptainDraftBoard(string slug)
    {
        return $"{Captain(slug)}/{AppConsts.ChampionshipDraftBoardPath}";
    }

    public static string Admin(int championshipId)
    {
        return $"{AppConsts.AdminChampionshipsUrl}/{championshipId.ToString(CultureInfo.InvariantCulture)}";
    }

    public static string AdminSeries(int championshipId, int seriesId)
    {
        return $"{Admin(championshipId)}/series/{seriesId.ToString(CultureInfo.InvariantCulture)}";
    }

    public static string? Image(int championshipId, string? file)
    {
        return ChampionshipLinks.Image(championshipId, file);
    }

    public static string Flag(ChampionshipTeam team)
    {
        return Flag(team.Id, team.Flag);
    }

    public static string Flag(int teamId, string? flag)
    {
        return ChampionshipLinks.Flag(teamId, flag);
    }

    public static string PendingFlag(ChampionshipTeam team)
    {
        return ChampionshipLinks.PendingFlag(team.Id, team.PendingFlag);
    }
}
