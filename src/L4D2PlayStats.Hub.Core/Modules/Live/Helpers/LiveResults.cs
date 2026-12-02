using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Models.Events;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;

namespace L4D2PlayStats.Hub.Core.Modules.Live.Helpers;

public static class LiveResults
{
    public static LivePlayerResult Player(LivePlayer player)
    {
        return new LivePlayerResult
        {
            CommunityId = player.CommunityId,
            SteamId = player.SteamId,
            Name = player.Name,
            AvatarUrl = Avatar(player),
            ProfileUrl = player.ProfileUrl,
            IsBot = player.IsBot,
            IsAdmin = player.IsAdmin,
            Latency = player.Latency,
            LatencyType = player.LatencyType
        };
    }

    public static LiveSurvivorResult Survivor(LiveSurvivor survivor)
    {
        return new LiveSurvivorResult
        {
            CommunityId = survivor.CommunityId,
            SteamId = survivor.SteamId,
            Name = survivor.Name,
            AvatarUrl = Avatar(survivor),
            ProfileUrl = survivor.ProfileUrl,
            IsBot = survivor.IsBot,
            IsAdmin = survivor.IsAdmin,
            Latency = survivor.Latency,
            LatencyType = survivor.LatencyType,
            Character = survivor.Character,
            IsAlive = survivor.IsPlayerAlive,
            IsIncapacitated = survivor.Incapacitated,
            IsBlackAndWhite = survivor.BlackAndWhite,
            PermanentHealth = survivor.PermanentHealth,
            TemporaryHealth = survivor.TemporaryHealth,
            Health = survivor.Health,
            MaxHealth = survivor.MaxHealth,
            HealthColor = survivor.HealthColor,
            PrimaryWeapon = survivor.PrimaryWeapon,
            SecondaryWeapon = survivor.SecondaryWeapon,
            MeleeWeapon = survivor.MeleeWeapon,
            Throwable = survivor.SlotNumber3,
            HealthItem = survivor.SlotNumber4,
            TemporaryHealthItem = survivor.SlotNumber5,
            Progress = survivor.Progress
        };
    }

    public static LiveInfectedResult Infected(LiveInfected infected)
    {
        return new LiveInfectedResult
        {
            CommunityId = infected.CommunityId,
            SteamId = infected.SteamId,
            Name = infected.Name,
            AvatarUrl = Avatar(infected),
            ProfileUrl = infected.ProfileUrl,
            IsBot = infected.IsBot,
            IsAdmin = infected.IsAdmin,
            Latency = infected.Latency,
            LatencyType = infected.LatencyType,
            Type = infected.Type,
            IsGhost = infected.IsInfectedGhost,
            IsAlive = infected.IsPlayerAlive,
            Health = infected.Health,
            MaxHealth = infected.MaxHealth,
            Damage = infected.Damage
        };
    }

    public static LiveRoundResult Round(LiveRound round)
    {
        return new LiveRoundResult
        {
            IsInReady = round.IsInReady,
            IsInPause = round.IsInPause,
            InSecondHalf = round.InSecondHalfOfRound,
            MaxChapterProgressPoints = round.MaxChapterProgressPoints,
            TankPercent = round.TankPercent,
            WitchPercent = round.WitchPercent,
            AntiCheat = round.AntiCheatStatus
        };
    }

    public static LiveScoreboardResult Scoreboard(LiveScoreboard scoreboard)
    {
        return new LiveScoreboardResult
        {
            SurvivorScore = scoreboard.SurvivorScore,
            InfectedScore = scoreboard.InfectedScore,
            Difference = scoreboard.Comeback,
            Bonus = scoreboard.Bonus,
            MaxBonus = scoreboard.MaxBonus,
            CurrentProgress = scoreboard.CurrentProgress,
            CurrentProgressPoints = scoreboard.CurrentProgressPoints,
            IsTankInPlay = scoreboard.IsTankInPlay,
            TankIsDead = scoreboard.TankIsDead
        };
    }

