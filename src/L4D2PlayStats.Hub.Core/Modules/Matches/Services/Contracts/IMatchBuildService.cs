namespace L4D2PlayStats.Hub.Core.Modules.Matches.Services.Contracts;

public interface IMatchBuildService
{
    Task RebuildAroundAsync(int gameServerId, int seasonId, DateTime fileDate, CancellationToken cancellationToken = default);
    Task DeleteFilesAsync(IReadOnlyCollection<int> fileIds, CancellationToken cancellationToken = default);
    Task<int> RebuildAllAsync(CancellationToken cancellationToken = default);
    Task<int> BackfillTankWipesAsync(CancellationToken cancellationToken = default);
}
