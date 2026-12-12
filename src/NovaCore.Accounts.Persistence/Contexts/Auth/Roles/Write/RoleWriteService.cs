using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Persistence;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Roles.Write;

public sealed class RoleWriteService(AccountsDbContext dbContext) : IRoleWriteService, IPersistenceService
{
    public async Task AddAsync(
        Role role,
        CancellationToken ct = default)
    {
        await dbContext.Roles.AddAsync(role, ct);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(
        Guid id,
        Action<Role> change,
        CancellationToken ct = default)
    {
        var role = await FindAsync(id, ct);

        change(role);

        await dbContext.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var role = await FindAsync(id, ct);

        if (role.IsSystemRole)
            throw new ConflictException("System roles cannot be deleted.");

        if (await IsAssignedAsync(id, ct))
            throw new ConflictException("Role is still assigned to accounts or positions.");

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

        var unknown = keys.Where(k => definitions.All(d => d.Key != k)).ToArray();

        if (unknown.Length > 0)
            throw new NotFoundException("Permission", string.Join(", ", unknown.Select(x => x.Value)));

        var grants = await GetRoleGrants(id).ToListAsync(ct);

        dbContext.PermissionGrants.RemoveRange(grants);
        await dbContext.PermissionGrants.AddRangeAsync(
            definitions.Select(d => PermissionGrant.Create(
                d,
                PermissionProviderName.Role,
                id.ToString())),
            ct);

        await dbContext.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Loads a role or fails.
    /// </summary>
    /// <param name="id">Role id</param>
    /// <returns>The tracked role</returns>
    private async Task<Role> FindAsync(
        Guid id,
        CancellationToken ct)
        => await dbContext.Roles.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException(nameof(Role), id);

    /// <summary>
    /// Selects the grants a role holds.
    /// </summary>
    /// <param name="id">Role id</param>
    /// <returns>A query of grants</returns>
    private IQueryable<PermissionGrant> GetRoleGrants(Guid id)
    {
        var roleKey = id.ToString();

        return dbContext.PermissionGrants.Where(x => x.ProviderName == PermissionProviderName.Role && x.ProviderKey == roleKey);
    }

    /// <summary>
    /// Whether any account or position uses the role.
    /// </summary>
    /// <param name="id">Role id</param>
    /// <returns>True when in use</returns>
    private async Task<bool> IsAssignedAsync(
        Guid id,
        CancellationToken ct)
        => await dbContext.Set<AccountRole>().AnyAsync(x => x.RoleId == id, ct)
            || await dbContext.Set<PositionRole>().AnyAsync(x => x.RoleId == id, ct);
}
