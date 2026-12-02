using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Patents.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Patents.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Seasons;
using L4D2PlayStats.Hub.Core.Modules.Settings.Helpers;

namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Helpers;

public static class RankingResults
{
    public static RankingEntryResult Entry(RankingPlayer player)
    {
        return new RankingEntryResult
        {
            Position = player.Position,
            Player = PlayerResults.Reference(player),
            Experience = player.Experience,
            ExperienceChange = player.ExperienceDifference,
            Patent = PatentResults.Progress(new PatentProgress(player.Experience, player.PreviousExperience, player.Patents)),
            Statistics = Statistics(player)
        };
    }

    public static PlayerStatisticsResult Statistics(RankingPlayer player)
    {
        return new PlayerStatisticsResult
        {
            Games = player.Games,
            Wins = player.Wins,
            Losses = player.Loss,
            Draws = player.Draws,
            WinRate = ResultNumbers.Rate(player.WinRate),
            RageQuits = player.RageQuit,
            LongestWinStreak = player.MaxWinStreak,
            LongestLossStreak = player.MaxLossStreak,
            Punishment = player.Punishment,
            MvpSiDamage = player.MvpSiDamage,
            MvpCommon = player.MvpCommon,
            LvpFfGiven = player.LvpFfGiven,
            TankWipes = player.TankWipes,
            Died = player.Died,
            Incaps = player.Incaps,
            DmgTaken = player.DmgTaken,
            Common = player.Common,
            SiKilled = player.SiKilled,
            SiDamage = player.SiDamage,
            TankDamage = player.TankDamage,
            RockEats = player.RockEats,
            WitchDamage = player.WitchDamage,
            Skeets = player.Skeets,
            SkeetsMelee = player.SkeetsMelee,
            Levels = player.Levels,
            Crowns = player.Crowns,
            FfGiven = player.FfGiven,
            DmgTotal = player.DmgTotal,
            DmgTank = player.DmgTank,
            DmgSpit = player.DmgSpit,
            HunterDpDmg = player.HunterDpDmg
        };
    }

    public static RankingPeriodResult Period(RankingPeriodSelection period, TimeZoneInfo timeZone)
    {
        return period.Kind switch
        {
            RankingPeriodKind.AllTime => AllTime(),
            RankingPeriodKind.Year => Year(period.Year!.Value, timeZone),
            _ => Season(period.Season!, period.CurrentSeason, timeZone)
        };
    }

    public static RankingPeriodResult Option(RankingPeriodOption option, Season current, TimeZoneInfo timeZone)
    {
        return option.Kind switch
        {
            RankingPeriodKind.AllTime => AllTime(),
            RankingPeriodKind.Year => Year(option.Year!.Value, timeZone),
            _ => Season(option.Season!, current, timeZone)
        };
    }

    public static RankingPeriodResult Season(Season season, Season current, TimeZoneInfo timeZone)
    {
        return new RankingPeriodResult
        {
            Kind = RankingPeriodKind.Season,
            SeasonId = season.Id,
            StartsAt = SiteTime.ToUtc(season.StartsAt, timeZone),
            EndsAt = SiteTime.ToUtc(season.EndsAt, timeZone),
            IsCurrent = season.Id == current.Id
        };
    }

    private static RankingPeriodResult Year(int year, TimeZoneInfo timeZone)
    {
        var start = new DateTime(year, 1, 1);

        return new RankingPeriodResult
        {
            Kind = RankingPeriodKind.Year,
            Year = year,
            StartsAt = SiteTime.ToUtc(start, timeZone),
            EndsAt = SiteTime.ToUtc(start.AddYears(1), timeZone),
            IsCurrent = false
        };
    }

    private static RankingPeriodResult AllTime()
    {
        return new RankingPeriodResult { Kind = RankingPeriodKind.AllTime, IsCurrent = false };
    }
}
