namespace L4D2PlayStats.Hub.Core.Modules.Penalties.Helpers;

public static class PenaltyLadder
{
    /// <summary>
    ///     How many times in a row it happened, this one included. A time without it longer than the days to forget starts over.
    /// </summary>
    /// <param name="momentUtc">When it happened now.</param>
    /// <param name="earlierUtc">When it happened before, newest first.</param>
    /// <param name="daysToForget">The days without it that start over.</param>
    public static int Step(DateTime momentUtc, IEnumerable<DateTime> earlierUtc, int daysToForget)
    {
        var step = 1;
        var next = momentUtc;

        foreach (var previous in earlierUtc)
        {
            if (next - previous >= TimeSpan.FromDays(daysToForget))
                break;

            step++;
            next = previous;
        }

        return Math.Min(step, AppConsts.PenaltyLastStep);
    }
}
