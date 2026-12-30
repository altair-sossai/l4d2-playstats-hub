using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Enums;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;

public class AbandonSettings : INormalizable
{
    public AbandonMode Mode { get; set; }
    public int MinutesToReturn { get; set; } = AppConsts.DefaultAbandonMinutesToReturn;
    public int MinutesToReturnAfterConnectionLoss { get; set; } = AppConsts.DefaultAbandonMinutesToReturnAfterConnectionLoss;
    public int FirstPoints { get; set; } = AppConsts.DefaultAbandonFirstPoints;
    public int SecondPoints { get; set; } = AppConsts.DefaultAbandonSecondPoints;
    public int ThirdPoints { get; set; } = AppConsts.DefaultAbandonThirdPoints;
    public int FirstBanInHours { get; set; } = AppConsts.DefaultAbandonFirstBanInHours;
    public int SecondBanInHours { get; set; } = AppConsts.DefaultAbandonSecondBanInHours;
    public int ThirdBanInHours { get; set; } = AppConsts.DefaultAbandonThirdBanInHours;
    public int DaysToForget { get; set; } = AppConsts.DefaultAbandonDaysToForget;
    public int EndMatchPercentage { get; set; } = AppConsts.DefaultAbandonEndMatchPercentage;

    public AbandonPenalty Penalty(int step)
    {
        return step switch
        {
            1 => new AbandonPenalty(step, FirstPoints, FirstBanInHours),
            2 => new AbandonPenalty(step, SecondPoints, SecondBanInHours),
            _ => new AbandonPenalty(AppConsts.AbandonLastStep, ThirdPoints, ThirdBanInHours)
        };
    }

    public void Normalize()
    {
        MinutesToReturn = Math.Clamp(MinutesToReturn, 1, AppConsts.AbandonLongestReturnInMinutes);
        MinutesToReturnAfterConnectionLoss = Math.Clamp(MinutesToReturnAfterConnectionLoss, MinutesToReturn, AppConsts.AbandonLongestReturnInMinutes);
        FirstPoints = Math.Clamp(FirstPoints, 0, AppConsts.MaxScore);
        SecondPoints = Math.Clamp(SecondPoints, 0, AppConsts.MaxScore);
        ThirdPoints = Math.Clamp(ThirdPoints, 0, AppConsts.MaxScore);
        FirstBanInHours = Math.Clamp(FirstBanInHours, 0, AppConsts.AbandonLongestBanInHours);
        SecondBanInHours = Math.Clamp(SecondBanInHours, 0, AppConsts.AbandonLongestBanInHours);
        ThirdBanInHours = Math.Clamp(ThirdBanInHours, 0, AppConsts.AbandonLongestBanInHours);
        DaysToForget = Math.Clamp(DaysToForget, 1, AppConsts.AbandonLongestDaysToForget);
        EndMatchPercentage = Math.Clamp(EndMatchPercentage, AppConsts.AbandonSmallestEndMatchPercentage, 100);
    }
}
