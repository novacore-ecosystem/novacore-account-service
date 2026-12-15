using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;

namespace NovaCore.Accounts.Application.Features.Users.Commands.RemoveAvatar;

public sealed class RemoveAvatarHandler(
    ICurrentUserService currentUser,
    IUserWriteService userWriteService,
    IAccountSnapshotCache snapshotCache) : ICommandHandler<RemoveAvatarCommand>
{
    public async Task Handle(
        RemoveAvatarCommand request,
        CancellationToken ct = default)
    {
        var id = currentUser.GetUserId()
            ?? throw new UnauthorizedException();

        // TODO: when the media service exists, also delete the stored picture there.
        await userWriteService.RemoveAvatarAsync(id, ct);
        await snapshotCache.InvalidateAsync(id, ct);
    }
}
