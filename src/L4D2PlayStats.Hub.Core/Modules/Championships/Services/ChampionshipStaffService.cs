using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services;

public class ChampionshipStaffService(HubDbContext dbContext, IClock clock, IChampionshipLogService log) : IChampionshipStaffService
{
    public async Task AddAsync(int championshipId, long communityId, ChampionshipStaffRole role, long? by, CancellationToken cancellationToken = default)
    {
        var championship = await LoadAsync(championshipId, cancellationToken);

        if (championship.Staff.Any(member => member.CommunityId == communityId))
            throw new ChampionshipException("The player is already in the staff of the championship.");

        if (championship.Staff.Count >= AppConsts.ChampionshipMaxStaff)
            throw new ChampionshipException("The staff of the championship is full. Remove someone before adding another person.");

        championship.Staff.Add(new ChampionshipStaffMember { CommunityId = communityId, Role = Role(role), AddedAtUtc = clock.UtcNow });
        championship.UpdatedAtUtc = clock.UtcNow;

        log.Add(championshipId, by, "Added {0} to the staff", communityId);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(int championshipId, int staffId, ChampionshipStaffRole role, long? by, CancellationToken cancellationToken = default)
    {
        var championship = await LoadAsync(championshipId, cancellationToken);
        var member = championship.Staff.FirstOrDefault(item => item.Id == staffId) ?? throw new ChampionshipException("The person was not found in the staff.");

        member.Role = Role(role);
        championship.UpdatedAtUtc = clock.UtcNow;

        log.Add(championshipId, by, "Changed the role of {0} in the staff", member.CommunityId);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(int championshipId, int staffId, long? by, CancellationToken cancellationToken = default)
    {
        var championship = await LoadAsync(championshipId, cancellationToken);
        var member = championship.Staff.FirstOrDefault(item => item.Id == staffId) ?? throw new ChampionshipException("The person was not found in the staff.");

        championship.Staff.Remove(member);
        dbContext.ChampionshipStaff.Remove(member);
        championship.UpdatedAtUtc = clock.UtcNow;

        log.Add(championshipId, by, "Removed {0} from the staff", member.CommunityId);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AddExemptionAsync(int championshipId, long communityId, long? by, CancellationToken cancellationToken = default)
    {
        var championship = await LoadAsync(championshipId, cancellationToken);

        if (championship.AntiCheatExemptions.Any(item => item.CommunityId == communityId))
            throw new ChampionshipException("The player is already exempt from the Anti-Cheat in this championship.");

        if (championship.AntiCheatExemptions.Count >= AppConsts.ChampionshipMaxAntiCheatExemptions)
            throw new ChampionshipException("The list of players exempt from the Anti-Cheat is full.");

        championship.AntiCheatExemptions.Add(new ChampionshipAntiCheatExemption { CommunityId = communityId, AddedAtUtc = clock.UtcNow });
        championship.UpdatedAtUtc = clock.UtcNow;

        log.Add(championshipId, by, "Exempted {0} from the Anti-Cheat", communityId);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveExemptionAsync(int championshipId, int exemptionId, long? by, CancellationToken cancellationToken = default)
    {
        var championship = await LoadAsync(championshipId, cancellationToken);
        var exemption = championship.AntiCheatExemptions.FirstOrDefault(item => item.Id == exemptionId) ?? throw new ChampionshipException("The player was not found in the list.");

        championship.AntiCheatExemptions.Remove(exemption);
        dbContext.ChampionshipAntiCheatExemptions.Remove(exemption);
        championship.UpdatedAtUtc = clock.UtcNow;

        log.Add(championshipId, by, "{0} must use the Anti-Cheat again", exemption.CommunityId);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<Championship> LoadAsync(int championshipId, CancellationToken cancellationToken)
    {
        return await dbContext.Championships
                   .Include(championship => championship.Staff)
                   .Include(championship => championship.AntiCheatExemptions)
                   .AsSplitQuery()
                   .FirstOrDefaultAsync(championship => championship.Id == championshipId, cancellationToken)
               ?? throw new ChampionshipException("The championship was not found.");
    }

    private static ChampionshipStaffRole Role(ChampionshipStaffRole role)
    {
        return Enum.IsDefined(role) ? role : throw new ChampionshipException("Choose the role of the person.");
    }
}
