using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Modules.Community.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Community.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Community.Services;

public class CommunityModerationService(HubDbContext dbContext, HubState hubState, ICommunityRatingService ratingService) : ICommunityModerationService
{
    public async Task<bool> RemoveVoteAsync(int voteId, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var vote = await dbContext.Set<CommunityVote>().FirstOrDefaultAsync(v => v.Id == voteId, cancellationToken);

            if (vote == null)
                return false;

            dbContext.Remove(vote);

            await dbContext.SaveChangesAsync(cancellationToken);

            if (vote.Outcome.IsJudgement())
            {
                await ratingService.RecalculateAsync(null, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }

        hubState.CommunityChanged();

        return true;
    }
}
