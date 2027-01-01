using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Penalties.Services.Contracts;

public interface IPenaltyService
{
    Task ApplyAsync(PenaltyOrder order, BanActor actor, CancellationToken cancellationToken = default);
    Task RevokeAsync(PenaltySource source, string? reason, BanActor actor, CancellationToken cancellationToken = default);
}
