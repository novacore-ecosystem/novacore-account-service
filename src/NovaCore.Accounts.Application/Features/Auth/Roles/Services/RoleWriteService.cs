using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Domain.Auth.Permissions;
using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Services;

public sealed class RoleWriteService(
    IRoleRepository roleRepository,
    IAppRegistrationRoleRepository registrationRoleRepository,
    IAccountRoleRepository accountRoleRepository,
    IAccountRepository accountRepository,
    IPermissionDefinitionRepository definitionRepository,
    IPermissionGrantRepository grantRepository,
    ICurrentApp currentApp,
    IUnitOfWork unitOfWork) : IRoleWriteService, IAppService
{
    public async Task AddAsync(
        Role role,
        CancellationToken ct = default)
    {
        await roleRepository.AddAsync(role, ct);
        await unitOfWork.SaveChangesAsync(ct);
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
        // Every role belongs to the app
        var ids = roleIds.Distinct().ToArray();
        var known = await roleRepository.ListAsync(
            x => ids.Contains(x.Id) && x.AppId == appId,
            ct);
        var unknown = ids.Except(known.Select(x => x.Id)).ToArray();
        if (unknown.Length > 0)
            throw new NotFoundException(
                nameof(Role),
                string.Join(", ", unknown));

        // Replace
        var links = ids.Select(x => AppRegistrationRole.Create(appId, x)).ToArray();
        await registrationRoleRepository.RemoveRangeAsync(x => x.AppId == appId, ct);
        await registrationRoleRepository.AddRangeAsync(links, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var role = await FindAsync(id, ct);
        if (role.IsStatic)
            throw new ConflictException("Static roles cannot be deleted.");

        var isAssigned = await accountRoleRepository.ExistsAsync(x => x.RoleId == id, ct);
        if (isAssigned)
            throw new ConflictException("Role is still assigned to accounts.");

        await RemoveGrantsAsync(id, ct);
        await roleRepository.RemoveRangeAsync(x => x.Id == id, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ReplacePermissionsAsync(
        Guid id,
        string[] permissionKeys,
        CancellationToken ct = default)
    {
        await FindAsync(id, ct);

        // Known definitions
        var keys = permissionKeys.Select(PermissionKey.Create).ToArray();
        var all = await definitionRepository.ListAsync(x => true, ct);
        var definitions = all.Where(x => keys.Contains(x.Key)).ToArray();
        var unknown = keys
            .Where(k => definitions.All(d => d.Key != k))
            .ToArray();
        if (unknown.Length > 0)
            throw new NotFoundException(
                "Permission",
                string.Join(", ", unknown.Select(x => x.Value)));

        // Replace grants
        var grants = definitions
            .Select(d => PermissionGrant.Create(
                d,
                PermissionProviderName.Role,
                id.ToString()))
            .ToArray();
        await RemoveGrantsAsync(id, ct);
        await grantRepository.AddRangeAsync(grants, ct);
        await unitOfWork.SaveChangesAsync(ct);

        // Holders must sign in again to see the new permissions
        await accountRepository.BumpAuthVersionOfRoleHoldersAsync(id, ct);
    }

    /// <summary>
    /// Changes a role of the current app and saves
    /// </summary>
    /// <param name="id">Role id</param>
    /// <param name="change">Change to apply</param>
    private async Task UpdateAsync(
        Guid id,
        Action<Role> change,
        CancellationToken ct)
    {
        var appId = await currentApp.GetAppIdAsync(ct);

        await roleRepository.UpdateAsync(
            x => x.Id == id && x.AppId == appId,
            change,
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Loads a role of the current app or fails
    /// </summary>
    /// <param name="id">Role id</param>
    /// <returns>The role</returns>
    private async Task<Role> FindAsync(
        Guid id,
        CancellationToken ct)
    {
        var appId = await currentApp.GetAppIdAsync(ct);

        return await roleRepository.GetAsync(x => x.Id == id && x.AppId == appId, ct)
            ?? throw new NotFoundException(nameof(Role), id);
    }

    /// <summary>
    /// Removes the grants a role holds, pending until saved
    /// </summary>
    /// <param name="id">Role id</param>
    private async Task RemoveGrantsAsync(
        Guid id,
        CancellationToken ct)
    {
        var roleKey = id.ToString();

        await grantRepository.RemoveRangeAsync(
            x => x.ProviderName == PermissionProviderName.Role && x.ProviderKey == roleKey,
            ct);
    }
}
