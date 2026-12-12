using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Security;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.UpdateRole;

public sealed class UpdateRoleHandler(
    IRoleWriteService roleWriteService,
    IPrivilegeGuard privilegeGuard) : ICommandHandler<UpdateRoleCommand>
{
    public async Task Handle(
        UpdateRoleCommand request,
        CancellationToken ct = default)
    {
        await privilegeGuard.EnsureRoleEditableAsync(request.Id, ct);

        await roleWriteService.UpdateAsync(
            request.Id,
            role =>
            {
                role.Rename(request.Name);
                role.UpdateDescription(request.Description);
            },
            ct);
    }
}
