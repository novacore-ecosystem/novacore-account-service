using NovaCore.Accounts.Application.Common;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Permissions.Write;

/// <summary>
/// Keeps the operator role in step with the permission catalog
/// </summary>
public static class OperatorRoleGrants
{
    /// <summary>
    /// Grants the operator role every active permission it should hold and does not hold yet
    /// </summary>
    /// <param name="dbContext">Accounts context</param>
    public static async Task SyncAsync(
        AccountsDbContext dbContext,
        CancellationToken ct)
    {
        var code = RoleCode.Create(SystemRoles.Operator);
        var role = await dbContext.Roles.FirstOrDefaultAsync(
            x => x.Code == code,
            ct);
        if (role is null) return;

        var roleKey = role.Id.ToString();
        var granted = await dbContext.PermissionGrants
            .Where(x => x.ProviderName == PermissionProviderName.Role && x.ProviderKey == roleKey)
            .Select(x => x.PermissionDefinitionId)
            .ToListAsync(ct);
        var definitions = await dbContext.PermissionDefinitions.ToListAsync(ct);

        var missing = definitions
            .Where(x => x.Status == PermissionDefinitionStatus.Active)
            .Where(x => OperatorPermissionPolicy.Includes(x.Key.Value))
            .Where(x => !granted.Contains(x.Id));
        foreach (var definition in missing)
            dbContext.PermissionGrants.Add(PermissionGrant.Create(
                definition,
                PermissionProviderName.Role,
                roleKey));

        await dbContext.SaveChangesAsync(ct);
    }
}
