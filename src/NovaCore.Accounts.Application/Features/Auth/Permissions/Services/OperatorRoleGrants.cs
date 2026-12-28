using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Common;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Domain.Auth.Permissions;
using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Application.Features.Auth.Permissions.Services;

/// <summary>
/// Keeps the operator role in step with the permission catalog
/// </summary>
public sealed class OperatorRoleGrants(
    IRoleRepository roleRepository,
    IPermissionDefinitionRepository definitionRepository,
    IPermissionGrantRepository grantRepository,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Grants the operator role every active permission it should hold and does not hold yet
    /// </summary>
    public async Task SyncAsync(CancellationToken ct)
    {
        var code = RoleCode.Create(SystemRoles.Operator);
        var role = await roleRepository.GetAsync(x => x.Code == code, ct);
        if (role is null) return;

        var roleKey = role.Id.ToString();
        var granted = await grantRepository.ListAsync(
            x => x.ProviderName == PermissionProviderName.Role && x.ProviderKey == roleKey,
            ct);
        var definitions = await definitionRepository.ListAsync(
            x => x.Status == PermissionDefinitionStatus.Active,
            ct);

        var grantedIds = granted.Select(x => x.PermissionDefinitionId).ToHashSet();
        var missing = definitions
            .Where(x => OperatorPermissionPolicy.Includes(x.Key.Value))
            .Where(x => !grantedIds.Contains(x.Id))
            .Select(x => PermissionGrant.Create(
                x,
                PermissionProviderName.Role,
                roleKey))
            .ToArray();

        await grantRepository.AddRangeAsync(missing, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
