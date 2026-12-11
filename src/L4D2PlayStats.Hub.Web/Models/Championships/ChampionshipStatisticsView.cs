namespace L4D2PlayStats.Hub.Web.Models.Championships;

public sealed record ChampionshipStatisticsView(string? Sort = null, bool Asc = false, bool PerGame = false, bool Infected = false);
