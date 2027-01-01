using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches;

namespace L4D2PlayStats.Hub.Web.Models.Championships;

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
