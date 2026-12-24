using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Common.Permissions;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetAppRegistrationRoles;

public sealed class SetAppRegistrationRolesHandler(
    IRoleWriteService roleWriteService,
    IPrivilegeGuard privilegeGuard) : ICommandHandler<SetAppRegistrationRolesCommand>
{
    public async Task Handle(
        SetAppRegistrationRolesCommand request,
        CancellationToken ct = default)
    {
        privilegeGuard.EnsureHolds(AccountsPermissions.Role.SetDefault);

        await roleWriteService.ReplaceAppDefaultsAsync(
            request.AppId,
            request.RoleIds,
            ct);
    }
}
