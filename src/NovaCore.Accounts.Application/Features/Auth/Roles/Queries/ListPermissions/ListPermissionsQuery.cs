using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListPermissions;

public sealed record ListPermissionsQuery : IQuery<PermissionDto[]>;
