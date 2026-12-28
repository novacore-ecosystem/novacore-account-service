using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Permissions.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Auth.Permissions.Services;

public interface IPermissionReadService
{
    /// <summary>
    /// Lists the permission catalog
    /// </summary>
    /// <returns>A collection of permissions</returns>
    Task<PermissionDto[]> ListAsync(CancellationToken ct = default);

    /// <summary>
    /// Reads every active definition as a catalog change
    /// </summary>
    /// <returns>Entries to upsert, nothing to remove</returns>
    Task<PermissionCatalogChange> GetCatalogAsync(CancellationToken ct = default);
}
