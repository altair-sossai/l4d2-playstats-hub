using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Community.Models;
using L4D2PlayStats.Hub.Core.Modules.Patents.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;

namespace L4D2PlayStats.Hub.Core.Modules.Community.Helpers;

public static class CommunityResults
{
    public static CommunityRankingEntryResult Entry(CommunityRankingRow row)
    {
        var entry = row.Entry;

        return new CommunityRankingEntryResult
        {
            Position = entry.Position,
            Player = PlayerResults.Reference(entry.CommunityId, entry.Name),
            Rating = Number(entry.Rating),
            Deviation = Number(entry.Deviation),
            Comparisons = entry.Comparisons,
            Wins = entry.Wins,
            Draws = entry.Draws,
            Losses = entry.Losses,
            Patent = row.Patent == null ? null : PatentResults.Patent(row.Patent)
        };
    }

    public static CommunityVoteEntryResult Vote(CommunityVoteFeedItem vote, bool showVoters)
    {
        return new CommunityVoteEntryResult
        {
            Id = vote.Id,
            Voter = showVoters ? PlayerResults.Reference(vote.VoterId, vote.VoterName) : null,
            Left = PlayerResults.Reference(vote.LeftPlayerId, vote.LeftName),
            Right = PlayerResults.Reference(vote.RightPlayerId, vote.RightName),
            Outcome = vote.Outcome,
            VotedAt = ResultDates.Utc(vote.CreatedAtUtc)
        };
    }

    private static decimal Number(double value)
    {
        return Math.Round((decimal)value, AppConsts.CommunityResultDecimals, MidpointRounding.AwayFromZero);
    }
}
