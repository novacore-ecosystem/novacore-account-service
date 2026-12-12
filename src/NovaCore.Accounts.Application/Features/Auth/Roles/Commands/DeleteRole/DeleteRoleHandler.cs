using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Security;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.DeleteRole;

public sealed class DeleteRoleHandler(
    IRoleWriteService roleWriteService,
    IPrivilegeGuard privilegeGuard) : ICommandHandler<DeleteRoleCommand>
{
    public async Task Handle(
        DeleteRoleCommand request,
        CancellationToken ct = default)
    {
        await privilegeGuard.EnsureRoleEditableAsync(request.Id, ct);

        await roleWriteService.DeleteAsync(request.Id, ct);
    }
}
