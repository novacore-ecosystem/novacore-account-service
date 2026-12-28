using NovaCore.Accounts.Application.Features.Auth.Permissions.DTOs;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;

namespace NovaCore.Accounts.Application.Features.Auth.Permissions.Services;

public interface IPermissionCatalogWriteService
{
    /// <summary>
    /// Applies the permissions a service declares and saves
    /// </summary>
    /// <param name="change">Permissions that exist and keys that were dropped</param>
    /// <remarks>
    /// A present key is created when missing and activated when deprecated. A dropped key is deprecated while someone still holds it and deleted otherwise. Only listed keys are touched, so running it again changes nothing.
    /// </remarks>
    /// <returns>What changed</returns>
    Task<PermissionCatalogResult> ApplyAsync(
        PermissionCatalogChange change,
        CancellationToken ct = default);
}
