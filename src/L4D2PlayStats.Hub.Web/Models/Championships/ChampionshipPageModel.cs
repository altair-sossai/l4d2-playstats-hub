using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Players;
using L4D2PlayStats.Hub.Web.Helpers;

namespace L4D2PlayStats.Hub.Web.Models.Championships;

public class ChampionshipPageModel
{
    public required Championship Championship { get; init; }
    public required Dictionary<long, PlayerProfile> Profiles { get; init; }
    public required Dictionary<int, ChampionshipCampaignOption> Campaigns { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }
    public required string Tab { get; init; }
    public long? CurrentUser { get; init; }
    public bool Administrator { get; init; }
    public ChampionshipSeries? Series { get; init; }
    public List<ChampionshipPlayerStatistics> Statistics { get; init; } = [];
    public ChampionshipStatisticsView StatisticsView { get; set; } = new();
    public Dictionary<long, string> Names { get; set; } = [];
    public DateTime NowUtc { get; init; } = DateTime.UtcNow;
    public bool JoinOpen { get; init; }
    public bool AntiCheatPage { get; init; }
    public ChampionshipJoinRequest? JoinRequest { get; init; }

    public bool IsParticipant => CurrentUser != null && Championship.Participants.Any(participant => participant.CommunityId == CurrentUser);

    public bool ShowsJoin => Championship.JoinRequests && Championship.Status == ChampionshipStatus.Participants || JoinRequest is { Status: ChampionshipJoinRequestStatus.Pending };

    public int? PlacesLeft => ChampionshipTeams.PlacesLeft(Championship);

    public ChampionshipPodium Podium => ChampionshipPodiums.Of(Championship);

    public string Url => ChampionshipUrls.Page(Championship.Slug);

    public string? BannerUrl => ChampionshipUrls.Image(Championship.Id, Championship.BannerImage);

    public string? LogoUrl => ChampionshipUrls.Image(Championship.Id, Championship.LogoImage);

    public List<string> GalleryUrls => Championship.Gallery.Select(image => ChampionshipUrls.Image(Championship.Id, image)!).ToList();

    public ChampionshipSeries? NextSeries => Upcoming().FirstOrDefault(series => series.ScheduledAtUtc >= NowUtc);

    public ChampionshipSeries? Spotlight => AllSeries.FirstOrDefault(series => series is { Finished: false, Bye: false } && series.HasTeams && series.Games.Any(game => game.IsInProgress)) ?? Upcoming().FirstOrDefault();

    public TimeSpan Countdown(ChampionshipSeries series)
    {
        var left = (series.ScheduledAtUtc ?? NowUtc) - NowUtc;

        return left < TimeSpan.Zero ? TimeSpan.Zero : left;
    }

    public List<ChampionshipBroadcastLink> Broadcasts => ChampionshipBroadcasts.Links(Championship);

    public bool OnAir(ChampionshipSeries series)
    {
        return ChampionshipBroadcasts.IsOnAir(Championship, series, NowUtc);
    }

    public bool Started(ChampionshipSeries series)
    {
        return series.Games.Any(game => game.IsInProgress) || series.ScheduledAtUtc <= NowUtc;
    }

    public List<long> Participants => ChampionshipTeams.Participants(Championship);

    public ChampionshipStageState StageState(ChampionshipStage stage)
    {
        if (!stage.Generated)
            return Stages.First(item => !item.Generated).Id == stage.Id ? ChampionshipStageState.Next : ChampionshipStageState.Later;

        return ChampionshipStages.IsFinished(stage) ? ChampionshipStageState.Finished : ChampionshipStageState.Running;
    }

    public List<ChampionshipStage> Stages => ChampionshipStages.Ordered(Championship);

    public List<ChampionshipTeam> Teams => ChampionshipTeams.Ordered(Championship);

    public List<ChampionshipTeamRecord> TeamRecords => ChampionshipTeamRecords.Of(Championship);

    public List<ChampionshipParticipant> PlayersWithoutTeam => ChampionshipTeams.WithoutTeam(Championship);

    public IEnumerable<ChampionshipSeries> AllSeries => Stages.SelectMany(stage => stage.Series);

    public bool HasStandings => ChampionshipStages.WithStandings(Championship).Count > 0;

    public bool HasBracket => ChampionshipStages.WithBracket(Championship).Count > 0;

    public ChampionshipStage? FeaturedBracket => ChampionshipStages.WithBracket(Championship).LastOrDefault();

    public bool ShowsParticipants => Championship.Teams.Count == 0 || PlayersWithoutTeam.Count > 0;

    public bool HasDraft =>Championship.DraftPicks.Count > 0 || Championship.Teams.Any(team => team.DraftPosition != null);

    public bool HasGames => ChampionshipStages.WithGames(Championship).Count > 0;

    public ChampionshipTeam? Team(int? teamId)
    {
        return teamId == null ? null : Championship.Teams.FirstOrDefault(team => team.Id == teamId);
    }

    public string TeamName(int? teamId)
    {
        return Team(teamId)?.Name ?? Core.AppConsts.ChampionshipUnknownTeamName;
    }

    public string PlayerName(long communityId)
    {
        return ChampionshipPlayers.Name(Profiles, Names, communityId);
    }

