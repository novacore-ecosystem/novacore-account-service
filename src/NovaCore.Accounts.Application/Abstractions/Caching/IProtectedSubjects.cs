namespace NovaCore.Accounts.Application.Abstractions.Caching;

public interface IProtectedSubjects
{
    /// <summary>
    /// Whether an account holds the root permission
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <returns>True for root accounts</returns>
    Task<bool> IsRootAsync(
        Guid accountId,
        CancellationToken ct = default);

    /// <summary>
    /// Whether a role is fixed by the platform
    /// </summary>
    /// <param name="roleId">Role id</param>
    /// <returns>True for static roles</returns>
    Task<bool> IsStaticRoleAsync(
        Guid roleId,
        CancellationToken ct = default);

    /// <summary>
    /// Rebuilds the cached lists from the database
    /// </summary>
    Task RefreshAsync(CancellationToken ct = default);

    /// <summary>
    /// Whether a role is the static system administrator role of an app
    /// </summary>
    /// <param name="roleId">Role id</param>
    /// <returns>True for a system-admin role</returns>
    Task<bool> IsSystemAdminRoleAsync(
        Guid roleId,
        CancellationToken ct = default);

    /// <summary>
    /// Whether an account holds a system-admin role
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <returns>True for system administrators</returns>
    Task<bool> HoldsSystemAdminAsync(
        Guid accountId,
        CancellationToken ct = default);

    /// <summary>
    /// Whether an account holds any static role
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <returns>True when a static role is held</returns>
    Task<bool> HoldsStaticRoleAsync(
        Guid accountId,
        CancellationToken ct = default);
}