    public static LiveFeedItemResult FeedItem(FeedItem item)
    {
        return new LiveFeedItemResult
        {
            Sequence = item.Sequence,
            At = item.When,
            Kind = item is LiveChatMessage ? LiveFeedItemKind.Message : LiveFeedItemKind.Event,
            Message = item is LiveChatMessage message ? Message(message) : null,
            Event = item is GameEvent gameEvent ? Event(gameEvent) : null
        };
    }

    public static LiveChatMessageResult Message(LiveChatMessage message)
    {
        return new LiveChatMessageResult
        {
            Team = message.Team,
            IsPublic = message.Public,
            Player = Player(message.Player),
            IsAdmin = message.IsAdmin,
            Text = message.Message
        };
    }

    public static LiveEventResult Event(GameEvent gameEvent)
    {
        return new LiveEventResult
        {
            Type = gameEvent.EventType,
            Stars = gameEvent.Stars,
            Actor = Optional(gameEvent.Actor),
            Victim = gameEvent switch
            {
                DeathChargeEvent deathCharge => Optional(deathCharge.Victim),
                HunterHighPounceEvent pounce => Optional(pounce.Victim),
                TankRockEatenEvent rock => Optional(rock.Victim),
                _ => null
            },
            Hunter = gameEvent switch
            {
                SkeetEvent skeet => Optional(skeet.Hunter),
                SkeetHurtEvent skeetHurt => Optional(skeetHurt.Hunter),
                _ => null
            },
            Charger = gameEvent switch
            {
                ChargerLevelEvent level => Optional(level.Charger),
                ChargerLevelHurtEvent levelHurt => Optional(levelHurt.Charger),
                _ => null
            },
            Smoker = gameEvent is TongueCutEvent tongueCut ? Optional(tongueCut.Smoker) : null,
            Tank = gameEvent is TankRockSkeetedEvent rockSkeeted ? Optional(rockSkeeted.Tank) : null,
            Infected = gameEvent is CarAlarmTriggeredEvent carAlarm ? Optional(carAlarm.Infected) : null,
            Amount = gameEvent is BoomerVomitLandedEvent vomit ? vomit.Amount : null,
            Damage = gameEvent switch
            {
                ChargerLevelHurtEvent levelHurt => levelHurt.Damage,
                SkeetHurtEvent skeetHurt => skeetHurt.Damage,
                WitchCrownEvent crown => crown.Damage,
                WitchCrownHurtEvent crownHurt => crownHurt.Damage,
                _ => null
            },
            ChipDamage = gameEvent is WitchCrownHurtEvent chip ? chip.ChipDamage : null,
            Height = gameEvent switch
            {
                DeathChargeEvent deathCharge => deathCharge.Height,
                HunterHighPounceEvent pounce => pounce.Height,
                _ => null
            },
            Distance = gameEvent is DeathChargeEvent charge ? charge.Distance : null,
            CalculatedDamage = gameEvent is HunterHighPounceEvent highPounce ? highPounce.CalculatedDamage : null,
            WasCarried = gameEvent is DeathChargeEvent carried ? carried.WasCarried : null,
            IsTeamSkeet = gameEvent is SkeetEvent teamSkeet ? teamSkeet.IsTeamSkeet : null,
            IsOverkill = gameEvent is SkeetHurtEvent overkill ? overkill.IsOverkill : null,
            SkeetType = gameEvent switch
            {
                SkeetEvent skeet => skeet.SkeetType,
                SkeetHurtEvent skeetHurt => skeetHurt.SkeetType,
                _ => null
            },
            Reason = gameEvent is CarAlarmTriggeredEvent alarm ? alarm.Reason : null,
            Paused = gameEvent is PauseEvent pause ? pause.Paused : null,
            SecondHalf = gameEvent is RoundLiveEvent live ? live.SecondHalf : null,
            SurvivorScore = gameEvent is RoundEndedEvent ended ? ended.SurvivorScore : null,
            InfectedScore = gameEvent is RoundEndedEvent roundEnded ? roundEnded.InfectedScore : null
        };
    }

    private static LivePlayerResult? Optional(LivePlayer? player)
    {
        return player == null ? null : Player(player);
    }

    private static string? Avatar(LivePlayer player)
    {
        return player.Id == null ? null : PlayerLinks.Avatar(player.Id.Value);
    }
}
