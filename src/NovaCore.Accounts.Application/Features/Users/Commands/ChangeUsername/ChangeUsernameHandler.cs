using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Users.Commands.ChangeUsername;

public sealed class ChangeUsernameHandler(
    ICurrentUserService currentUser,
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IUserWriteService userWriteService,
    IAccountSnapshotCache snapshotCache,
    IUnitOfWork unitOfWork) : ICommandHandler<ChangeUsernameCommand>
{
    public async Task Handle(
        ChangeUsernameCommand request,
        CancellationToken ct = default)
    {
        var id = currentUser.GetUserId()
            ?? throw new UnauthorizedException();

        var username = Account.NormalizeUsername(request.Username);

        var isTaken = await accountReadService.IsUsernameTakenAsync(
            username,
            id,
            ct);
        if (isTaken)
            throw new ConflictException("Username is already taken.");

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await accountWriteService.ChangeUsernameAsync(
                    id,
                    username,
                    ct);
                await userWriteService.RenameAsync(
                    id,
                    username,
                    ct);
            },
            ct: ct);

        await snapshotCache.InvalidateAsync(id, ct);
    }
}
