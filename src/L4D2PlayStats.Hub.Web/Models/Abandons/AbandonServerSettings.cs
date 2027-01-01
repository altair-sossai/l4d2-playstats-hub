using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;

namespace L4D2PlayStats.Hub.Web.Models.Abandons;

public class AbandonServerSettings(AbandonSettings settings)
{
    public bool Applies { get; } = settings.Mode == PenaltyMode.Apply;
    public int MinutesToReturn { get; } = settings.MinutesToReturn;
    public int MinutesToReturnAfterConnectionLoss { get; } = settings.MinutesToReturnAfterConnectionLoss;
    public int EndMatchPercentage { get; } = settings.EndMatchPercentage;
}
