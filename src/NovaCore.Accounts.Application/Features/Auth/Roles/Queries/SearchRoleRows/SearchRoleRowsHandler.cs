using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Queries.SearchRoleRows;

public sealed class SearchRoleRowsHandler(IRoleReadService roleReadService)
    : IQueryHandler<SearchRoleRowsQuery, RoleRowPageDto>
{
    public async Task<RoleRowPageDto> Handle(
        SearchRoleRowsQuery request,
        CancellationToken ct = default)
    {
        return await roleReadService.SearchRowsAsync(
            request.Search?.Trim(),
            request.PageNumber,
            request.PageSize,
            ct);
    }
}
