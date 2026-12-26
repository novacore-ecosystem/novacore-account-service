using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Roles.Write;

/// <summary>
/// Creates the static roles of an app straight in the database
/// </summary>
/// <remarks>
/// It does not use the app of the current request, so it also works for work that has no request.
/// A role that already exists is not touched, so root's later changes to it stay.
/// </remarks>
public sealed class AppRoleSeeder(
    AccountsDbContext dbContext) : IAppRoleSeeder, IPersistenceService
{
    public async Task SeedAsync(
        Guid appId,
        IReadOnlyCollection<StaticRoleSeed> roles,
        CancellationToken ct = default)
    {
        var definitions = await dbContext.PermissionDefinitions.ToListAsync(ct);

        foreach (var seed in roles)
        {
            var code = RoleCode.Create(seed.Code);
            var exists = await dbContext.Roles.AnyAsync(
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
            await dbContext.Roles.AddAsync(role, ct);

            var keys = seed.Permissions
                .Select(PermissionKey.Create)
                .ToArray();
            var grants = definitions
                .Where(x => keys.Contains(x.Key))
                .Select(x => PermissionGrant.Create(
                    x,
                    PermissionProviderName.Role,
                    role.Id.ToString()));
            await dbContext.PermissionGrants.AddRangeAsync(grants, ct);
        }

        await dbContext.SaveChangesAsync(ct);
    }
}
