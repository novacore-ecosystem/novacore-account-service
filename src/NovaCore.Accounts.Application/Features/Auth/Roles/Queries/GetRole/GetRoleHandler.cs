using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Queries.GetRole;

public sealed class GetRoleHandler(
    IRoleReadService roleReadService) : IQueryHandler<GetRoleQuery, RoleDetailDto>
{
    public async Task<RoleDetailDto> Handle(
        GetRoleQuery request,
        CancellationToken ct = default)
    {
        return await roleReadService.GetDetailAsync(request.Id, ct)
            ?? throw new NotFoundException("Role", request.Id);
    }
}
