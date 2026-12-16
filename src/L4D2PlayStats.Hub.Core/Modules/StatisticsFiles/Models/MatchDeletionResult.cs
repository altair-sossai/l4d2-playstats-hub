namespace L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Models;

public enum MatchDeletionError
{
    NotFound,
    ChampionshipGame
}

// MatchId is the match the other maps still belong to after a map is deleted, so the page can go back to it; it is
// null when the whole match is deleted or nothing is left of it.
public record MatchDeletionResult(MatchDeletionError? Error, int? MatchId = null)
{
    public bool Deleted => Error == null;

    public static MatchDeletionResult Failed(MatchDeletionError error)
    {
        return new MatchDeletionResult(error);
    }
}
