using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Enums;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Administrators.Services.Contracts;

public interface IAdministratorService
{
    Task<bool> IsAdministratorAsync(long communityId, CancellationToken cancellationToken = default);
    Task<bool> AnySiteAdministratorAsync(CancellationToken cancellationToken = default);
    Task<List<Administrator>> ListAsync(CancellationToken cancellationToken = default);
    Task<Page<Administrator>> PageAsync(AdministratorListFilter filter, int page, int size, CancellationToken cancellationToken = default);
    Task<List<Administrator>> ServerAdministratorsAsync(CancellationToken cancellationToken = default);
    Task AddAsync(long communityId, string? name, CancellationToken cancellationToken = default);
    Task<AdministratorSaveResult> SaveAsync(AdministratorChange change, AdministratorActor actor, CancellationToken cancellationToken = default);
    Task<bool> RemoveAsync(long communityId, CancellationToken cancellationToken = default);
    Task<AdministratorImport> ImportAsync(string? text, AdministratorActor actor, CancellationToken cancellationToken = default);
}
