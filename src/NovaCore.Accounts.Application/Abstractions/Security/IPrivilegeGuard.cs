namespace NovaCore.Accounts.Application.Abstractions.Security;

/// <summary>
/// Stops callers from exceeding their own privileges or touching protected subjects
/// </summary>
public interface IPrivilegeGuard
{
    /// <summary>
    /// Fails unless the caller holds every permission it is about to grant and the tenant scope allows it
    /// </summary>
    /// <param name="permissionKeys">Permission keys being granted</param>
    /// <remarks>
    /// Root callers may grant anything.
    /// </remarks>
    Task EnsureCanGrantAsync(
        IReadOnlyCollection<string> permissionKeys,
        CancellationToken ct = default);

    /// <summary>
    /// Fails unless the caller holds a permission; root always passes
    /// </summary>
    /// <param name="permissionKey">Permission key required</param>
    void EnsureHolds(string permissionKey);

    /// <summary>
    /// Fails unless the caller is root
    /// </summary>
    /// <param name="action">What the caller tried to do</param>
    void EnsureRoot(string action);

    /// <summary>
    /// Fails when the target is a root account or the caller itself
    /// </summary>
    /// <param name="targetId">Account id being changed</param>
    Task EnsureCanModifyAccountAsync(
        Guid targetId,
        CancellationToken ct = default);

    /// <summary>
    /// Fails when a static role is deleted by someone other than root
    /// </summary>
    /// <param name="roleId">Role id being deleted</param>
    Task EnsureRoleDeletableAsync(
        Guid roleId,
        CancellationToken ct = default);

    /// <summary>
    /// Fails unless the caller may change the permissions of a role
    /// </summary>
    /// <remarks>
    /// The system-admin role is changed by root only; any other static role by root or a holder of a static role
    /// </remarks>
    /// <param name="roleId">Role id</param>
    Task EnsureCanChangeRoleAsync(
        Guid roleId,
        CancellationToken ct = default);

    /// <summary>
    /// Fails unless the caller may give or take the given roles
    /// </summary>
    /// <remarks>
    /// Only root gives or takes the system-admin role
    /// </remarks>
    /// <param name="roleIds">Role ids being given or taken</param>
    Task EnsureCanAssignRolesAsync(
        IReadOnlyCollection<Guid> roleIds,
        CancellationToken ct = default);
}
