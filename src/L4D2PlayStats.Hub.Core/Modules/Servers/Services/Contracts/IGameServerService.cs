using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;

public interface IGameServerService
{
    Task<List<GameServer>> ListAsync(CancellationToken cancellationToken = default);
    Task<Page<GameServer>> PageAsync(int page, int size, CancellationToken cancellationToken = default);
    Task<GameServer?> FindAsync(int id, CancellationToken cancellationToken = default);
    Task<GameServer?> FindAsync(string publicId, CancellationToken cancellationToken = default);
    Task<List<GameServer>> ListEnabledAsync(CancellationToken cancellationToken = default);
    Task<GameServer?> FindEnabledAsync(string publicId, CancellationToken cancellationToken = default);
    Task<GameServer?> FindEnabledAsync(int id, CancellationToken cancellationToken = default);
    Task<GameServerCredentials> CreateAsync(string name, string? address, CancellationToken cancellationToken = default);
    Task<GameServer?> UpdateAsync(int id, string name, string? address, bool enabled, CancellationToken cancellationToken = default);
    Task<GameServer?> SetAlternativeAddressAsync(int id, string? alternativeAddress, CancellationToken cancellationToken = default);
    Task<GameServer?> SetDescriptionAsync(int id, string? description, CancellationToken cancellationToken = default);
    Task<GameServer?> SetBroadcastAccountAsync(int id, long? communityId, CancellationToken cancellationToken = default);
    Task<GameServer?> SetBroadcastOptionsAsync(int id, ServerBroadcastOptions options, CancellationToken cancellationToken = default);
    Task<GameServerCredentials?> RegenerateKeyAsync(int id, CancellationToken cancellationToken = default);
    Task<GameServerCredentials?> RegenerateBroadcastKeyAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<GameServerAuthentication> AuthenticateAsync(string? token, CancellationToken cancellationToken = default);
    Task<GameServerAuthentication> ValidateAsync(string? token, CancellationToken cancellationToken = default);
    Task<GameServerAuthentication> AuthenticateBroadcastAsync(string? token, CancellationToken cancellationToken = default);
    Task SignalAsync(GameServer server, GameServerSignal signal, CancellationToken cancellationToken = default);
}
