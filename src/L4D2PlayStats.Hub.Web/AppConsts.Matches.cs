namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string MatchesUrl = Core.AppConsts.MatchesPath;
    public const string MatchSeasonQuery = "season";
    public const string MatchYearQuery = "year";
    public const string MatchServerQuery = "server";
    public const int MatchChartMapNameLength = 16;
    public const string MatchElapsedFormat = @"hh\:mm\:ss";
    public const string MatchChartSuccessColor = "rgba(40, 167, 69, 1)";
    public const string MatchChartDangerColor = "rgba(220, 53, 69, 1)";
    public const string MatchChartTransparentColor = "rgba(0, 0, 0, 0)";
    public const string MatchChartLightFontColor = "#222222";
    public const string MatchChartDarkFontColor = "#c8c8c8";
    public const string CampaignImagesFolder = "imgs/campaigns";
    public const string CampaignImageExtension = ".jpg";
    public const string NoCampaignImage = "no-image";
    public const int MinScore = 0;

    public const string StatisticsApiRoute = "api/statistics";
    public const string ReplacedPlayerRequiredMessage = "Choose the player to replace.";
    public const string ReplacementPlayerRequiredMessage = "Choose the new player.";
    public const string ReplacementPlaceRequiredMessage = "Choose the round half and the side of the player.";
    public const string ReplacementSamePlayerMessage = "Choose a different player.";
    public const string ReplacementFileNotFoundMessage = "The map was not found. Reload the page and try again.";
    public const string ReplacementUnreadableFileMessage = "The statistics file of this map could not be read.";
    public const string ReplacementNotInHalfMessage = "The player is no longer in this round half. Reload the page and try again.";
    public const string ReplacementAlreadyInHalfMessage = "The chosen player is already in this round half, on the same side.";
    public const string ReplacementOtherTeamMessage = "The chosen player played this map for the other team.";

    public const string MatchesAdminUrl = "/admin/matches";
    public const string MatchDeletedTempData = "MatchDeleted";
    public const string MatchDeletedMessage = "The match was deleted. The ranking is calculated again.";
    public const string MapDeletedMessage = "The map was deleted. The match and the ranking are calculated again.";
    public const string MatchDeletionNotFoundMessage = "The match was not found. Reload the page and try again.";
    public const string MapDeletionNotFoundMessage = "The map was not found. Reload the page and try again.";
    public const string MatchDeletionChampionshipMessage = "This match is the result of a championship game. In the administration of the championship, set that game to Not played yet or type its result, then delete the match.";
}
