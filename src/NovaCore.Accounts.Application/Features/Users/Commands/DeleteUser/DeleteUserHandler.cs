using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;

namespace NovaCore.Accounts.Application.Features.Users.Commands.DeleteUser;

public sealed class DeleteUserHandler(
    IUserWriteService userWriteService,
    IAccountWriteService accountWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<DeleteUserCommand>
{
    public async Task Handle(
        DeleteUserCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(async () =>
        {
            await userWriteService.UpdateAsync(request.Id, user => user.MarkDeleted(), ct);
            await accountWriteService.UpdateAsync(request.Id, account => account.MarkDeleted(), ct);
        }, ct: ct);
    }
}
