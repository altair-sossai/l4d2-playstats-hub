using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Helpers;
using ParsedStatistics = L4D2PlayStats.Statistics;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;

public static class MatchRosters
{
    public static MatchTeamResult[] Stored(Match match, IDisplayNameStore displayNames)
    {
        return [StoredTeam(match, AppConsts.TeamACode, displayNames), StoredTeam(match, AppConsts.TeamBCode, displayNames)];
    }

    public static MatchTeamResult[] FromNewestFile(Match match, ParsedStatistics? newest, IDisplayNameStore displayNames)
    {
        var rows = match.Players
            .GroupBy(player => player.CommunityId)
            .ToDictionary(group => group.Key, group => group.First());

        return [FileTeam(match, AppConsts.TeamACode, newest, rows, displayNames), FileTeam(match, AppConsts.TeamBCode, newest, rows, displayNames)];
    }

    public static DateTime StartedAtUtc(Match match, TimeZoneInfo timeZone)
    {
        return match.StartedAtUtc == null ? SiteTime.ToUtc(match.FirstFileDate, timeZone) : ResultDates.Utc(match.StartedAtUtc.Value);
    }

    private static MatchTeamResult StoredTeam(Match match, char code, IDisplayNameStore displayNames)
    {
        var team = new MatchTeamResult(code, Score(match, code));

        AddStoredPlayers(team, match, displayNames);

        return team;
    }

    private static MatchTeamResult FileTeam(Match match, char code, ParsedStatistics? newest, Dictionary<long, MatchPlayer> rows, IDisplayNameStore displayNames)
    {
        var team = new MatchTeamResult(code, Score(match, code));

        if (!AddFilePlayers(team, newest, rows, displayNames))
            AddStoredPlayers(team, match, displayNames);

        return team;
    }

    private static int Score(Match match, char code)
    {
        return code == AppConsts.TeamACode ? match.TeamAScore : match.TeamBScore;
    }

    private static bool AddFilePlayers(MatchTeamResult team, ParsedStatistics? newest, Dictionary<long, MatchPlayer> rows, IDisplayNameStore displayNames)
    {
        var half = newest?.Halves.FirstOrDefault(h => h.RoundHalf?.Team == team.Code);
        if (newest == null || half == null)
            return false;

        var survivors = half.Players.Select(player => player.CommunityId).ToHashSet();

        foreach (var playerName in newest.PlayerNames.Where(playerName => survivors.Contains(playerName.CommunityId)))
        {
            if (!long.TryParse(playerName.CommunityId, out var communityId))
                continue;

            var row = rows.GetValueOrDefault(communityId);

            team.AddPlayer(communityId, displayNames.Apply(communityId, playerName.Name ?? row?.Name), row);
        }

        return true;
    }

    private static void AddStoredPlayers(MatchTeamResult team, Match match, IDisplayNameStore displayNames)
    {
        var players = match.Players
            .Where(player => team.Code == AppConsts.TeamACode ? player.TeamA : player.TeamB)
            .OrderBy(player => player.Order)
            .ThenBy(player => player.Id);

        foreach (var player in players)
            team.AddPlayer(player.CommunityId, displayNames.Apply(player.CommunityId, player.Name), player);
    }
}
