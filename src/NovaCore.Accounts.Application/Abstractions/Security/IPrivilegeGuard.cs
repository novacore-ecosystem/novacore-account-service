namespace NovaCore.Accounts.Application.Abstractions.Security;

/// <summary>
/// Stops callers from exceeding their own privileges or touching protected subjects.
/// </summary>
public interface IPrivilegeGuard
{
    /// <summary>
    /// Fails unless the caller holds every permission it is about to grant.
    /// </summary>
    /// <param name="permissionKeys">Permission keys being granted</param>
    /// <remarks>
    /// Root callers may grant anything.
    /// </remarks>
    Task EnsureCanGrantAsync(
        IReadOnlyCollection<string> permissionKeys,
        CancellationToken ct = default);

    /// <summary>
    /// Fails when the target is a root account or the caller itself.
    /// </summary>
    /// <param name="targetId">Account id being changed</param>
    Task EnsureCanModifyAccountAsync(
        Guid targetId,
        CancellationToken ct = default);

    /// <summary>
    /// Fails when the role is fixed by the platform.
    /// </summary>
    /// <param name="roleId">Role id being changed</param>
    Task EnsureRoleEditableAsync(
        Guid roleId,
        CancellationToken ct = default);
}
