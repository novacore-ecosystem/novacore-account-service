using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Security;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.DeleteRole;

public sealed class DeleteRoleHandler(
    IRoleReadService roleReadService,
    IRoleWriteService roleWriteService,
    IPrivilegeGuard privilegeGuard) : ICommandHandler<DeleteRoleCommand>
{
    public async Task Handle(
        DeleteRoleCommand request,
        CancellationToken ct = default)
    {
        await privilegeGuard.EnsureRoleDeletableAsync(request.Id, ct);

        var defaultIds = await roleReadService.FindDefaultIdsAsync(ct);

        if (defaultIds.Length == 1 && defaultIds[0] == request.Id)
            throw new ConflictException("The last default role cannot be deleted; registration would give accounts no role.");

        await roleWriteService.DeleteAsync(request.Id, ct);
    }
}
