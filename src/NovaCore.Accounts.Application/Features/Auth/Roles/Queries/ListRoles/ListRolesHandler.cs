using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListRoles;

public sealed class ListRolesHandler(IRoleReadService roleReadService) : IQueryHandler<ListRolesQuery, RoleDto[]>
{
    public Task<RoleDto[]> Handle(
        ListRolesQuery request,
        CancellationToken ct = default) => roleReadService.ListAsync(ct);
}
