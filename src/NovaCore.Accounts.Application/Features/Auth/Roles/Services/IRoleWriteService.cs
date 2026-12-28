using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.BuildingBlock.Domain.ValueObjects;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Services;

public interface IRoleWriteService
{
    /// <summary>
    /// Adds a role and saves
    /// </summary>
    /// <param name="role">Role to add</param>
    Task AddAsync(
        Role role,
        CancellationToken ct = default);

    /// <summary>
    /// Changes the name and the description of a role
    /// </summary>
    /// <param name="id">Role id</param>
    /// <param name="name">New name</param>
    /// <param name="description">New description</param>
    Task RenameAsync(
        Guid id,
        string name,
        string? description,
        CancellationToken ct = default);

    /// <summary>
    /// Sets whether new accounts get the role
    /// </summary>
    /// <param name="id">Role id</param>
    /// <param name="isDefault">Is default</param>
    Task SetDefaultAsync(
        Guid id,
        bool isDefault,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the roles an app gives to users who register through it
    /// </summary>
    /// <param name="appId">App id</param>
    /// <param name="roleIds">Role ids</param>
    Task ReplaceAppDefaultsAsync(
        Guid appId,
        Guid[] roleIds,
        CancellationToken ct = default);

    /// <summary>
    /// Sets whether the role is a system role
    /// </summary>
    /// <param name="id">Role id</param>
    /// <param name="isStatic">Is static</param>
    Task SetStaticAsync(
        Guid id,
        bool isStatic,
        CancellationToken ct = default);

    /// <summary>
    /// Sets the shown name of a role in one language
    /// </summary>
    /// <param name="id">Role id</param>
    /// <param name="language">Language</param>
    /// <param name="displayName">Shown name</param>
    /// <param name="description">Description</param>
    Task TranslateAsync(
        Guid id,
        LanguageCode language,
        string displayName,
        string? description,
        CancellationToken ct = default);

    /// <summary>
    /// Deletes a role with its grants
    /// </summary>
    /// <param name="id">Role id</param>
    /// <remarks>
    /// Refuses system roles and roles still assigned to accounts.
    /// </remarks>
    Task DeleteAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the permissions a role grants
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
