using NovaCore.Accounts.Domain.Auth.Roles;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;

public interface IRoleWriteService
{
    /// <summary>
    /// Adds a role and saves.
    /// </summary>
    /// <param name="role">Role to add</param>
    Task AddAsync(
        Role role,
        CancellationToken ct = default);

    /// <summary>
    /// Loads a role, applies a change and saves.
    /// </summary>
    /// <param name="id">Role id</param>
    /// <param name="change">Change to apply</param>
    Task UpdateAsync(
        Guid id,
        Action<Role> change,
        CancellationToken ct = default);

    /// <summary>
    /// Deletes a role with its grants.
    /// </summary>
    /// <param name="id">Role id</param>
    /// <remarks>
    /// Refuses system roles and roles still assigned to accounts or positions.
    /// </remarks>
    Task DeleteAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the permissions a role grants.
    /// </summary>
    /// <param name="id">Role id</param>
    /// <param name="permissionKeys">Keys of the permissions to grant</param>
    /// <remarks>
    /// Refuses unknown keys and permissions that cannot be granted to roles.
    /// </remarks>
    Task ReplacePermissionsAsync(
        Guid id,
        string[] permissionKeys,
        CancellationToken ct = default);
}
