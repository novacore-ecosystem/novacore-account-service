using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;

namespace NovaCore.Accounts.Application.Features.Users.Commands.UpdateAvatar;

public sealed class UpdateAvatarHandler(
    ICurrentUserService currentUser,
    IUserWriteService userWriteService,
    IAccountSnapshotCache snapshotCache) : ICommandHandler<UpdateAvatarCommand>
{
    public async Task Handle(
        UpdateAvatarCommand request,
        CancellationToken ct = default)
    {
        var id = currentUser.GetUserId()
            ?? throw new UnauthorizedException();

        // TODO: when the media service exists, accept an uploaded file here, store it there
        // and use the media ids it returns. Until then the caller names media that already exist.
        await userWriteService.SetAvatarAsync(
            id,
            request.MediaId,
            request.ThumbnailMediaId,
            ct);
        await snapshotCache.InvalidateAsync(id, ct);
    }
}
