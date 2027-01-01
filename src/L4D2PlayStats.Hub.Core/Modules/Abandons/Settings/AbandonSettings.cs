using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Settings;

namespace L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;

public class AbandonSettings : PenaltySettings
{
    public PenaltyMode Mode { get; set; }
    public int MinutesToReturn { get; set; } = AppConsts.DefaultAbandonMinutesToReturn;
    public int MinutesToReturnAfterConnectionLoss { get; set; } = AppConsts.DefaultAbandonMinutesToReturnAfterConnectionLoss;
    public int EndMatchPercentage { get; set; } = AppConsts.DefaultAbandonEndMatchPercentage;

    public override void Normalize()
    {
        base.Normalize();

        MinutesToReturn = Math.Clamp(MinutesToReturn, 1, AppConsts.AbandonLongestReturnInMinutes);
        MinutesToReturnAfterConnectionLoss = Math.Clamp(MinutesToReturnAfterConnectionLoss, MinutesToReturn, AppConsts.AbandonLongestReturnInMinutes);
        EndMatchPercentage = Math.Clamp(EndMatchPercentage, AppConsts.AbandonSmallestEndMatchPercentage, 100);
    }
}
