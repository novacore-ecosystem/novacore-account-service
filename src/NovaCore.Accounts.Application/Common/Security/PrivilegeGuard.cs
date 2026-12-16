using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Security;
using PlatformPermissions = NovaCore.BuildingBlock.SharedKernel.Constants.Permissions;

namespace NovaCore.Accounts.Application.Common.Security;

public sealed class PrivilegeGuard(
    ICurrentUserService currentUser,
    IProtectedSubjects protectedSubjects) : IPrivilegeGuard
{
    public void EnsureCanGrant(IReadOnlyCollection<string> permissionKeys)
    {
        if (IsRoot()) return;

        var held = currentUser.GetPermissions();
        var missing = permissionKeys.Where(x => !held.Contains(x)).ToArray();
        if (missing.Length > 0)
            throw new ForbiddenException($"Cannot grant permissions you do not hold: {string.Join(", ", missing)}.");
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
    }

    public async Task EnsureRoleDeletableAsync(
        Guid roleId,
        CancellationToken ct = default)
    {
        var isStaticRole = await protectedSubjects.IsStaticRoleAsync(
            roleId,
            ct);
        if (isStaticRole)
            EnsureRoot("delete a static role");
    }

    /// <summary>
    /// Whether the caller holds the root permission
    /// </summary>
    /// <returns>True for root</returns>
    private bool IsRoot() => currentUser
        .GetPermissions()
        .Contains(PlatformPermissions.Root);
}
