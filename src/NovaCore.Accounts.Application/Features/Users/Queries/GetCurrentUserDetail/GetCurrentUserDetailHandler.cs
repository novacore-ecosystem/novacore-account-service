using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.GetCurrentUserDetail;

public sealed class GetCurrentUserDetailHandler(
    ICurrentUserService currentUser,
    IAccountSnapshotCache snapshotCache,
    IAccountReadService accountReadService) : IQueryHandler<GetCurrentUserDetailQuery, CurrentUserDetailDto>
{
    public async Task<CurrentUserDetailDto> Handle(
        GetCurrentUserDetailQuery request,
        CancellationToken ct = default)
    {
        var id = currentUser.GetUserId()
            ?? throw new UnauthorizedException();

        // Read fresh: the profile page shows what the edit form will change
        var snapshot = await snapshotCache.GetAsync(id, ct)
            ?? throw new NotFoundException("User", id);
        var account = await accountReadService.FindByIdAsync(id, ct)
            ?? throw new NotFoundException("Account", id);

        return new CurrentUserDetailDto(
            snapshot.User,
            snapshot.Email,
            account.PendingEmail?.Value,
            snapshot.EmailConfirmed,
            snapshot.Roles);
    }
}
