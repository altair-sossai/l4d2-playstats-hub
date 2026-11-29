using System.Linq.Expressions;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Extensions;

public static class MatchPlayerQueryExtensions
{
    private static readonly Expression<Func<MatchPlayer, bool>> Played = p => p.TeamA || p.TeamB || p.Win || p.Loss || p.Draws > 0 || p.RageQuits > 0;

    public static IQueryable<MatchPlayer> TookPart(this IQueryable<MatchPlayer> query)
    {
        return query.Where(Played);
    }
}
