using L4D2PlayStats.Hub.Core.Infrastructure.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Community.Models;

public class CommunityVotesPage
{
    public required Page<CommunityVoteFeedItem> Votes { get; init; }
    public required bool ShowVoters { get; init; }
    public long? VoterId { get; init; }
    public string? VoterName { get; init; }
    public long? PlayerId { get; init; }
    public string? PlayerName { get; init; }
    public CommunityRating? PlayerRating { get; init; }
    public required IReadOnlyList<CommunityVoteParticipant> Participants { get; init; }
}
