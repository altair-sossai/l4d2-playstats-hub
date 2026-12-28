using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using ParsedStatistics = L4D2PlayStats.Statistics;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;

public static class MatchResultFactory
{
    public static MatchResult Create(Match match, IReadOnlyList<MatchMapResult> maps, ParsedStatistics? newest, ParsedStatistics? oldest, IDisplayNameStore displayNames)
    {
        var teams = MatchRosters.FromFiles(match, newest, oldest, displayNames);

        return new MatchResult
        {
            Id = match.Id,
            GameServerId = match.GameServerId,
            GameServerPublicId = match.GameServer?.PublicId,
            GameServerName = match.GameServer?.Name,
            SeasonId = match.SeasonId,
            ConfigurationName = match.ConfigurationName,
            Competitive = match.CountsForRanking,
            TeamSize = match.TeamSize,
            FirstFileDate = match.FirstFileDate,
            LastFileDate = match.LastFileDate,
            MatchStart = match.StartedAtUtc ?? match.FirstFileDate,
            MatchStartIsUtc = match.StartedAtUtc != null,
            MatchEnd = match.EndedAtUtc,
            Campaign = match.Campaign,
            Teams = teams,
            Maps = maps,
            PlayerNames = PlayerNames(match, teams, displayNames)
        };
    }

    private static Dictionary<long, string> PlayerNames(Match match, MatchTeamResult[] teams, IDisplayNameStore displayNames)
    {
        var names = new Dictionary<long, string>();

        foreach (var player in teams.SelectMany(team => team.Players).Where(player => !string.IsNullOrEmpty(player.Name)))
            names.TryAdd(player.CommunityId, player.Name!);

        foreach (var player in match.Players)
        {
            var name = displayNames.Apply(player.CommunityId, player.Name);

            if (!string.IsNullOrEmpty(name))
                names.TryAdd(player.CommunityId, name);
        }

        return names;
    }
}
