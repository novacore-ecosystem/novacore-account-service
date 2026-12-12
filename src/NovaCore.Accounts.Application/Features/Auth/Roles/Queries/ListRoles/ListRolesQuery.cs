using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListRoles;

public sealed record ListRolesQuery : IQuery<RoleDto[]>;
