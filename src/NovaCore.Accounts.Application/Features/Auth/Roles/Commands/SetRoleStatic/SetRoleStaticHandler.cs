using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Security;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRoleStatic;

public sealed class SetRoleStaticHandler(
    IRoleWriteService roleWriteService,
    IPrivilegeGuard privilegeGuard,
    IProtectedSubjects protectedSubjects) : ICommandHandler<SetRoleStaticCommand>
{
    public async Task Handle(
        SetRoleStaticCommand request,
        CancellationToken ct = default)
    {
        privilegeGuard.EnsureRoot("switch the static flag of a role");

        await roleWriteService.UpdateAsync(
            request.Id,
            role => role.SetStatic(request.IsStatic),
            ct);
        await protectedSubjects.RefreshAsync(ct);
    }
}
