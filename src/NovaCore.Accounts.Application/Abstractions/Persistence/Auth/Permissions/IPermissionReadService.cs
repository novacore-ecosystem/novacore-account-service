using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;

public interface IPermissionReadService
{
    /// <summary>
    /// Lists the permission catalog.
    /// </summary>
    /// <returns>A collection of permissions</returns>
    Task<PermissionDto[]> ListAsync(CancellationToken ct = default);
}
