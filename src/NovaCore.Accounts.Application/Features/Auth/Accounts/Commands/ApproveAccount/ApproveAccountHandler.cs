using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Commands.ApproveAccount;

public sealed class ApproveAccountHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService) : ICommandHandler<ApproveAccountCommand>
{
    public async Task Handle(
        ApproveAccountCommand request,
        CancellationToken ct = default)
    {
        _ = await accountReadService.FindByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Account), request.Id);

        await accountWriteService.UpdateAsync(
            request.Id,
            account => account.Approve(),
            ct);
    }
}
