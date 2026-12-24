using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Queries.GetAppRegistrationRoles;

public sealed class GetAppRegistrationRolesHandler(
    IRoleReadService roleReadService) : IQueryHandler<GetAppRegistrationRolesQuery, Guid[]>
{
    public async Task<Guid[]> Handle(
        GetAppRegistrationRolesQuery request,
        CancellationToken ct = default)
    {
        return await roleReadService.FindAppDefaultIdsAsync(request.AppId, ct);
    }
}
