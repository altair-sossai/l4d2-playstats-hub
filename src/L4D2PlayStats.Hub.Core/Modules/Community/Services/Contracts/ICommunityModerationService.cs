namespace L4D2PlayStats.Hub.Core.Modules.Community.Services.Contracts;

public interface ICommunityModerationService
{
    Task<bool> RemoveVoteAsync(int voteId, CancellationToken cancellationToken = default);
}
