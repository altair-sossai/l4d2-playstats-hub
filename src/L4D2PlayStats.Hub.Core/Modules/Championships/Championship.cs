using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships;

public class Championship
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string? Description { get; set; }
    public string? Rules { get; set; }
    public string? RulesPortuguese { get; set; }
    public string? RulesSpanish { get; set; }
    public ChampionshipStatus Status { get; set; }
    public string? VideosUrl { get; set; }
    public string? BannerImage { get; set; }
    public string? LogoImage { get; set; }
    public string? GalleryImages { get; set; }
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
    public bool TeamTagNames { get; set; }
    public int TeamTagMinutesBefore { get; set; } = AppConsts.ChampionshipDefaultTeamTagMinutesBefore;
    public int TeamTagHoursAfter { get; set; } = AppConsts.ChampionshipDefaultTeamTagHoursAfter;
    public DateTime? StartsOn { get; set; }
    public DateTime? EndsOn { get; set; }
    public bool AntiCheatRequired { get; set; }
    public bool PlayFinale { get; set; } = true;
    public int? ServerId { get; set; }
    public bool CloseSiteChat { get; set; } = true;
    public bool RestrictServerAccess { get; set; }
    public int ServerMinutesBefore { get; set; } = AppConsts.ChampionshipDefaultServerMinutesBefore;
    public int ServerHoursAfter { get; set; } = AppConsts.ChampionshipDefaultServerHoursAfter;
    public DayOfWeek? SuggestedWeekday { get; set; }
    public int? SuggestedMinute { get; set; }
    public int NextGameBannerDays { get; set; } = AppConsts.ChampionshipDefaultNextGameBannerDays;
    public int BroadcastMinutesBefore { get; set; } = AppConsts.ChampionshipDefaultBroadcastMinutesBefore;
    public bool PickDeadlines { get; set; } = true;
    public int VetoHoursBefore { get; set; } = AppConsts.ChampionshipDefaultVetoHoursBefore;
    public int PickHoursBefore { get; set; } = AppConsts.ChampionshipDefaultPickHoursBefore;
    public string? CancelReason { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public List<ChampionshipParticipant> Participants { get; set; } = [];
    public List<ChampionshipTeam> Teams { get; set; } = [];
    public List<ChampionshipStage> Stages { get; set; } = [];
    public List<ChampionshipDraftPick> DraftPicks { get; set; } = [];
    public List<ChampionshipCampaign> Campaigns { get; set; } = [];
    public List<ChampionshipBroadcast> Broadcasts { get; set; } = [];
    public List<ChampionshipStaffMember> Staff { get; set; } = [];
    public List<ChampionshipAntiCheatExemption> AntiCheatExemptions { get; set; } = [];

    public bool IsPublic => Status != ChampionshipStatus.Draft;

    public List<string> Gallery => ChampionshipGallery.Parse(GalleryImages);

    public ChampionshipImageSet Images => new(BannerImage, LogoImage, Gallery);

    public bool IsOver => Status is ChampionshipStatus.Finished or ChampionshipStatus.Cancelled;
}
