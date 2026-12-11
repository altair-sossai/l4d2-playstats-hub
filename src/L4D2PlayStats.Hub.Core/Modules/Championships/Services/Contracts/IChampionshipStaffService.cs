using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;

public interface IChampionshipStaffService
{
    Task AddAsync(int championshipId, long communityId, ChampionshipStaffRole role, long? by, CancellationToken cancellationToken = default);
    Task UpdateAsync(int championshipId, int staffId, ChampionshipStaffRole role, long? by, CancellationToken cancellationToken = default);
    Task RemoveAsync(int championshipId, int staffId, long? by, CancellationToken cancellationToken = default);
    Task AddExemptionAsync(int championshipId, long communityId, long? by, CancellationToken cancellationToken = default);
    Task RemoveExemptionAsync(int championshipId, int exemptionId, long? by, CancellationToken cancellationToken = default);
}
