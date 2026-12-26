using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Members.Commands.ChangeMemberRoles;

public sealed class ChangeMemberRolesHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IRoleReadService roleReadService,
    IPrivilegeGuard privilegeGuard) : ICommandHandler<ChangeMemberRolesCommand>
{
    public async Task Handle(
        ChangeMemberRolesCommand request,
        CancellationToken ct = default)
    {
        _ = await accountReadService.FindByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Account), request.Id);

        await privilegeGuard.EnsureCanModifyAccountAsync(request.Id, ct);

        var grant = request.Grant.Distinct().ToArray();
        await privilegeGuard.EnsureCanAssignRolesAsync([.. grant, .. request.Revoke], ct);
        await EnsureRolesGrantableAsync(grant, ct);

        await accountWriteService.ChangeRolesAsync(
            request.Id,
            grant,
            request.Revoke.Distinct().ToArray(),
            ct);
    }

    /// <summary>
    /// Fails unless the caller may grant every permission of the roles being added
    /// </summary>
    /// <param name="roleIds">Role ids being added</param>
    private async Task EnsureRolesGrantableAsync(
        Guid[] roleIds,
        CancellationToken ct)
    {
        List<string> permissions = [];

        foreach (var roleId in roleIds)
        {
            var role = await roleReadService.GetDetailAsync(roleId, ct)
                ?? throw new NotFoundException("Role", roleId);
            permissions.AddRange(role.Permissions);
        }

        await privilegeGuard.EnsureCanGrantAsync(
            [.. permissions.Distinct()],
            ct);
    }
}
