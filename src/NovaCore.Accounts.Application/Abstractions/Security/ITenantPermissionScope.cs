namespace NovaCore.Accounts.Application.Abstractions.Security;

/// <summary>
/// Ceiling of permissions the current tenant may delegate
/// </summary>
/// <remarks>
/// Without a tenant, or while the tenant has not turned its boundary on, nothing is limited.
/// </remarks>
public interface ITenantPermissionScope
{
    /// <summary>
    /// Finds the permissions that lie outside the scope
    /// </summary>
    /// <param name="permissionKeys">Permission keys to check</param>
    /// <returns>Keys outside the scope, empty when none or when nothing is limited</returns>
    Task<string[]> FindOutsideAsync(
        IReadOnlyCollection<string> permissionKeys,
        CancellationToken ct = default);

    /// <summary>
    /// Keeps only the permissions inside the scope
    /// </summary>
    /// <param name="permissionKeys">Permission keys to narrow</param>
    /// <returns>The permissions that remain</returns>
    Task<string[]> LimitAsync(
        IReadOnlyCollection<string> permissionKeys,
        CancellationToken ct = default);
}
