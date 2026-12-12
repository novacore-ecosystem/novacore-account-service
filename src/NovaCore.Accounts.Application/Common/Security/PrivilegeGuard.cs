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
        var held = currentUser.GetPermissions();

        if (held.Contains(PlatformPermissions.Root)) return;

        var missing = permissionKeys.Where(x => !held.Contains(x)).ToArray();

        if (missing.Length > 0)
            throw new ForbiddenException($"Cannot grant permissions you do not hold: {string.Join(", ", missing)}.");
    }

    public async Task EnsureCanModifyAccountAsync(
        Guid targetId,
        CancellationToken ct = default)
    {
        var actorId = currentUser.GetUserId() ?? throw new UnauthorizedException();

        if (actorId == targetId)
            throw new ForbiddenException("You cannot apply this change to your own account.");

        if (await protectedSubjects.IsRootAsync(targetId, ct))
            throw new ForbiddenException("Root accounts cannot be changed.");
    }

    public async Task EnsureRoleEditableAsync(
        Guid roleId,
        CancellationToken ct = default)
    {
        if (await protectedSubjects.IsStaticRoleAsync(roleId, ct))
            throw new ForbiddenException("Static roles cannot be changed.");
    }
}
