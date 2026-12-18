using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

public class ChampionshipSettingsForm
{
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? VideosUrl { get; set; }
    public string? GameConfiguration { get; set; }
    public int PlayersPerGame { get; set; } = AppConsts.ChampionshipDefaultPlayersPerGame;
    public int RosterSize { get; set; } = AppConsts.ChampionshipDefaultPlayersPerGame;
    public int? MaxParticipants { get; set; }
    public bool Substitutes { get; set; }
    public bool JoinRequests { get; set; }
    public ChampionshipDraftMethod DraftMethod { get; set; }
    public bool CaptainsPaused { get; set; }
    public bool AutoLinkMatches { get; set; } = true;
    public int AutoLinkHours { get; set; } = AppConsts.ChampionshipDefaultAutoLinkHours;
    public int AutoCloseMinutes { get; set; } = AppConsts.ChampionshipDefaultAutoCloseMinutes;
    public bool PlayFinale { get; set; } = true;
    public DayOfWeek? SuggestedWeekday { get; set; }
    public int? SuggestedMinute { get; set; }
    public int NextGameBannerDays { get; set; } = AppConsts.ChampionshipDefaultNextGameBannerDays;
    public int BroadcastMinutesBefore { get; set; } = AppConsts.ChampionshipDefaultBroadcastMinutesBefore;
    public bool PickDeadlines { get; set; } = true;
    public int VetoHoursBefore { get; set; } = AppConsts.ChampionshipDefaultVetoHoursBefore;
    public int PickHoursBefore { get; set; } = AppConsts.ChampionshipDefaultPickHoursBefore;
    public List<int> CampaignIds { get; set; } = [];
    public DateTime? StartsOn { get; set; }
    public DateTime? EndsOn { get; set; }
}
