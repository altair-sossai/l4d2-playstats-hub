using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Settings;

public class BanReportSettings : INormalizable
{
    public int OpenPerPlayer { get; set; } = AppConsts.DefaultBanReportOpenPerPlayer;
    public int MinimumMatchesToAsk { get; set; }
    public int DaysBetween { get; set; } = AppConsts.DefaultBanReportDaysBetween;
    public int MinimumMatchesToVote { get; set; } = AppConsts.DefaultBanReportMinimumMatchesToVote;
    public int VotingHours { get; set; } = AppConsts.DefaultBanReportVotingHours;
    public int MinimumVotes { get; set; } = AppConsts.DefaultBanReportMinimumVotes;
    public int MinimumPercent { get; set; } = AppConsts.DefaultBanReportMinimumPercent;
    public bool EndsAtMinimumVotes { get; set; }
    public bool ShowVoterNames { get; set; } = true;

    public void Normalize()
    {
        OpenPerPlayer = Math.Clamp(OpenPerPlayer, 1, AppConsts.BanReportMaxOpenPerPlayer);
        MinimumMatchesToAsk = Math.Max(0, MinimumMatchesToAsk);
        DaysBetween = Math.Clamp(DaysBetween, 0, AppConsts.BanReportMaxDaysBetween);
        MinimumMatchesToVote = Math.Max(0, MinimumMatchesToVote);
        VotingHours = Math.Clamp(VotingHours, 1, AppConsts.BanReportMaxVotingHours);
        MinimumVotes = Math.Max(1, MinimumVotes);
        MinimumPercent = Math.Clamp(MinimumPercent, 1, AppConsts.BanReportMaxPercent);
    }
}
