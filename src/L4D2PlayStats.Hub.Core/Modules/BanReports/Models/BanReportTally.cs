namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

public record BanReportTally(int Yes, int No, int Annulled = 0)
{
    public int Total => Yes + No;
    public int YesPercent => Total == 0 ? 0 : (int)Math.Round(Yes * 100m / Total, MidpointRounding.AwayFromZero);
    public int NoPercent => Total == 0 ? 0 : AppConsts.BanReportMaxPercent - YesPercent;

    public bool Approves(int minimumVotes, int minimumPercent)
    {
        return Total >= minimumVotes && Yes * AppConsts.BanReportMaxPercent >= minimumPercent * Total;
    }
}
