using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Helpers;

namespace L4D2PlayStats.Hub.Web.Helpers;

public sealed record ChampionshipStatisticColumn(string Key, string Title, bool Infected, Func<MatchPlayerStatistics, int> Value, bool Highlight = true)
{
    public decimal Of(ChampionshipPlayerStatistics row, bool perGame)
    {
        var total = Value(row.Totals);

        return perGame ? row.Games == 0 ? 0 : (decimal)total / row.Games : total;
    }

    public string Format(ChampionshipPlayerStatistics row, bool perGame)
    {
        return Of(row, perGame).ToString(perGame ? "N1" : "N0", CultureInfo.CurrentCulture);
    }
}

public sealed record ChampionshipHighlight(ChampionshipStatisticColumn Column, IReadOnlyList<ChampionshipPlayerStatistics> Leaders);

public static class ChampionshipStatisticColumns
{
    public const string GamesKey = "games";

    public static readonly IReadOnlyList<PlayerResultProperty> Statistics = [.. Enum.GetValues<PlayerResultProperty>().Where(property => property != PlayerResultProperty.Experience)];

    public static decimal Value(ChampionshipPlayerStatistics row, PlayerResultProperty property)
    {
        return property switch
        {
            PlayerResultProperty.Games => row.Games,
            PlayerResultProperty.Wins => row.Wins,
            PlayerResultProperty.Loss => row.Losses,
            PlayerResultProperty.WinRate => row.Games == 0 ? 0 : row.Wins / (decimal)row.Games,
            PlayerResultProperty.RageQuit => row.RageQuits,
            _ => PlayerSorting.Value(row.Totals, property)
        };
    }

    public static decimal? PerGame(ChampionshipPlayerStatistics row, PlayerResultProperty property)
    {
        return PlayerProperties.HasPerGame(property) && row.Games > 0 ? Value(row, property) / row.Games : null;
    }

    public static List<ChampionshipPlayerStatistics> Sort(IEnumerable<ChampionshipPlayerStatistics> rows, PlayerResultProperty property, bool asc)
    {
        var sorted = asc ? rows.OrderBy(row => Value(row, property)) : rows.OrderByDescending(row => Value(row, property));

        return sorted.ThenBy(row => row.Games).ThenBy(row => row.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public static readonly IReadOnlyList<ChampionshipStatisticColumn> All =
    [
        new("mvp-si", "MVP SI", false, totals => totals.MvpSiDamage),
        new("mvp-ci", "MVP CI", false, totals => totals.MvpCommon),
        new("si-damage", "SI damage", false, totals => totals.SiDamage),
        new("si-killed", "SI killed", false, totals => totals.SiKilled),
        new("commons", "Commons", false, totals => totals.Common),
        new("skeets", "Skeets", false, totals => totals.Skeets),
        new("levels", "Levels", false, totals => totals.Levels),
        new("crowns", "Crowns", false, totals => totals.Crowns),
        new("tank-damage", "Tank damage", false, totals => totals.TankDamage),
        new("deaths", "Deaths", false, totals => totals.Died, false),
        new("infected-damage", "Damage as infected", true, totals => totals.DmgTotal),
        new("damage-as-tank", "Damage as Tank", true, totals => totals.DmgTank),
        new("pounce-damage", "Hunter pounce damage", true, totals => totals.HunterDpDmg),
        new("tank-wipes", "Tank wipes", true, totals => totals.TankWipes)
    ];

    public static IEnumerable<ChampionshipStatisticColumn> Side(bool infected)
    {
        return All.Where(column => column.Infected == infected);
    }

    public static ChampionshipStatisticColumn? Find(string? key)
    {
        return All.FirstOrDefault(column => column.Key == key);
    }

    public static List<ChampionshipPlayerStatistics> Sort(IEnumerable<ChampionshipPlayerStatistics> rows, string? key, bool asc, bool perGame)
    {
        var column = Find(key);

        if (column == null && key != GamesKey)
            return rows.ToList();

        Func<ChampionshipPlayerStatistics, decimal> value = column == null ? row => row.Games : row => column.Of(row, perGame);
        var sorted = asc ? rows.OrderBy(value) : rows.OrderByDescending(value);

        return sorted.ThenBy(row => row.Games).ThenBy(row => row.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public static List<ChampionshipHighlight> Highlights(IReadOnlyList<ChampionshipPlayerStatistics> rows, int leaders)
    {
        return All
            .Where(column => column.Highlight)
            .Select(column => new ChampionshipHighlight(column, rows
                .Where(row => column.Value(row.Totals) > 0)
                .OrderByDescending(row => column.Value(row.Totals))
                .ThenBy(row => row.Games)
                .ThenBy(row => row.Name, StringComparer.CurrentCultureIgnoreCase)
                .Take(leaders)
                .ToList()))
            .Where(highlight => highlight.Leaders.Count > 0)
            .ToList();
    }
}
