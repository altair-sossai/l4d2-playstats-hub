using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Penalties.Settings;

/// <summary>
///     The punishments of a rule that costs more each time, until the last step.
/// </summary>
public abstract class PenaltySettings : INormalizable
{
    public int FirstPoints { get; set; } = AppConsts.DefaultPenaltyFirstPoints;
    public int SecondPoints { get; set; } = AppConsts.DefaultPenaltySecondPoints;
    public int ThirdPoints { get; set; } = AppConsts.DefaultPenaltyThirdPoints;
    public int FirstBanInHours { get; set; } = AppConsts.DefaultPenaltyFirstBanInHours;
    public int SecondBanInHours { get; set; } = AppConsts.DefaultPenaltySecondBanInHours;
    public int ThirdBanInHours { get; set; } = AppConsts.DefaultPenaltyThirdBanInHours;
    public int DaysToForget { get; set; } = AppConsts.DefaultPenaltyDaysToForget;

    public Penalty Penalty(int step)
    {
        return step switch
        {
            1 => new Penalty(step, FirstPoints, FirstBanInHours),
            2 => new Penalty(step, SecondPoints, SecondBanInHours),
            _ => new Penalty(AppConsts.PenaltyLastStep, ThirdPoints, ThirdBanInHours)
        };
    }

    public virtual void Normalize()
    {
        FirstPoints = Math.Clamp(FirstPoints, 0, AppConsts.MaxScore);
        SecondPoints = Math.Clamp(SecondPoints, 0, AppConsts.MaxScore);
        ThirdPoints = Math.Clamp(ThirdPoints, 0, AppConsts.MaxScore);
        FirstBanInHours = Math.Clamp(FirstBanInHours, 0, AppConsts.PenaltyLongestBanInHours);
        SecondBanInHours = Math.Clamp(SecondBanInHours, 0, AppConsts.PenaltyLongestBanInHours);
        ThirdBanInHours = Math.Clamp(ThirdBanInHours, 0, AppConsts.PenaltyLongestBanInHours);
        DaysToForget = Math.Clamp(DaysToForget, 1, AppConsts.PenaltyLongestDaysToForget);
    }
}
