using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Queries.GetRole;

public sealed record GetRoleQuery(Guid Id) : IQuery<RoleDetailDto>;
