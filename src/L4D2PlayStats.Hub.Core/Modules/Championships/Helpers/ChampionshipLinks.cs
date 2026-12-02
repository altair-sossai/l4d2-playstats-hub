using System.Globalization;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipLinks
{
    public static string Page(string slug)
    {
        return $"{AppConsts.ChampionshipsPath}/{slug}";
    }

    public static string Series(string slug, int seriesId)
    {
        return $"{Page(slug)}/{AppConsts.ChampionshipSeriesSegment}/{seriesId.ToString(CultureInfo.InvariantCulture)}";
    }

    public static string? Image(int championshipId, string? file)
    {
        return string.IsNullOrEmpty(file) ? null : $"{AppConsts.ChampionshipImagesPath}/{championshipId.ToString(CultureInfo.InvariantCulture)}/{file}";
    }

    public static string Flag(int teamId, string? flag)
    {
        return $"{AppConsts.ChampionshipFlagsPath}/{teamId.ToString(CultureInfo.InvariantCulture)}{AppConsts.ChampionshipFlagVersionQuery}{Version(flag)}";
    }

    public static string PendingFlag(int teamId, string? pendingFlag)
    {
        return $"{AppConsts.ChampionshipFlagsPath}/{teamId.ToString(CultureInfo.InvariantCulture)}/{AppConsts.ChampionshipPendingFlagSegment}{AppConsts.ChampionshipFlagVersionQuery}{Version(pendingFlag)}";
    }

    public static string? FlagOf(ChampionshipTeam? team)
    {
        return team?.Flag == null ? null : Flag(team.Id, team.Flag);
    }

    public static string Version(string? file)
    {
        var name = file == null ? AppConsts.ChampionshipNoFlagVersion : Path.GetFileNameWithoutExtension(file);

        return name.Length > AppConsts.ChampionshipFlagVersionLength ? name[^AppConsts.ChampionshipFlagVersionLength..] : name;
    }
}
