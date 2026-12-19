using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListPermissions;

public sealed class ListPermissionsHandler(
    IPermissionReadService permissionReadService) : IQueryHandler<ListPermissionsQuery, PermissionDto[]>
{
    public async Task<PermissionDto[]> Handle(
        ListPermissionsQuery request,
        CancellationToken ct = default)
    {
        return await permissionReadService.ListAsync(ct);
    }
}
