using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Queries.GetUserRoles;

public sealed class GetUserRolesHandler(
    IAccountReadService accountReadService) : IQueryHandler<GetUserRolesQuery, string[]>
{
    public async Task<string[]> Handle(
        GetUserRolesQuery request,
        CancellationToken ct = default)
    {
        return await accountReadService.GetRoleCodesAsync(request.UserId, ct);
    }
}
