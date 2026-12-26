using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Queries.SearchRoleRows;

public sealed record SearchRoleRowsQuery(
    string? Search,
    int PageNumber,
    int PageSize) : IQuery<RoleRowPageDto>;
