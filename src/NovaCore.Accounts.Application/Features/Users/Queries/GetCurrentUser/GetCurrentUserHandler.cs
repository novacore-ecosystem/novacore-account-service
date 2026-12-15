using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;
using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.GetCurrentUser;

public sealed class GetCurrentUserHandler(
    ICurrentUserService currentUser,
    IAccountSnapshotCache snapshotCache) : IQueryHandler<GetCurrentUserQuery, CurrentUserDto>
{
    public async Task<CurrentUserDto> Handle(
        GetCurrentUserQuery request,
        CancellationToken ct = default)
    {
        var id = currentUser.GetUserId()
            ?? throw new UnauthorizedException();
        var snapshot = await snapshotCache.GetAsync(id, ct)
            ?? throw new NotFoundException("User", id);

        return ToResponse(snapshot);
    }

    /// <summary>
    /// Narrows the cached snapshot to what every app needs on start.
    /// </summary>
    /// <param name="snapshot">Cached snapshot</param>
    /// <returns>The response</returns>
    private static CurrentUserDto ToResponse(AccountSnapshot snapshot)
    {
        var roleCodes = snapshot.Roles
            .Select(x => x.Code);

        return new CurrentUserDto(
            snapshot.Id,
            snapshot.Username,
            snapshot.User.DisplayName,
            snapshot.User.AvatarMediaId,
            snapshot.Email,
            snapshot.EmailConfirmed,
            snapshot.User.Status,
            snapshot.User.IsProfileCompleted,
            snapshot.IsRoot,
            [.. roleCodes],
            snapshot.Permissions);
    }
}
