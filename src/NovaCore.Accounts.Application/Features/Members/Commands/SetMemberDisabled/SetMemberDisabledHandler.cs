using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Members.Commands.SetMemberDisabled;

public sealed class SetMemberDisabledHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IPrivilegeGuard privilegeGuard) : ICommandHandler<SetMemberDisabledCommand>
{
    public async Task Handle(
        SetMemberDisabledCommand request,
        CancellationToken ct = default)
    {
        _ = await accountReadService.FindByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Account), request.Id);

        await privilegeGuard.EnsureCanModifyAccountAsync(request.Id, ct);

        await accountWriteService.SetDisabledAsync(
            request.Id,
            request.Disabled,
            ct);
    }
}
