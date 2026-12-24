using System.Text;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Servers.Services;

public class GameServerService(HubDbContext dbContext, HubState hubState, IGameServerPresence presence, ILiveServerStore liveServerStore, IClock clock) : IGameServerService
{
    public Task<List<GameServer>> ListAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.GameServers.AsNoTracking().OrderBy(s => s.Name).ToListAsync(cancellationToken);
    }

    public Task<Page<GameServer>> PageAsync(int page, int size, CancellationToken cancellationToken = default)
    {
        return dbContext.GameServers.AsNoTracking().OrderBy(s => s.Name).ThenBy(s => s.Id).ToPageAsync(page, size, cancellationToken);
    }

    public Task<GameServer?> FindAsync(int id, CancellationToken cancellationToken = default)
    {
        return dbContext.GameServers.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public Task<GameServer?> FindAsync(string publicId, CancellationToken cancellationToken = default)
    {
        return dbContext.GameServers.FirstOrDefaultAsync(s => s.PublicId == publicId, cancellationToken);
    }

    public async Task<List<GameServer>> ListEnabledAsync(CancellationToken cancellationToken = default)
    {
        var servers = await ListAsync(cancellationToken);

        return [.. servers.Where(server => server.Enabled)];
    }

    public async Task<GameServer?> FindEnabledAsync(string publicId, CancellationToken cancellationToken = default)
    {
        var server = await FindAsync(publicId, cancellationToken);

        return server is { Enabled: true } ? server : null;
    }

    public async Task<GameServer?> FindEnabledAsync(int id, CancellationToken cancellationToken = default)
    {
        var server = await FindAsync(id, cancellationToken);

        return server is { Enabled: true } ? server : null;
    }

    public async Task<GameServerCredentials> CreateAsync(string name, string? address, CancellationToken cancellationToken = default)
    {
        var key = SecretGenerator.NewSecret(AppConsts.GameServerKeyBytes);

        var server = new GameServer
        {
            PublicId = await NewPublicIdAsync(name, cancellationToken),
            Name = name.Trim(),
            Address = Normalize(address),
            KeyHash = SecretGenerator.Hash(key),
            CreatedAtUtc = clock.UtcNow
        };

        dbContext.GameServers.Add(server);
        await dbContext.SaveChangesAsync(cancellationToken);
        hubState.DataChanged();

        return new GameServerCredentials(server, key);
    }

    public async Task<GameServer?> UpdateAsync(int id, string name, string? address, bool enabled, CancellationToken cancellationToken = default)
    {
        var server = await FindAsync(id, cancellationToken);
        if (server == null)
            return null;

        server.Name = name.Trim();
        server.Address = Normalize(address);
        server.Enabled = enabled;

        await dbContext.SaveChangesAsync(cancellationToken);
        hubState.DataChanged();

        return server;
    }

    public async Task<GameServer?> SetAlternativeAddressAsync(int id, string? alternativeAddress, CancellationToken cancellationToken = default)
    {
        var server = await FindAsync(id, cancellationToken);
        if (server == null)
            return null;

        server.AlternativeAddress = Normalize(alternativeAddress);

        await dbContext.SaveChangesAsync(cancellationToken);

        return server;
    }

    public async Task<GameServer?> SetDescriptionAsync(int id, string? description, CancellationToken cancellationToken = default)
    {
        var server = await FindAsync(id, cancellationToken);
        if (server == null)
            return null;

        server.Description = GameServerDescription.Normalize(description);

        await dbContext.SaveChangesAsync(cancellationToken);
        hubState.DataChanged();

        return server;
    }

    public async Task<GameServer?> SetBroadcastAccountAsync(int id, long? communityId, CancellationToken cancellationToken = default)
    {
        var server = await FindAsync(id, cancellationToken);
        if (server == null)
            return null;

        server.BroadcastCommunityId = communityId;

        await dbContext.SaveChangesAsync(cancellationToken);

        return server;
    }

    public async Task<GameServer?> SetBroadcastOptionsAsync(int id, ServerBroadcastOptions options, CancellationToken cancellationToken = default)
    {
        var server = await FindAsync(id, cancellationToken);
        if (server == null)
            return null;

        server.BroadcastEnabled = options.Enabled;
        server.BroadcastTitle = Normalize(options.Title);
        server.BroadcastPrivacy = options.Privacy;
        server.BroadcastMinimumPlayers = options.MinimumPlayers;
        server.BroadcastStartAfterSeconds = options.StartAfterSeconds;
        server.BroadcastStopAfterSeconds = options.StopAfterSeconds;
        server.BroadcastDelayInSeconds = options.DelayInSeconds;
        server.BroadcastVideoQuality = options.VideoQuality;
        server.BroadcastFramesPerSecond = options.FramesPerSecond;
        server.BroadcastVideoBitrateInKbps = options.VideoBitrateInKbps;

        await dbContext.SaveChangesAsync(cancellationToken);

        return server;
    }

    public async Task<GameServerCredentials?> RegenerateKeyAsync(int id, CancellationToken cancellationToken = default)
    {
        var server = await FindAsync(id, cancellationToken);
        if (server == null)
            return null;

        var key = SecretGenerator.NewSecret(AppConsts.GameServerKeyBytes);
        server.KeyHash = SecretGenerator.Hash(key);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new GameServerCredentials(server, key);
    }

    public async Task<GameServerCredentials?> RegenerateBroadcastKeyAsync(int id, CancellationToken cancellationToken = default)
    {
        var server = await FindAsync(id, cancellationToken);
        if (server == null)
            return null;

        var key = SecretGenerator.NewSecret(AppConsts.GameServerKeyBytes);
        server.BroadcastKeyHash = SecretGenerator.Hash(key);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new GameServerCredentials(server, key);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var server = await FindAsync(id, cancellationToken);
        if (server == null)
            return false;

        if (await dbContext.StatisticsFiles.AnyAsync(f => f.GameServerId == id, cancellationToken))
            return false;

        dbContext.GameServers.Remove(server);
        await dbContext.SaveChangesAsync(cancellationToken);
        presence.Forget(server);
        liveServerStore.Forget(server.Id);
        hubState.DataChanged();

        return true;
    }

    public async Task<GameServerAuthentication> AuthenticateAsync(string? token, CancellationToken cancellationToken = default)
    {
        var (authentication, publicId) = await CheckAsync(token, GameServerKey.Server, cancellationToken);

        if (authentication.Status == GameServerAuthenticationStatus.InvalidKey && publicId != null)
            presence.InvalidKey(publicId);

        if (authentication.Succeeded)
            presence.Seen(authentication.Server!.Id);

        return authentication;
    }

    public async Task<GameServerAuthentication> ValidateAsync(string? token, CancellationToken cancellationToken = default)
    {
        var (authentication, _) = await CheckAsync(token, GameServerKey.Server, cancellationToken);

        return authentication;
    }

    public async Task<GameServerAuthentication> AuthenticateBroadcastAsync(string? token, CancellationToken cancellationToken = default)
    {
        var (authentication, _) = await CheckAsync(token, GameServerKey.Broadcast, cancellationToken);

        return authentication;
    }

    private async Task<(GameServerAuthentication Authentication, string? PublicId)> CheckAsync(string? token, GameServerKey key, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token))
            return (new GameServerAuthentication(GameServerAuthenticationStatus.MissingToken, null), null);

        var segments = token.Trim().Split(AppConsts.GameServerTokenSeparator, 2);
        if (segments.Length != 2 || string.IsNullOrEmpty(segments[0]) || string.IsNullOrEmpty(segments[1]))
            return (new GameServerAuthentication(GameServerAuthenticationStatus.MissingToken, null), null);

        var publicId = segments[0];
        var server = await FindAsync(publicId, cancellationToken);
        if (server == null)
            return (new GameServerAuthentication(GameServerAuthenticationStatus.UnknownServer, null), publicId);

        var hash = key == GameServerKey.Broadcast ? server.BroadcastKeyHash : server.KeyHash;

        if (hash == null || !SecretGenerator.Matches(segments[1], hash))
            return (new GameServerAuthentication(GameServerAuthenticationStatus.InvalidKey, null), server.PublicId);

        if (!server.Enabled)
            return (new GameServerAuthentication(GameServerAuthenticationStatus.Disabled, server), server.PublicId);

        return (new GameServerAuthentication(GameServerAuthenticationStatus.Success, server), server.PublicId);
    }

    public async Task SignalAsync(GameServer server, GameServerSignal signal, CancellationToken cancellationToken = default)
    {
        if (!presence.Signal(server.Id, signal))
            return;

        server.LastSeenAtUtc = clock.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<string> NewPublicIdAsync(string name, CancellationToken cancellationToken)
    {
        var slug = Slug(name);
        var candidate = slug;
        var suffix = 2;

        while (await dbContext.GameServers.AnyAsync(s => s.PublicId == candidate, cancellationToken))
        {
            candidate = $"{slug}-{suffix}";
            suffix++;
        }

        return candidate;
    }

    private static string Slug(string name)
    {
        var builder = new StringBuilder();

        foreach (var character in name.Trim().ToLowerInvariant())
            if (character is >= 'a' and <= 'z' or >= '0' and <= '9')
                builder.Append(character);
            else if (builder.Length > 0 && builder[^1] != '-')
                builder.Append('-');

        var slug = builder.ToString().Trim('-');
        if (slug.Length > AppConsts.GameServerPublicIdMaxLength)
            slug = slug[..AppConsts.GameServerPublicIdMaxLength].Trim('-');

        return string.IsNullOrEmpty(slug) ? "server" : slug;
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
