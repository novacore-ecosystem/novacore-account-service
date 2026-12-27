using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Security;
using PlatformPermissions = NovaCore.BuildingBlock.SharedKernel.Constants.Permissions;

namespace NovaCore.Accounts.Application.Common.Security;

public sealed class PrivilegeGuard(
    ICurrentUserService currentUser,
    IProtectedSubjects protectedSubjects,
    ITenantPermissionScope tenantScope) : IPrivilegeGuard
{
    public async Task EnsureCanGrantAsync(
        IReadOnlyCollection<string> permissionKeys,
        CancellationToken ct = default)
    {
        if (IsRoot()) return;

        var held = currentUser.GetPermissions();
        var missing = permissionKeys.Where(x => !held.Contains(x)).ToArray();
        if (missing.Length > 0)
            throw new ForbiddenException($"Cannot grant permissions you do not hold: {string.Join(", ", missing)}.");

        var outside = await tenantScope.FindOutsideAsync(permissionKeys, ct);
        if (outside.Length > 0)
            throw new ForbiddenException($"Permissions outside the tenant scope: {string.Join(", ", outside)}.");
    }

    public void EnsureHolds(string permissionKey)
    {
        if (IsRoot() || currentUser.GetPermissions().Contains(permissionKey)) return;

        throw new ForbiddenException($"Permission \"{permissionKey}\" is required.");
    }

    public void EnsureRoot(string action)
    {
        if (!IsRoot())
            throw new ForbiddenException($"Only root can {action}.");
    }

    public async Task EnsureCanModifyAccountAsync(
        Guid targetId,
        CancellationToken ct = default)
    {
        var actorId = currentUser.GetUserId()
            ?? throw new UnauthorizedException();
        if (actorId == targetId)
            throw new ForbiddenException("You cannot apply this change to your own account.");

        var isRoot = await protectedSubjects.IsRootAsync(targetId, ct);

        if (isRoot)
            throw new ForbiddenException("Root accounts cannot be changed.");

        var isSystemAdmin = await protectedSubjects.HoldsSystemAdminAsync(targetId, ct);
        if (isSystemAdmin)
            EnsureRoot("change a system administrator");
    }

    public async Task EnsureRoleDeletableAsync(
        Guid roleId,
        CancellationToken ct = default)
    {
        await EnsureNotSystemAdminRoleAsync(roleId, ct);

        var isStaticRole = await protectedSubjects.IsStaticRoleAsync(
            roleId,
            ct);
        if (isStaticRole)
            EnsureRoot("delete a static role");
    }

    public async Task EnsureCanChangeRoleAsync(
        Guid roleId,
        CancellationToken ct = default)
    {
        await EnsureNotSystemAdminRoleAsync(roleId, ct);

        var isStaticRole = await protectedSubjects.IsStaticRoleAsync(roleId, ct);
        if (!isStaticRole || IsRoot()) return;

        var actorId = currentUser.GetUserId()
            ?? throw new UnauthorizedException();
        var isSystemAdmin = await protectedSubjects.HoldsSystemAdminAsync(actorId, ct);
        if (!isSystemAdmin)
            throw new ForbiddenException("Only a system administrator can change a static role.");
    }

    public async Task EnsureCanAssignRolesAsync(
        IReadOnlyCollection<Guid> roleIds,
        CancellationToken ct = default)
    {
        foreach (var roleId in roleIds)
        {
            var isSystemAdminRole = await protectedSubjects.IsSystemAdminRoleAsync(roleId, ct);
            if (isSystemAdminRole)
                EnsureRoot("give or take the system-admin role");
        }
    }

    /// <summary>
    /// Fails for the system-admin role, which nobody changes
    /// </summary>
    /// <param name="roleId">Role id</param>
    private async Task EnsureNotSystemAdminRoleAsync(
        Guid roleId,
        CancellationToken ct)
    {
        var isSystemAdminRole = await protectedSubjects.IsSystemAdminRoleAsync(roleId, ct);
        if (isSystemAdminRole)
            throw new ForbiddenException("The system-admin role cannot be changed.");
    }

    /// <summary>
    /// Whether the caller holds the root permission
    /// </summary>
    /// <returns>True for root</returns>
    private bool IsRoot() => currentUser
        .GetPermissions()
        .Contains(PlatformPermissions.Root);
}
