using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Enums;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Models;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Enums;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Models;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Administrators.Services;

public class AdministratorService(HubDbContext dbContext, IClock clock, INotificationService notifications) : IAdministratorService
{
    public Task<bool> IsAdministratorAsync(long communityId, CancellationToken cancellationToken = default)
    {
        return dbContext.Administrators.AnyAsync(a => a.CommunityId == communityId && a.SiteAccess, cancellationToken);
    }

    public Task<bool> AnySiteAdministratorAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.Administrators.AnyAsync(a => a.SiteAccess, cancellationToken);
    }

    public Task<List<Administrator>> ListAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.Administrators.AsNoTracking().OrderBy(a => a.AddedAtUtc).ThenBy(a => a.CommunityId).ToListAsync(cancellationToken);
    }

    public Task<Page<Administrator>> PageAsync(AdministratorListFilter filter, int page, int size, CancellationToken cancellationToken = default)
    {
        return dbContext.Administrators.AsNoTracking().Filter(filter).OrderBy(a => a.AddedAtUtc).ThenBy(a => a.CommunityId).ToPageAsync(page, size, cancellationToken);
    }

    public Task<List<Administrator>> ServerAdministratorsAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.Administrators.AsNoTracking().Filter(AdministratorListFilter.Servers).OrderBy(a => a.CommunityId).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(long communityId, string? name, CancellationToken cancellationToken = default)
    {
        var administrator = await FindOrAddAsync(communityId, cancellationToken);

        Apply(administrator, true, administrator.ServerFlags, administrator.ServerImmunity);
        Rename(administrator, name);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<AdministratorSaveResult> SaveAsync(AdministratorChange change, AdministratorActor actor, CancellationToken cancellationToken = default)
    {
        if (!SteamIds.IsValid(change.CommunityId))
            return AdministratorSaveResult.InvalidPlayer;

        var flags = change.ServerFlags == null ? null : AdminFlags.Normalize(change.ServerFlags);

        if ((change.ServerFlags != null && flags == null) || !AdminFlags.IsValidImmunity(change.ServerImmunity))
            return AdministratorSaveResult.InvalidFlags;

        if (!change.SiteAccess && flags == null)
            return AdministratorSaveResult.NoAccess;

        var existing = await dbContext.Administrators.FirstOrDefaultAsync(a => a.CommunityId == change.CommunityId, cancellationToken);

        if (existing is { SiteAccess: true } && !change.SiteAccess && !await OtherSiteAdministratorAsync(change.CommunityId, cancellationToken))
            return AdministratorSaveResult.LastSiteAdministrator;

        var administrator = existing ?? Add(change.CommunityId);

        Apply(administrator, change.SiteAccess, flags, change.ServerImmunity);
        Rename(administrator, change.Name);
        Updated(administrator, actor);

        await dbContext.SaveChangesAsync(cancellationToken);

        return AdministratorSaveResult.Saved;
    }

    public async Task<bool> RemoveAsync(long communityId, CancellationToken cancellationToken = default)
    {
        var administrator = await dbContext.Administrators.FirstOrDefaultAsync(a => a.CommunityId == communityId, cancellationToken);

        if (administrator == null || (administrator.SiteAccess && !await OtherSiteAdministratorAsync(communityId, cancellationToken)))
            return false;

        if (administrator.ServerFlags != null)
            notifications.Send(communityId, new NotificationMessage(NotificationTopic.Administration, "You are no longer an administrator of the game servers.", null));

        dbContext.Administrators.Remove(administrator);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<AdministratorImport> ImportAsync(string? text, AdministratorActor actor, CancellationToken cancellationToken = default)
    {
        var file = AdministratorFileParser.Parse(text);
        var ids = file.Administrators.Select(item => item.CommunityId).ToList();
        var existing = await dbContext.Administrators.Where(a => ids.Contains(a.CommunityId)).ToDictionaryAsync(a => a.CommunityId, cancellationToken);
        var added = 0;
        var updated = 0;
        var unchanged = 0;

        foreach (var imported in file.Administrators)
        {
            if (existing.TryGetValue(imported.CommunityId, out var administrator) && administrator.ServerFlags == imported.Flags && administrator.ServerImmunity == imported.Immunity)
            {
                unchanged++;
                continue;
            }

            if (administrator == null)
            {
                administrator = Add(imported.CommunityId);
                added++;
            }
            else
                updated++;

            Apply(administrator, administrator.SiteAccess, imported.Flags, imported.Immunity);

            if (administrator.Name == null)
                Rename(administrator, imported.Name);

            Updated(administrator, actor);
        }

        if (added + updated > 0)
            await dbContext.SaveChangesAsync(cancellationToken);

        return new AdministratorImport(added, updated, unchanged, file.Invalid);
    }

    private async Task<Administrator> FindOrAddAsync(long communityId, CancellationToken cancellationToken)
    {
        return await dbContext.Administrators.FirstOrDefaultAsync(a => a.CommunityId == communityId, cancellationToken) ?? Add(communityId);
    }

    private Administrator Add(long communityId)
    {
        var administrator = new Administrator { CommunityId = communityId, AddedAtUtc = clock.UtcNow };

        dbContext.Administrators.Add(administrator);

        return administrator;
    }

    private Task<bool> OtherSiteAdministratorAsync(long communityId, CancellationToken cancellationToken)
    {
        return dbContext.Administrators.AnyAsync(a => a.SiteAccess && a.CommunityId != communityId, cancellationToken);
    }

    private void Apply(Administrator administrator, bool siteAccess, string? serverFlags, int serverImmunity)
    {
        if (siteAccess && !administrator.SiteAccess)
            notifications.Send(administrator.CommunityId, new NotificationMessage(NotificationTopic.Administration, "You are an administrator of the site now.", AppConsts.AdministrationPath));

        if (serverFlags != null && administrator.ServerFlags == null)
            notifications.Send(administrator.CommunityId, new NotificationMessage(NotificationTopic.Administration, "You are an administrator of the game servers now.", null));

        if (serverFlags == null && administrator.ServerFlags != null)
            notifications.Send(administrator.CommunityId, new NotificationMessage(NotificationTopic.Administration, "You are no longer an administrator of the game servers.", null));

        administrator.SiteAccess = siteAccess;
        administrator.ServerFlags = serverFlags;
        administrator.ServerImmunity = serverFlags == null ? 0 : serverImmunity;
    }

    private static void Rename(Administrator administrator, string? name)
    {
        var clipped = Text.Clip(name, AppConsts.PlayerNameColumnMaxLength);

        if (clipped != null)
            administrator.Name = clipped;
    }

    private void Updated(Administrator administrator, AdministratorActor actor)
    {
        administrator.UpdatedAtUtc = clock.UtcNow;
        administrator.UpdatedByCommunityId = actor.CommunityId;
        administrator.UpdatedByName = Text.Clip(actor.Name, AppConsts.PlayerNameColumnMaxLength);
    }
}
