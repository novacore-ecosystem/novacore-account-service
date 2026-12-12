using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Domain.Users.Enums;

namespace NovaCore.Accounts.Application.Features.Users.Commands.UpdateBasicInfo;

public sealed class UpdateBasicInfoHandler(
    ICurrentUserService currentUser,
    IUserWriteService userWriteService,
    IAccountSnapshotCache snapshotCache) : ICommandHandler<UpdateBasicInfoCommand>
{
    public async Task Handle(
        UpdateBasicInfoCommand request,
        CancellationToken ct = default)
    {
        var id = currentUser.GetUserId() ?? throw new UnauthorizedException();

        await userWriteService.UpdateAsync(
            id,
            user =>
            {
                if (request.DisplayName is not null)
                    user.ChangeDisplayName(request.DisplayName);

                if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
                    user.SetPrimaryValue(ContactType.Phone, request.PhoneNumber.Trim());
            },
            ct);
        await snapshotCache.InvalidateAsync(id, ct);
    }
}
