using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Roles.Write;

public sealed class RoleWriteService(
    AccountsDbContext dbContext,
    ICurrentApp currentApp) : IRoleWriteService, IPersistenceService
{
    public async Task AddAsync(
        Role role,
        CancellationToken ct = default)
    {
        await dbContext.Roles.AddAsync(role, ct);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task RenameAsync(
        Guid id,
        string name,
        string? description,
        CancellationToken ct = default)
    {
        await UpdateAsync(
            id,
            role =>
            {
                role.Rename(name);
                role.UpdateDescription(description);
            },
            ct);
    }

    public async Task SetDefaultAsync(
        Guid id,
        bool isDefault,
        CancellationToken ct = default)
    {
        await UpdateAsync(
            id,
            role => role.SetDefault(isDefault),
            ct);
    }

    public async Task SetStaticAsync(
        Guid id,
        bool isStatic,
        CancellationToken ct = default)
    {
        await UpdateAsync(
            id,
            role => role.SetStatic(isStatic),
            ct);
    }

    public async Task TranslateAsync(
        Guid id,
        LanguageCode language,
        string displayName,
        string? description,
        CancellationToken ct = default)
    {
        await UpdateAsync(
            id,
            role => role.Translate(
                language,
                displayName,
                description),
            ct);
    }

    public async Task ReplaceAppDefaultsAsync(
        Guid appId,
        Guid[] roleIds,
        CancellationToken ct = default)
    {
        var ids = roleIds.Distinct().ToArray();
        var known = await dbContext.Roles
            .Where(x => ids.Contains(x.Id) && x.AppId == appId)
            .Select(x => x.Id)
            .ToArrayAsync(ct);
        var unknown = ids.Except(known).ToArray();
        if (unknown.Length > 0)
            throw new NotFoundException(
                nameof(Role),
                string.Join(", ", unknown));

        var current = await dbContext.AppRegistrationRoles
            .Where(x => x.AppId == appId)
            .ToListAsync(ct);
        dbContext.AppRegistrationRoles.RemoveRange(current);
        await dbContext.AppRegistrationRoles.AddRangeAsync(
            ids.Select(x => AppRegistrationRole.Create(appId, x)),
            ct);

        await dbContext.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var role = await FindAsync(id, ct);
        if (role.IsStatic)
            throw new ConflictException("Static roles cannot be deleted.");

        var isAssigned = await IsAssignedAsync(id, ct);
        if (isAssigned)
            throw new ConflictException("Role is still assigned to accounts.");

        var grants = await GetRoleGrants(id).ToListAsync(ct);
        dbContext.PermissionGrants.RemoveRange(grants);
        dbContext.Roles.Remove(role);

        await dbContext.SaveChangesAsync(ct);
    }

    public async Task ReplacePermissionsAsync(
        Guid id,
        string[] permissionKeys,
        CancellationToken ct = default)
    {
        await FindAsync(id, ct);

        var keys = permissionKeys.Select(PermissionKey.Create).ToArray();
        var definitions = (await dbContext.PermissionDefinitions.ToListAsync(ct))
            .Where(x => keys.Contains(x.Key))
            .ToList();
        var unknown = keys
            .Where(k => definitions.All(d => d.Key != k))
            .ToArray();
        if (unknown.Length > 0)
            throw new NotFoundException(
                "Permission",
                string.Join(", ", unknown.Select(x => x.Value)));

        var grants = await GetRoleGrants(id).ToListAsync(ct);
        dbContext.PermissionGrants.RemoveRange(grants);
        await dbContext.PermissionGrants.AddRangeAsync(
            definitions.Select(d => PermissionGrant.Create(
                d,
                PermissionProviderName.Role,
                id.ToString())),
            ct);

        await dbContext.SaveChangesAsync(ct);

        // Holders must sign in again to see the new permissions
        var holderIds = dbContext.Set<AccountRole>()
            .Where(x => x.RoleId == id)
            .Select(x => x.AccountId);
        await dbContext.Accounts
            .Where(x => holderIds.Contains(x.Id))
            .ExecuteUpdateAsync(
                set => set.SetProperty(x => x.AuthVersion, x => x.AuthVersion + 1),
                ct);
    }

    /// <summary>
    /// Loads a role, applies a change and saves
    /// </summary>
    /// <param name="id">Role id</param>
    /// <param name="change">Change to apply</param>
    private async Task UpdateAsync(
        Guid id,
        Action<Role> change,
        CancellationToken ct)
    {
        var role = await FindAsync(id, ct);
        change(role);

        await dbContext.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Loads a role of the current app or fails
    /// </summary>
    /// <param name="id">Role id</param>
    /// <returns>The tracked role</returns>
    private async Task<Role> FindAsync(
        Guid id,
        CancellationToken ct)
    {
        var appId = await currentApp.GetAppIdAsync(ct);

        return await dbContext.Roles.FirstOrDefaultAsync(x => x.Id == id && x.AppId == appId, ct)
            ?? throw new NotFoundException(nameof(Role), id);
    }

    /// <summary>
    /// Selects the grants a role holds
    /// </summary>
    /// <param name="id">Role id</param>
    /// <returns>A query of grants</returns>
    private IQueryable<PermissionGrant> GetRoleGrants(Guid id)
    {
        var roleKey = id.ToString();

        return dbContext.PermissionGrants.Where(x => x.ProviderName == PermissionProviderName.Role && x.ProviderKey == roleKey);
    }

    /// <summary>
    /// Whether any account uses the role
    /// </summary>
    /// <param name="id">Role id</param>
    /// <returns>True when in use</returns>
    private async Task<bool> IsAssignedAsync(
        Guid id,
        CancellationToken ct)
        => await dbContext.Set<AccountRole>().AnyAsync(x => x.RoleId == id, ct);
}
