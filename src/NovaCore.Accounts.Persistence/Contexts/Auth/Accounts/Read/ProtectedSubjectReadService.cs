using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Persistence;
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
}
