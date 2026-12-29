namespace L4D2PlayStats.Hub.Core;

public static partial class AppConsts
{
    public const int BanReportReasonMaxLength = 2000;
    public const int BanReportDecisionMaxLength = 300;
    public const int DefaultBanReportOpenPerPlayer = 2;
    public const int BanReportMaxOpenPerPlayer = 50;
    public const int DefaultBanReportMinimumMatchesToVote = 1;
    public const int DefaultBanReportDaysBetween = 30;
    public const int BanReportMaxDaysBetween = 3650;
    public const int DefaultBanReportVotingHours = 72;
    public const int BanReportMaxVotingHours = 720;
    public const int DefaultBanReportMinimumVotes = 10;
    public const int DefaultBanReportMinimumPercent = 60;
    public const int BanReportMaxPercent = 100;
    public const string BanReportPathFormat = "/bans/requests/{0}";
    public const string BanReportPausedMessage = "The requests for a ban are paused right now.";
    public const string BanReportBlockedMessage = "The administration blocked you from asking for bans.";
    public const string BanReportLimitMessage = "You already have the maximum number of open requests. Wait for an answer or cancel one of them.";
    public const string BanReportTooFewMatchesMessage = "You need to play more matches before you can ask for a ban.";
    public const string BanReportInvalidPlayerMessage = "Choose the player you want to report.";
    public const string BanReportSelfMessage = "You cannot ask for your own ban.";
    public const string BanReportAlreadyOpenMessage = "There is already an open request about this player.";
    public const string BanReportNeverPlayedMessage = "You can only ask for the ban of a player you have played with or against.";
    public const string BanReportAlreadyBannedMessage = "This player is already banned.";
    public const string BanReportTooSoonMessage = "A request about this player was closed recently. Wait some days before asking again.";
    public const string BanReportReasonMessage = "Write the reason of your request.";
    public const string BanReportClipMessage = "Choose a clip that shows the player: one of yours, or one shown to everyone.";
    public const string BanReportNotFoundMessage = "The request was not found.";
    public const string BanReportClosedMessage = "The request was already answered.";
    public const string BanReportNothingToCancelMessage = "There is no request to cancel.";
    public const string BanReportOwnDecisionMessage = "You cannot decide a request about yourself.";
    public const string BanReportRefusalMessage = "Write why the request is refused.";
    public const string BanReportScopesMessage = "Choose what the ban blocks.";
    public const string BanReportEndMessage = "Choose when the ban ends: a date in the future, or permanent.";
    public const string BanReportHoursMessage = "Choose how many hours the vote lasts.";
    public const string BanReportNotReopenMessage = "This vote cannot be opened again.";
    public const string BanReportNotVotingMessage = "This request is not open for votes.";
    public const string BanReportVotesPausedMessage = "The votes on bans are paused right now.";
    public const string BanReportAccusedVoteMessage = "You cannot vote on a request about yourself.";
    public const string BanReportBannedVoteMessage = "You cannot vote on bans.";
    public const string BanReportVoteTooFewMatchesMessage = "You need to play more matches before you can vote on bans.";
    public const string BanReportVoteAnnulledMessage = "The administration annulled your vote.";
    public const string BanReportVoteNotFoundMessage = "The vote was not found.";
}
