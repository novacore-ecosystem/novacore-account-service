using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Constants;
using NovaCore.BuildingBlock.SharedKernel.Authorization;
using PlatformPermissions = NovaCore.BuildingBlock.SharedKernel.Constants.Permissions;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Read;

public sealed class ProtectedSubjectReadService(
    AccountsDbContext dbContext) : IProtectedSubjectReadService, IPersistenceService
{
    public async Task<Guid[]> GetRootAccountIdsAsync(
        CancellationToken ct = default)
    {
        var rootKey = PermissionKey.Create(PlatformPermissions.Root);
        var grants = await dbContext.PermissionGrants
            .AsNoTracking()
            .Join(
                dbContext.PermissionDefinitions.Where(x => x.Key == rootKey),
                grant => grant.PermissionDefinitionId,
                definition => definition.Id,
                (grant, _) => new { grant.ProviderName, grant.ProviderKey })
            .ToListAsync(ct);
        var directIds = grants
            .Where(x => x.ProviderName == PermissionProviderName.User)
            .Select(x => Guid.TryParse(x.ProviderKey, out var id)
                ? id
                : (Guid?)null)
            .OfType<Guid>()
            .ToArray();

        var roleIds = grants
            .Where(x => x.ProviderName == PermissionProviderName.Role)
            .Select(x => Guid.TryParse(x.ProviderKey, out var id)
                ? id
                : (Guid?)null)
            .OfType<Guid>()
            .ToArray();

        var throughRoles = await dbContext
            .Set<AccountRole>()
            .AsNoTracking()
            .Where(x => roleIds.Contains(x.RoleId))
            .Select(x => x.AccountId)
            .ToListAsync(ct);

        return [.. directIds.Concat(throughRoles).Distinct()];
    }

    public async Task<Guid[]> GetStaticRoleIdsAsync(
        CancellationToken ct = default)
    {
        return await dbContext.Roles
            .AsNoTracking()
            .Where(x => x.IsStatic)
            .Select(x => x.Id)
            .ToArrayAsync(ct);
    }

    public async Task<bool> IsSystemAdminRoleAsync(
        Guid roleId,
        CancellationToken ct = default)
    {
        var code = RoleCode.Create(StaticRoleCodes.SystemAdmin);

        return await dbContext.Roles
            .AsNoTracking()
            .AnyAsync(x => x.Id == roleId && x.IsStatic && x.Code == code, ct);
    }

    public async Task<bool> HoldsSystemAdminAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        var code = RoleCode.Create(StaticRoleCodes.SystemAdmin);

        return await HoldsAsync(accountId, role => role.IsStatic && role.Code == code, ct);
    }

    public async Task<bool> HoldsStaticRoleAsync(
        Guid accountId,
        CancellationToken ct = default)
        => await HoldsAsync(accountId, role => role.IsStatic, ct);

    /// <summary>
    /// Whether an account holds a role that matches a condition
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="match">Condition on the role</param>
    /// <returns>True when one role matches</returns>
    private async Task<bool> HoldsAsync(
        Guid accountId,
        System.Linq.Expressions.Expression<Func<Role, bool>> match,
        CancellationToken ct)
    {
        var roleIds = dbContext.Set<AccountRole>()
            .AsNoTracking()
            .Where(x => x.AccountId == accountId)
            .Select(x => x.RoleId);

        return await dbContext.Roles
            .AsNoTracking()
            .Where(x => roleIds.Contains(x.Id))
            .AnyAsync(match, ct);
    }
}
