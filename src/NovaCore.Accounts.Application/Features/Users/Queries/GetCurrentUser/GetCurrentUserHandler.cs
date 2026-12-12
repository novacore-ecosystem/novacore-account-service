using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.GetCurrentUser;

public sealed class GetCurrentUserHandler(
    ICurrentUserService currentUser,
    IUserReadService userReadService,
    IAccountReadService accountReadService) : IQueryHandler<GetCurrentUserQuery, CurrentUserDto>
{
    public async Task<CurrentUserDto> Handle(
        GetCurrentUserQuery request,
        CancellationToken ct = default)
    {
        var id = currentUser.GetUserId() ?? throw new UnauthorizedException();

        var user = await userReadService.GetDetailAsync(id, ct)
            ?? throw new NotFoundException("User", id);
        var account = await accountReadService.FindByIdAsync(id, ct)
            ?? throw new NotFoundException("Account", id);
        var permissions = await accountReadService.GetEffectivePermissionsAsync(id, ct);

        return new CurrentUserDto(
            user,
            account.Email.Value,
            permissions);
    }
}
