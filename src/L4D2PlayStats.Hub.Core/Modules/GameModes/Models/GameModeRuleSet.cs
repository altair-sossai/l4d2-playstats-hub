namespace L4D2PlayStats.Hub.Core.Modules.GameModes.Models;

public class GameModeRuleSet(IReadOnlyList<GameModeRule> rules)
{
    private readonly List<GameModeRule> _rules = [.. rules.OrderBy(r => r.Priority).ThenBy(r => r.Id)];

    public GameModeRule? Find(string? configurationName, int teamSize)
    {
        return _rules.FirstOrDefault(rule => rule.Matches(configurationName, teamSize));
    }

    public bool CountsForRanking(string? configurationName, int teamSize, IReadOnlyCollection<TimeSpan?> mapDurations)
    {
        var rule = Find(configurationName, teamSize);
        if (rule is not { CountsForRanking: true })
            return false;

        // A map without its times, from a file that did not record them, counts: nothing says it was too short.
        var minimumDuration = TimeSpan.FromMinutes(rule.MinimumMapMinutes);
        var maps = mapDurations.Count(duration => duration == null || duration >= minimumDuration);

        return maps >= rule.MinimumMaps;
    }
}
