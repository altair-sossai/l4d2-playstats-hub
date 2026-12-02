using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using InfectedStatistics = L4D2PlayStats.InfectedPlayer;
using ParsedHalf = L4D2PlayStats.Statistics.Half;
using SurvivorStatistics = L4D2PlayStats.Player;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;

public static class MatchHalfResults
{
    public static MatchHalfResult Half(ParsedHalf half, int number, IDisplayNameStore displayNames)
    {
        var round = half.RoundHalf;
        var awards = MatchAwards.Of(half);
        var survivors = MatchAwards.Survivors(half, awards);

        return new MatchHalfResult
        {
            Number = number,
            SurvivorTeam = MatchResults.Team(round?.Team),
            StartedAt = ResultDates.Utc(round?.StartTime),
            EndedAt = ResultDates.Utc(round?.EndTime),
            PauseStartedAt = ResultDates.Utc(round?.StartTimePause),
            PauseEndedAt = ResultDates.Utc(round?.StopTimePause),
            TankStartedAt = ResultDates.Utc(round?.StartTimeTank),
            TankEndedAt = ResultDates.Utc(round?.StopTimeTank),
            Restarts = round?.Restarts ?? 0,
            PillsUsed = round?.PillsUsed ?? 0,
            KitsUsed = round?.KitsUsed ?? 0,
            DefibsUsed = round?.DefibsUsed ?? 0,
            Common = round?.Common ?? 0,
            SiKilled = round?.SiKilled ?? 0,
            SiDamage = round?.SiDamage ?? 0,
            SiSpawned = round?.SiSpawned ?? 0,
            WitchKilled = round?.WitchKilled ?? 0,
            TankKilled = round?.TankKilled ?? 0,
            Incaps = round?.Incaps ?? 0,
            Deaths = round?.Deaths ?? 0,
            FfDamageTotal = round?.FfDamageTotal ?? 0,
            MvpSiDamage = awards.MvpSiDamage?.CommunityId,
            MvpCommon = awards.MvpCommon?.CommunityId,
            LvpFfGiven = awards.LvpFfGiven?.CommunityId,
            TankWipe = TankWipes.Player(half),
            Survivors = [.. survivors.Select(player => Survivor(player, displayNames)).OfType<MatchHalfSurvivorResult>()],
            Infected = [.. half.InfectedPlayers.OrderByDescending(player => player.DmgTotal).Select(player => Infected(player, displayNames)).OfType<MatchHalfInfectedResult>()]
        };
    }

    private static MatchHalfSurvivorResult? Survivor(SurvivorStatistics player, IDisplayNameStore displayNames)
    {
        var reference = MatchResults.Reference(player.CommunityId, player.PlayerName, displayNames);
        if (reference == null)
            return null;

        return new MatchHalfSurvivorResult
        {
            Player = reference,
            ShotsShotgun = player.ShotsShotgun,
            ShotsSmg = player.ShotsSmg,
            ShotsSniper = player.ShotsSniper,
            ShotsPistol = player.ShotsPistol,
            HitsShotgun = player.HitsShotgun,
            HitsSmg = player.HitsSmg,
            HitsSniper = player.HitsSniper,
            HitsPistol = player.HitsPistol,
            HeadshotsSmg = player.HeadshotsSmg,
            HeadshotsSniper = player.HeadshotsSniper,
            HeadshotsPistol = player.HeadshotsPistol,
            HeadshotsSiSmg = player.HeadshotsSiSmg,
            HeadshotsSiSniper = player.HeadshotsSiSniper,
            HeadshotsSiPistol = player.HeadshotsSiPistol,
            HitsSiShotgun = player.HitsSiShotgun,
            HitsSiSmg = player.HitsSiSmg,
            HitsSiSniper = player.HitsSiSniper,
            HitsSiPistol = player.HitsSiPistol,
            HitsTankShotgun = player.HitsTankShotgun,
            HitsTankSmg = player.HitsTankSmg,
            HitsTankSniper = player.HitsTankSniper,
            HitsTankPistol = player.HitsTankPistol,
            Common = player.Common,
            CommonTankUp = player.CommonTankUp,
            SiKilled = player.SiKilled,
            SiKilledTankUp = player.SiKilledTankUp,
            SiDamage = player.SiDamage,
            SiDamageTankUp = player.SiDamageTankUp,
            Incaps = player.Incaps,
            Died = player.Died,
            Skeets = player.Skeets,
            SkeetsHurt = player.SkeetsHurt,
            SkeetsMelee = player.SkeetsMelee,
            Levels = player.Levels,
            LevelsHurt = player.LevelsHurt,
            Pops = player.Pops,
            Crowns = player.Crowns,
            CrownsHurt = player.CrownsHurt,
            Shoves = player.Shoves,
            DeadStops = player.DeadStops,
            TongueCuts = player.TongueCuts,
            SelfClears = player.SelfClears,
            FallDamage = player.FallDamage,
            DmgTaken = player.DmgTaken,
            FfGiven = player.FfGiven,
            FfTaken = player.FfTaken,
            FfHits = player.FfHits,
            TankDamage = player.TankDamage,
            WitchDamage = player.WitchDamage,
            MeleesOnTank = player.MeleesOnTank,
            RockSkeets = player.RockSkeets,
            RockEats = player.RockEats,
            FfGivenPellet = player.FfGivenPellet,
            FfGivenBullet = player.FfGivenBullet,
            FfGivenSniper = player.FfGivenSniper,
            FfGivenMelee = player.FfGivenMelee,
            FfGivenFire = player.FfGivenFire,
            FfGivenIncap = player.FfGivenIncap,
            FfGivenOther = player.FfGivenOther,
            FfGivenSelf = player.FfGivenSelf,
            FfTakenPellet = player.FfTakenPellet,
            FfTakenBullet = player.FfTakenBullet,
            FfTakenSniper = player.FfTakenSniper,
            FfTakenMelee = player.FfTakenMelee,
            FfTakenFire = player.FfTakenFire,
            FfTakenIncap = player.FfTakenIncap,
            FfTakenOther = player.FfTakenOther,
            FfGivenTotal = player.FfGivenTotal,
            FfTakenTotal = player.FfTakenTotal,
            Clears = player.Clears,
            AvgClearTime = player.AvgClearTime
        };
    }

    private static MatchHalfInfectedResult? Infected(InfectedStatistics player, IDisplayNameStore displayNames)
    {
        var reference = MatchResults.Reference(player.CommunityId, player.PlayerName, displayNames);
        if (reference == null)
            return null;

        return new MatchHalfInfectedResult
        {
            Player = reference,
            DmgTotal = player.DmgTotal,
            DmgUpright = player.DmgUpright,
            DmgTank = player.DmgTank,
            DmgTankIncap = player.DmgTankIncap,
            DmgScratch = player.DmgScratch,
            DmgSpit = player.DmgSpit,
            DmgBoom = player.DmgBoom,
            DmgTankUp = player.DmgTankUp,
            HunterDPs = player.HunterDPs,
            HunterDpDmg = player.HunterDpDmg,
            JockeyDPs = player.JockeyDPs,
            DeathCharges = player.DeathCharges,
            Booms = player.Booms,
            Ledged = player.Ledged,
            Common = player.Common,
            Spawns = player.Spawns,
            SpawnSmoker = player.SpawnSmoker,
            SpawnBoomer = player.SpawnBoomer,
            SpawnHunter = player.SpawnHunter,
            SpawnCharger = player.SpawnCharger,
            SpawnSpitter = player.SpawnSpitter,
            SpawnJockey = player.SpawnJockey,
            TankPasses = player.TankPasses
        };
    }
}
