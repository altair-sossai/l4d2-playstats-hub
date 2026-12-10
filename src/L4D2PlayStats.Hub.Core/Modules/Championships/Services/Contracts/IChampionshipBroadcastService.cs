namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;

public interface IChampionshipBroadcastService
{
    Task AddAsync(int championshipId, string? title, string? url, long? addedBy, CancellationToken cancellationToken = default);
    Task UpdateAsync(int championshipId, int broadcastId, string? title, string? url, long? updatedBy, CancellationToken cancellationToken = default);
    Task MoveAsync(int championshipId, int broadcastId, bool up, long? movedBy, CancellationToken cancellationToken = default);
    Task DeleteAsync(int championshipId, int broadcastId, long? deletedBy, CancellationToken cancellationToken = default);
}
