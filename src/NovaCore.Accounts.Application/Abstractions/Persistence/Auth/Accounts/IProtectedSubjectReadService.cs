namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

public interface IProtectedSubjectReadService
{
    /// <summary>
    /// Lists the accounts that hold the root permission directly or through a role
    /// </summary>
    /// <returns>A collection of account ids</returns>
    Task<Guid[]> GetRootAccountIdsAsync(CancellationToken ct = default);

    /// <summary>
    /// Lists the roles fixed by the platform
    /// </summary>
    /// <returns>A collection of role ids</returns>
    Task<Guid[]> GetStaticRoleIdsAsync(CancellationToken ct = default);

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
