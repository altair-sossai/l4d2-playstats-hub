using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public class ChampionshipResultBuilder(
    Championship championship,
    IReadOnlyDictionary<long, PlayerProfile> profiles,
    IReadOnlyDictionary<int, ChampionshipCampaignOption> campaigns,
    IDisplayNameStore displayNames)
{
    private static readonly Dictionary<long, string> NoNames = [];

    public ChampionshipDetailsResult Details()
    {
        var podium = ChampionshipPodiums.Final(championship);
        var rules = new[] { championship.Rules, championship.RulesPortuguese, championship.RulesSpanish }.Any(text => !string.IsNullOrWhiteSpace(text))
            ? new ChampionshipRulesResult { English = ResultTexts.OrNull(championship.Rules), Portuguese = ResultTexts.OrNull(championship.RulesPortuguese), Spanish = ResultTexts.OrNull(championship.RulesSpanish) }
            : null;

        return new ChampionshipDetailsResult
        {
            Id = championship.Id,
            Slug = championship.Slug,
            Name = championship.Name,
            Description = ResultTexts.OrNull(championship.Description),
            Status = championship.Status,
            StartsOn = ResultDates.Day(championship.StartsOn),
            EndsOn = ResultDates.Day(championship.EndsOn),
            TeamCount = championship.Teams.Count,
            ParticipantCount = championship.Participants.Count,
            Champion = podium.Champion == null ? null : Team(podium.Champion.Value),
            BannerUrl = ChampionshipLinks.Image(championship.Id, championship.BannerImage),
            LogoUrl = ChampionshipLinks.Image(championship.Id, championship.LogoImage),
            Url = ChampionshipLinks.Page(championship.Slug),
            GameConfiguration = ResultTexts.OrNull(championship.GameConfiguration),
            PlayersPerGame = championship.PlayersPerGame,
            RosterSize = championship.RosterSize,
            Substitutes = championship.Substitutes,
            MaxParticipants = championship.MaxParticipants,
            PlacesLeft = ChampionshipTeams.PlacesLeft(championship),
            JoinRequests = championship.JoinRequests,
            AntiCheatRequired = championship.AntiCheatRequired,
            DraftMethod = championship.DraftMethod,
            StreamUrl = ChampionshipBroadcasts.Ordered(championship).FirstOrDefault()?.Url,
            Broadcasts = [.. ChampionshipBroadcasts.Ordered(championship).Select(broadcast => new ChampionshipBroadcastResult { Title = broadcast.Title, Url = broadcast.Url })],
            VideosUrl = ResultTexts.OrNull(championship.VideosUrl),
            CancelReason = championship.Status == ChampionshipStatus.Cancelled ? ResultTexts.OrNull(championship.CancelReason) : null,
            Rules = rules,
            Podium = podium.Champion == null ? null : new ChampionshipPodiumResult { Champion = Team(podium.Champion.Value), RunnerUp = Team(podium.RunnerUp), Third = Team(podium.Third) },
            GalleryUrls = [.. championship.Gallery.Select(image => ChampionshipLinks.Image(championship.Id, image)!)],
            Stages = [.. ChampionshipStages.Ordered(championship).Select(Stage)],
            Campaigns = [.. ChampionshipCampaignLists.Playable(championship, campaigns.Values).Select(campaign => campaign.Name)],
            Participants = [.. ChampionshipTeams.Participants(championship).Select(Player)]
        };
    }

    public ChampionshipTeamsResult Teams()
    {
        return new ChampionshipTeamsResult
        {
            Teams =
            [
                .. ChampionshipTeams.Ordered(championship).Select(team => new ChampionshipTeamResult
                {
                    Id = team.Id,
                    Name = team.Name,
                    Tag = ResultTexts.OrNull(team.Tag),
                    FlagUrl = ChampionshipLinks.FlagOf(team),
                    Seed = team.Seed,
                    Players = [.. ChampionshipTeams.Roster(team).Select(member => Participant(member.CommunityId, Role(team, member.CommunityId)))]
                })
            ],
            PlayersWithoutTeam = [.. ChampionshipTeams.WithoutTeam(championship).Select(participant => Participant(participant.CommunityId, null))]
        };
    }

    public List<ChampionshipStandingsStageResult> Standings()
    {
        return
        [
            .. ChampionshipStages.WithStandings(championship).Select(stage =>
            {
                var qualifiers = ChampionshipStages.Qualifiers(championship, stage);

                return new ChampionshipStandingsStageResult
                {
                    StageId = stage.Id,
                    Name = stage.Name,
                    Qualifiers = qualifiers,
                    PointsForWin = stage.PointsForWin,
                    PointsForDraw = stage.PointsForDraw,
                    PointsForLoss = stage.PointsForLoss,
                    Tiebreakers = ChampionshipTiebreakers.Parse(stage.Tiebreakers),
                    Groups =
                    [
                        .. ChampionshipStages.Groups(stage).Select(group => new ChampionshipStandingsGroupResult
                        {
                            Name = group.Name,
                            Standings = [.. ChampionshipStages.Standings(stage, group).Select(row => Standing(row, qualifiers))]
                        })
                    ]
                };
            })
        ];
    }

    public List<ChampionshipBracketStageResult> Bracket()
    {
        return
        [
            .. ChampionshipStages.WithBracket(championship).Select(stage =>
            {
                var third = ChampionshipStages.ThirdPlace(stage);

                return new ChampionshipBracketStageResult
                {
                    StageId = stage.Id,
                    Name = stage.Name,
                    Rounds =
                    [
                        .. Enumerable.Range(1, ChampionshipStages.Rounds(stage)).Select(round => new ChampionshipBracketRoundResult
                        {
                            Round = round,
                            Series = [.. ChampionshipStages.BracketRound(stage, round).Select(series => Series(stage, series))]
                        })
                    ],
                    ThirdPlace = third == null ? null : Series(stage, third)
                };
            })
        ];
    }

    public List<ChampionshipSeriesResult> Games()
    {
        return [.. ChampionshipStages.WithGames(championship).SelectMany(stage => ChampionshipStages.Schedule(stage).Select(series => Series(stage, series)))];
    }

    public ChampionshipSeriesResult? Series(int seriesId)
    {
        var series = championship.Stages.SelectMany(stage => stage.Series).FirstOrDefault(item => item.Id == seriesId);

        return series == null ? null : Series(ChampionshipStages.Of(championship, series), series);
    }

    public ChampionshipStatisticsResult Statistics(IReadOnlyList<ChampionshipPlayerStatistics> players)
    {
        return new ChampionshipStatisticsResult
        {
            Teams =
            [
                .. ChampionshipTeamRecords.Of(championship).Select(record => new ChampionshipTeamStatisticsResult
                {
                    Team = Team(record.Team.Id),
                    SeriesWins = record.Wins,
                    SeriesDraws = record.Draws,
                    SeriesLosses = record.Losses,
                    GameWins = record.GameWins,
                    GameLosses = record.GameLosses,
                    Scored = record.Scored,
                    Conceded = record.Conceded
                })
            ],
            Players =
            [
                .. players.Select(row => new ChampionshipPlayerStatisticsResult
                {
                    Player = Player(row.CommunityId),
                    TeamId = row.TeamId,
                    Games = row.Games,
                    Wins = row.Wins,
                    MvpSiDamage = row.Totals.MvpSiDamage,
                    MvpCommon = row.Totals.MvpCommon,
                    SiDamage = row.Totals.SiDamage,
                    CommonKills = row.Totals.Common,
                    Skeets = row.Totals.Skeets,
                    Levels = row.Totals.Levels,
                    Crowns = row.Totals.Crowns,
                    TankDamage = row.Totals.TankDamage,
                    Deaths = row.Totals.Died
                })
            ]
        };
    }

    private ChampionshipStageResult Stage(ChampionshipStage stage)
    {
        return new ChampionshipStageResult
        {
            Id = stage.Id,
            Order = stage.Order,
            Name = stage.Name,
            Type = stage.Type,
            BestOf = stage.BestOf,
            FinalBestOf = stage.FinalBestOf,
            Legs = stage.Legs,
            GroupCount = stage.GroupCount,
            PointsForWin = stage.PointsForWin,
            PointsForDraw = stage.PointsForDraw,
            PointsForLoss = stage.PointsForLoss,
            Tiebreakers = ChampionshipTiebreakers.Parse(stage.Tiebreakers),
            Qualifiers = ChampionshipStages.Qualifiers(championship, stage),
            ThirdPlace = stage.ThirdPlace,
            CampaignRule = stage.CampaignRule,
            Veto = stage.Veto,
            Generated = stage.Generated,
            Finished = stage.Generated && ChampionshipStages.IsFinished(stage)
        };
    }

    private ChampionshipStandingResult Standing(ChampionshipStanding row, int qualifiers)
    {
        return new ChampionshipStandingResult
        {
            Position = row.Position,
            Team = Team(row.TeamId),
            Points = row.Points,
            PenaltyPoints = row.PenaltyPoints,
            Played = row.Played,
            Wins = row.Wins,
            Draws = row.Draws,
            Losses = row.Losses,
            ScoreFor = row.ScoreFor,
            ScoreAgainst = row.ScoreAgainst,
            Penalties = row.Penalties,
            Difference = row.Difference,
            Qualified = row.Position <= qualifiers
        };
    }

    private ChampionshipSeriesResult Series(ChampionshipStage stage, ChampionshipSeries series)
    {
        var progress = SeriesCalculator.Evaluate(series, stage.IsKnockout);

        return new ChampionshipSeriesResult
        {
            Id = series.Id,
            StageId = stage.Id,
            StageName = stage.Name,
            Round = series.Round,
            RoundCount = ChampionshipStages.Rounds(stage),
            ThirdPlace = series.ThirdPlace,
            Group = ChampionshipStages.GroupName(stage, series),
            BestOf = series.BestOf,
            Status = ChampionshipSeriesStatuses.Of(series),
            TeamA = Team(series.TeamAId),
            TeamB = series.Bye ? null : Team(series.TeamBId),
            WinsA = progress.WinsA,
            WinsB = progress.WinsB,
            WinnerTeamId = series.Finished ? series.WinnerTeamId : null,
            Walkover = series is { Walkover: true, Finished: true },
            ScheduledAt = ResultDates.Utc(series.ScheduledAtUtc),
            Deadline = ResultDates.Utc(series.DeadlineUtc),
            Notes = ResultTexts.OrNull(series.Notes),
            TeamAVeto = stage.Veto ? CampaignName(series.TeamAVetoCampaignId) : null,
            TeamBVeto = stage.Veto ? CampaignName(series.TeamBVetoCampaignId) : null,
            Url = ChampionshipLinks.Series(championship.Slug, series.Id),
            Games = [.. series.Games.OrderBy(game => game.Number).Select(Game)]
        };
    }

    private ChampionshipGameResult Game(ChampionshipGame game)
    {
        return new ChampionshipGameResult
        {
            Number = game.Number,
            Status = game.Status,
            Campaign = CampaignName(game.CampaignId),
            CampaignSource = game.CampaignId == null ? null : game.CampaignSource,
            PickedByTeamId = game.PickedByTeamId,
            TeamAScore = game.TeamAScore,
            TeamBScore = game.TeamBScore,
            TeamAPenalty = game.TeamAPenalty,
            TeamBPenalty = game.TeamBPenalty,
            TeamATotal = game.TeamATotal,
            TeamBTotal = game.TeamBTotal,
            Replay = game.Replay,
            PlayedAt = ResultDates.Utc(game.PlayedAtUtc),
            MatchId = game.MatchId,
            MatchUrl = game.MatchId == null ? null : MatchLinks.Page(game.MatchId.Value),
            ResultSource = game.ResultSource,
            Notes = ResultTexts.OrNull(game.Notes),
            Links = [.. ChampionshipGameLinks.Ordered(game).Select(link => new ChampionshipGameLinkResult { Type = link.Type, Url = link.Url })]
        };
    }

    private ChampionshipPlayerResult Participant(long communityId, ChampionshipTeamRole? role)
    {
        return new ChampionshipPlayerResult { Player = Player(communityId), Role = role, HoursPlayed = ChampionshipPlayers.Hours(profiles, communityId) };
    }

    private PlayerReferenceResult Player(long communityId)
    {
        return PlayerResults.Reference(communityId, displayNames.Apply(communityId, ChampionshipPlayers.Name(profiles, NoNames, communityId)));
    }

    private ChampionshipTeamReferenceResult? Team(int? teamId)
    {
        return teamId == null ? null : Team(teamId.Value);
    }

    private ChampionshipTeamReferenceResult Team(int teamId)
    {
        var team = championship.Teams.FirstOrDefault(item => item.Id == teamId);

        return new ChampionshipTeamReferenceResult
        {
            Id = teamId,
            Name = team?.Name ?? AppConsts.ChampionshipUnknownTeamName,
            Tag = ResultTexts.OrNull(team?.Tag),
            FlagUrl = ChampionshipLinks.FlagOf(team)
        };
    }

    private string? CampaignName(int? campaignId)
    {
        return campaignId == null ? null : campaigns.GetValueOrDefault(campaignId.Value)?.Name;
    }

    private static ChampionshipTeamRole Role(ChampionshipTeam team, long communityId)
    {
        if (communityId == team.CaptainCommunityId)
            return ChampionshipTeamRole.Captain;

        return communityId == team.ViceCaptainCommunityId ? ChampionshipTeamRole.ViceCaptain : ChampionshipTeamRole.Player;
    }
}
