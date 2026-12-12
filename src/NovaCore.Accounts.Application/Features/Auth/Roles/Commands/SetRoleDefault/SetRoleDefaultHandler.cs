using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Common.Permissions;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRoleDefault;

public sealed class SetRoleDefaultHandler(
    IRoleReadService roleReadService,
    IRoleWriteService roleWriteService,
    IPrivilegeGuard privilegeGuard) : ICommandHandler<SetRoleDefaultCommand>
{
    public async Task Handle(
        SetRoleDefaultCommand request,
        CancellationToken ct = default)
    {
        privilegeGuard.EnsureHolds(AccountsPermissions.Role.SetDefault);

        if (!request.IsDefault)
        {
            var defaultIds = await roleReadService.FindDefaultIdsAsync(ct);

            if (defaultIds.Length == 1 && defaultIds[0] == request.Id)
                throw new ConflictException("At least one role must stay default.");
        }

        await roleWriteService.UpdateAsync(
            request.Id,
            role => role.SetDefault(request.IsDefault),
            ct);
    }
}
