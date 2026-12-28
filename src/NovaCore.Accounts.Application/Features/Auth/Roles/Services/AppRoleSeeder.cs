using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Domain.Auth.Permissions;
using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Services;

/// <summary>
/// Creates the static roles of an app
/// </summary>
/// <remarks>
/// It does not use the app of the current request, so it also works for work that has no request.
/// A role that already exists is not touched, so root's later changes to it stay.
/// </remarks>
public sealed class AppRoleSeeder(
    IRoleRepository roleRepository,
    IPermissionDefinitionRepository definitionRepository,
    IPermissionGrantRepository grantRepository,
    IUnitOfWork unitOfWork) : IAppRoleSeeder, IAppService
{
    public async Task SeedAsync(
        Guid appId,
        IReadOnlyCollection<StaticRoleSeed> roles,
        CancellationToken ct = default)
    {
        var definitions = await definitionRepository.ListAsync(x => true, ct);

        foreach (var seed in roles)
        {
            var code = RoleCode.Create(seed.Code);
            var exists = await roleRepository.ExistsAsync(
                x => x.AppId == appId && x.Code == code,
                ct);
            if (exists) continue;

            var role = Role.Create(
                seed.Name,
                code,
                seed.Description,
                isStatic: true,
                isDefault: seed.IsDefault,
                appId: appId);
            var keys = seed.Permissions
                .Select(PermissionKey.Create)
                .ToArray();
            var grants = definitions
                .Where(x => keys.Contains(x.Key))
                .Select(x => PermissionGrant.Create(
                    x,
                    PermissionProviderName.Role,
                    role.Id.ToString()))
                .ToArray();

            await roleRepository.AddAsync(role, ct);
            await grantRepository.AddRangeAsync(grants, ct);
        }

        await unitOfWork.SaveChangesAsync(ct);
    }
}
