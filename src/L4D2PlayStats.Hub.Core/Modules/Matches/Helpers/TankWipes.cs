using ParsedStatistics = L4D2PlayStats.Statistics;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;

public static class TankWipes
{
    public static Dictionary<long, int> Count(IEnumerable<ParsedStatistics> statistics)
    {
        var counts = new Dictionary<long, int>();

        foreach (var half in statistics.SelectMany(file => file.Halves))
        {
            if (!long.TryParse(half.TankWipe?.CommunityId, out var communityId))
                continue;

            counts[communityId] = counts.GetValueOrDefault(communityId) + 1;
        }

        return counts;
    }
}
