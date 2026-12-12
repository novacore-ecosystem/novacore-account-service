using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Security;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRolePermissions;

public sealed class SetRolePermissionsHandler(
    IRoleReadService roleReadService,
    IRoleWriteService roleWriteService,
    IPrivilegeGuard privilegeGuard,
    IProtectedSubjects protectedSubjects) : ICommandHandler<SetRolePermissionsCommand>
{
    public async Task Handle(
        SetRolePermissionsCommand request,
        CancellationToken ct = default)
    {
        await privilegeGuard.EnsureRoleEditableAsync(request.Id, ct);

        var role = await roleReadService.GetDetailAsync(request.Id, ct)
            ?? throw new NotFoundException("Role", request.Id);
        var permissions = request.Permissions.Distinct().ToArray();

        // Keeping what the role already has is allowed; only new grants must be held by the caller
        privilegeGuard.EnsureCanGrant([.. permissions.Except(role.Permissions)]);

        await roleWriteService.ReplacePermissionsAsync(
            request.Id,
            permissions,
            ct);
        await protectedSubjects.RefreshAsync(ct);
    }
}
