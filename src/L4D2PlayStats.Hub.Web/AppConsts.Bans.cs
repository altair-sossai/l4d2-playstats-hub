namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string BansUrl = "/bans";
    public const int BanScopesShown = 3;
    public const int BanScopesShownOnPhone = 1;
    public const string BansBannedTab = "banned";
    public const string BansAdminUrl = "/admin/bans";
    public const string BansApiRoute = "api/bans";
    public const int BansPageSize = 20;
    public const int BansPublicPageSize = 25;
    public const string BansActiveTab = "active";
    public const string BansEndedTab = "ended";
    public const string BansAlertsTab = "alerts";
    public const string BansEndedPageQuery = "endedPage";
    public const string BansAlertsPageQuery = "alertsPage";
    public const string BansScopeQuery = "blocks";
    public const string BansAddQuery = "add";
    public const string BanPermanentDuration = "0";
    public const string BanCustomDuration = "custom";
    public const string BanVoteCommand = "sm_voteban";
    public static readonly int[] BanDurationsInMinutes = [60, 1440, 4320, 10080, 20160, 43200, 129600, 525600];
    public const string BanSavedTempData = "BanSaved";
    public const string BanLiftedTempData = "BanLifted";
    public const string BanAlertIgnoredTempData = "BanAlertIgnored";
    public const string BansImportedTempData = "BansImported";
    public const string BanAlreadyActiveMessage = "Another active ban of this player already blocks part of what you chose. Edit that ban on the list instead.";
    public const string BanInvalidEndMessage = "Choose when the ban ends: a date in the future, or permanent.";
    public const string BanNotFoundMessage = "This ban is no longer active.";
    public const string BanInvalidScopesMessage = "Choose what the ban blocks.";
    public const string BanRequestsRefusedTempData = "BanRequestsRefused";
    public const string BanBlockedRefusal = "The administration blocked you from asking for bans.";
    public const string BanAlertNotFoundMessage = "This alert was already handled.";
    public const string BanBadRequestMessage = "A valid player is required";
    public const string BanDateFormat = "yyyy-MM-dd HH:mm";
}
