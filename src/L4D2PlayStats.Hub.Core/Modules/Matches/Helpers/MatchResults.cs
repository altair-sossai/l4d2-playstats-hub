using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Matches.Enums;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Helpers;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;

public static class MatchResults
{
    public static MatchSummaryResult Summary(Match match, TimeZoneInfo timeZone, IDisplayNameStore displayNames)
    {
        return new MatchSummaryResult
        {
            Id = match.Id,
            Server = Server(match),
            SeasonId = match.SeasonId,
            Campaign = match.Campaign,
            ConfigurationName = ResultTexts.OrNull(match.ConfigurationName),
            Competitive = match.CountsForRanking,
            TeamSize = match.TeamSize,
            MapCount = match.MapCount,
            StartedAt = MatchRosters.StartedAtUtc(match, timeZone),
            EndedAt = ResultDates.Utc(match.EndedAtUtc),
            LastMapAt = SiteTime.ToUtc(match.LastFileDate, timeZone),
            Teams = [.. MatchRosters.Stored(match, displayNames).Select(SummaryTeam)],
            Winner = Winner(match.TeamAScore, match.TeamBScore),
            Url = MatchLinks.Page(match.Id)
        };
    }

    public static MatchDetailsResult Details(Match match, IReadOnlyList<MatchStatisticsResult> statistics, TimeZoneInfo timeZone, IDisplayNameStore displayNames)
    {
        return new MatchDetailsResult
        {
            Id = match.Id,
            Server = Server(match),
            SeasonId = match.SeasonId,
            Campaign = match.Campaign,
            ConfigurationName = ResultTexts.OrNull(match.ConfigurationName),
            Competitive = match.CountsForRanking,
            TeamSize = match.TeamSize,
            MapCount = match.Files.Count,
            StartedAt = MatchRosters.StartedAtUtc(match, timeZone),
            EndedAt = ResultDates.Utc(match.EndedAtUtc),
            LastMapAt = SiteTime.ToUtc(match.LastFileDate, timeZone),
            Winner = Winner(match.TeamAScore, match.TeamBScore),
            Teams = [.. MatchRosters.Stored(match, displayNames).Select(DetailsTeam)],
            Maps = [.. statistics.Select((statistic, index) => Map(match.Id, statistic, index + AppConsts.MatchFirstNumber))],
            Url = MatchLinks.Page(match.Id)
        };
    }

    public static MatchMapDetailsResult MapDetails(int matchId, MatchStatisticsResult statistic, int number, IDisplayNameStore displayNames)
    {
        var parsed = statistic.Statistic;

        return new MatchMapDetailsResult
        {
            MatchId = matchId,
            FileId = statistic.FileId,
            Number = number,
            MapName = parsed?.GameRound?.MapName,
            StartedAt = ResultDates.Utc(parsed?.MapStart),
            EndedAt = ResultDates.Utc(parsed?.MapEnd),
            TeamAScore = parsed?.Scoring?.TeamA?.Score,
            TeamBScore = parsed?.Scoring?.TeamB?.Score,
            Halves = parsed == null ? [] : [.. parsed.Halves.Select((half, index) => MatchHalfResults.Half(half, index + AppConsts.MatchFirstNumber, displayNames))],
            ConnectedPlayers = parsed == null ? [] : [.. parsed.PlayerNames.Select(playerName => Reference(playerName.CommunityId, playerName.Name, displayNames)).OfType<PlayerReferenceResult>()],
            Url = MatchLinks.Map(matchId, statistic.FileId)
        };
    }

    public static MatchPlayerStatisticsResult Statistics(MatchPlayerStatistics statistics)
    {
        return new MatchPlayerStatisticsResult
        {
            MvpSiDamage = statistics.MvpSiDamage,
            MvpCommon = statistics.MvpCommon,
            LvpFfGiven = statistics.LvpFfGiven,
            TankWipes = statistics.TankWipes,
            Died = statistics.Died,
            Incaps = statistics.Incaps,
            DmgTaken = statistics.DmgTaken,
            Common = statistics.Common,
            SiKilled = statistics.SiKilled,
            SiDamage = statistics.SiDamage,
            TankDamage = statistics.TankDamage,
            WitchDamage = statistics.WitchDamage,
            RockEats = statistics.RockEats,
            Skeets = statistics.Skeets,
            SkeetsMelee = statistics.SkeetsMelee,
            Levels = statistics.Levels,
            Crowns = statistics.Crowns,
            FfGiven = statistics.FfGiven,
            DmgTotal = statistics.DmgTotal,
            DmgTank = statistics.DmgTank,
            DmgSpit = statistics.DmgSpit,
            HunterDpDmg = statistics.HunterDpDmg
        };
    }

    public static PlayerReferenceResult? Reference(string? communityId, string? name, IDisplayNameStore displayNames)
    {
        if (!SteamIds.TryParse(communityId, out var parsed))
            return null;

        return PlayerResults.Reference(parsed, displayNames.Apply(parsed, name) ?? string.Empty);
    }

    public static MatchTeamCode? Team(char? code)
    {
        return code switch
        {
            AppConsts.TeamACode => MatchTeamCode.A,
            AppConsts.TeamBCode => MatchTeamCode.B,
            _ => null
        };
    }

    private static MatchServerResult Server(Match match)
    {
        return new MatchServerResult { PublicId = ResultTexts.OrNull(match.GameServer?.PublicId), Name = ResultTexts.OrNull(match.GameServer?.Name) };
    }

    private static MatchSummaryTeamResult SummaryTeam(MatchTeamResult team)
    {
        return new MatchSummaryTeamResult
        {
            Code = Team(team.Code) ?? MatchTeamCode.A,
            Score = team.Score,
            Players = [.. team.Players.Select(player => PlayerResults.Reference(player.CommunityId, player.Name ?? string.Empty))]
        };
    }

    private static MatchDetailsTeamResult DetailsTeam(MatchTeamResult team)
    {
        return new MatchDetailsTeamResult
        {
            Code = Team(team.Code) ?? MatchTeamCode.A,
            Score = team.Score,
            Players = [.. team.Players.Select(player => new MatchDetailsPlayerResult { Player = PlayerResults.Reference(player.CommunityId, player.Name ?? string.Empty), Statistics = Statistics(player) })],
            Totals = Statistics(team)
        };
    }

    private static MatchDetailsMapResult Map(int matchId, MatchStatisticsResult statistic, int number)
    {
        var parsed = statistic.Statistic;

        return new MatchDetailsMapResult
        {
            FileId = statistic.FileId,
            Number = number,
            MapName = parsed?.GameRound?.MapName,
            StartedAt = ResultDates.Utc(parsed?.MapStart),
            EndedAt = ResultDates.Utc(parsed?.MapEnd),
            TeamAScore = parsed?.Scoring?.TeamA?.Score,
            TeamBScore = parsed?.Scoring?.TeamB?.Score,
            Url = MatchLinks.Map(matchId, statistic.FileId)
        };
    }

    private static MatchTeamCode? Winner(int teamAScore, int teamBScore)
    {
        if (teamAScore == teamBScore)
            return null;

        return teamAScore > teamBScore ? MatchTeamCode.A : MatchTeamCode.B;
    }
}
