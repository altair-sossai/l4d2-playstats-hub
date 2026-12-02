using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipTeamRecords
{
    public static List<ChampionshipTeamRecord> Of(Championship championship)
    {
        var all = ChampionshipStages.Ordered(championship).SelectMany(stage => stage.Series).ToList();

        return ChampionshipTeams.Ordered(championship).Select(team =>
        {
            var series = all.Where(item => item.HasTeams && !item.Bye && item.Has(team.Id)).ToList();
            var finished = series.Where(item => item.Finished).ToList();
            var games = series.SelectMany(item => item.Games.Where(game => game.IsPlayed).Select(game => (Series: item, Game: game))).ToList();

            return new ChampionshipTeamRecord(
                team,
                finished.Count(item => item.WinnerTeamId == team.Id),
                finished.Count(item => item.WinnerTeamId == null),
                finished.Count(item => item.WinnerTeamId != null && item.WinnerTeamId != team.Id),
                games.Count(pair => pair.Series.TeamAId == team.Id ? pair.Game.TeamATotal > pair.Game.TeamBTotal : pair.Game.TeamBTotal > pair.Game.TeamATotal),
                games.Count(pair => pair.Series.TeamAId == team.Id ? pair.Game.TeamATotal < pair.Game.TeamBTotal : pair.Game.TeamBTotal < pair.Game.TeamATotal),
                games.Sum(pair => pair.Series.TeamAId == team.Id ? pair.Game.TeamAScore : pair.Game.TeamBScore),
                games.Sum(pair => pair.Series.TeamAId == team.Id ? pair.Game.TeamBScore : pair.Game.TeamAScore));
        }).OrderByDescending(row => row.Wins).ThenByDescending(row => row.GameWins).ThenByDescending(row => row.Scored - row.Conceded).ToList();
    }
}
