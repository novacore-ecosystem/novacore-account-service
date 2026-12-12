using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Abstractions.Security;

namespace NovaCore.Accounts.Application.Features.Users.Commands.DeleteUser;

public sealed class DeleteUserHandler(
    IUserWriteService userWriteService,
    IAccountWriteService accountWriteService,
    IPrivilegeGuard privilegeGuard,
    IAccountSnapshotCache snapshotCache,
    IUnitOfWork unitOfWork) : ICommandHandler<DeleteUserCommand>
{
    public async Task Handle(
        DeleteUserCommand request,
        CancellationToken ct = default)
    {
        await privilegeGuard.EnsureCanModifyAccountAsync(request.Id, ct);

        await unitOfWork.ExecuteTransactionAsync(async () =>
        {
            await userWriteService.UpdateAsync(request.Id, user => user.MarkDeleted(), ct);
            await accountWriteService.UpdateAsync(request.Id, account => account.MarkDeleted(), ct);
        }, ct: ct);

        await snapshotCache.InvalidateAsync(request.Id, ct);
    }
}