    public int? Hours(long communityId)
    {
        return ChampionshipPlayers.Hours(Profiles, communityId);
    }

    public string? CampaignName(int? campaignId)
    {
        return campaignId == null ? null : Campaigns.GetValueOrDefault(campaignId.Value)?.Name;
    }

    public ChampionshipStage StageOf(ChampionshipSeries series)
    {
        return ChampionshipStages.Of(Championship, series);
    }

    public int Rounds(ChampionshipStage stage)
    {
        return ChampionshipStages.Rounds(stage);
    }

    public string? GroupName(ChampionshipSeries series)
    {
        return ChampionshipStages.GroupName(StageOf(series), series);
    }

    public (ChampionshipSeries Series, bool Loser)? Source(ChampionshipSeries series, bool slotA)
    {
        var winner = AllSeries.FirstOrDefault(item => item.NextSeriesId == series.Id && item.NextSlotA == slotA);

        if (winner != null)
            return (winner, false);

        var loser = AllSeries.FirstOrDefault(item => item.LoserNextSeriesId == series.Id && item.LoserNextSlotA == slotA);

        return loser == null ? null : (loser, true);
    }

    public SeriesProgress Progress(ChampionshipSeries series)
    {
        return SeriesCalculator.Evaluate(series, StageOf(series).IsKnockout);
    }

    public ChampionshipSeriesStatus SeriesStatus(ChampionshipSeries series)
    {
        return ChampionshipSeriesStatuses.Of(series);
    }

    public List<ChampionshipStanding> Standings(ChampionshipStage stage, ChampionshipGroup group)
    {
        return ChampionshipStages.Standings(stage, group);
    }

    public int Qualifiers(ChampionshipStage stage)
    {
        return ChampionshipStages.Qualifiers(Championship, stage);
    }

    public List<ChampionshipSeries> Upcoming()
    {
        return AllSeries.Where(series => series is { Finished: false, ScheduledAtUtc: not null } && series.HasTeams).OrderBy(series => series.ScheduledAtUtc).Take(AppConsts.ChampionshipUpcomingSeries).ToList();
    }

    public List<ChampionshipSeries> Recent()
    {
        return AllSeries.Where(series => series is { Finished: true, Bye: false }).OrderByDescending(series => series.Games.Where(game => game.PlayedAtUtc != null).Select(game => game.PlayedAtUtc).DefaultIfEmpty().Max()).ThenByDescending(series => series.Id).Take(AppConsts.ChampionshipUpcomingSeries).ToList();
    }

    public ChampionshipTeam? MyTeam()
    {
        if (CurrentUser == null || !Championship.IsPublic || Championship.IsOver)
            return null;

        return Championship.Teams.FirstOrDefault(team => team.IsLeader(CurrentUser.Value));
    }

    public string? FlagUrl(int? teamId)
    {
        return ChampionshipLinks.FlagOf(Team(teamId));
    }

    public string? Rules(string culture)
    {
        var translated = culture.StartsWith(AppConsts.ChampionshipPortugueseCulture, StringComparison.OrdinalIgnoreCase) ? Championship.RulesPortuguese
            : culture.StartsWith(AppConsts.ChampionshipSpanishCulture, StringComparison.OrdinalIgnoreCase) ? Championship.RulesSpanish
            : null;

        return string.IsNullOrWhiteSpace(translated) ? Championship.Rules ?? Championship.RulesPortuguese ?? Championship.RulesSpanish : translated;
    }

    public List<ChampionshipCampaignOption> AllowedCampaigns => ChampionshipCampaignLists.Allowed(Championship, Campaigns.Values);

    public List<ChampionshipCampaignOption> PlayableCampaigns => ChampionshipCampaignLists.Playable(Championship, Campaigns.Values);

    public List<ChampionshipCampaignOption> AdminCampaigns
    {
        get
        {
            var chosen = AllSeries.SelectMany(series => series.Games.Select(game => game.CampaignId).Append(series.TeamAVetoCampaignId).Append(series.TeamBVetoCampaignId)).ToHashSet();

            return AllowedCampaigns.UnionBy(Campaigns.Values.Where(campaign => chosen.Contains(campaign.Id)), campaign => campaign.Id).OrderBy(campaign => campaign.Name).ToList();
        }
    }

    public List<ChampionshipCampaignOption> PickOptions(ChampionshipSeries series, ChampionshipGame game, int teamId)
    {
        return CampaignRules.ForPick(StageOf(series), series, game, teamId, AllowedCampaigns, AllSeries.SelectMany(item => item.Games));
    }

    public List<ChampionshipCampaignOption> VetoOptions(ChampionshipSeries series, bool teamA)
    {
        return CampaignRules.ForVeto(StageOf(series), series, teamA, AllowedCampaigns);
    }

    public string LogText(ChampionshipLog log, Func<string, object[], string> localize)
    {
        var values = (log.Values ?? string.Empty).Split(Core.AppConsts.ChampionshipLogValueSeparator, StringSplitOptions.None).Select(value => (object)(long.TryParse(value, out var id) && (Profiles.ContainsKey(id) || Names.ContainsKey(id)) ? PlayerName(id) : value)).ToArray();

        return localize(log.Text, log.Values == null ? [] : values);
    }
}
