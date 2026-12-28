using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Services;

public interface IRoleReadService
{
    /// <summary>
    /// Finds the id of a role by its code
    /// </summary>
    /// <param name="code">Role code</param>
    /// <returns>The id, or null</returns>
    Task<Guid?> FindIdByCodeAsync(
        string code,
        CancellationToken ct = default);

    /// <summary>
    /// Finds the id of a role of an app by its code
    /// </summary>
    /// <param name="appId">App id</param>
    /// <param name="code">Role code</param>
    /// <returns>The id, or null</returns>
    Task<Guid?> FindIdByCodeAsync(
        Guid appId,
        string code,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the apps that the roles belong to
    /// </summary>
    /// <param name="roleIds">Role ids</param>
    /// <returns>A collection of app ids</returns>
    Task<Guid[]> GetAppIdsAsync(
        IReadOnlyCollection<Guid> roleIds,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the ids of the roles given to new accounts
    /// </summary>
    /// <returns>A collection of role ids</returns>
    Task<Guid[]> FindDefaultIdsAsync(CancellationToken ct = default);

    /// <summary>
    /// Lists the ids of the roles an app gives to users who register through it
    /// </summary>
    /// <param name="appId">App id</param>
    /// <returns>A collection of role ids</returns>
    Task<Guid[]> FindAppDefaultIdsAsync(
        Guid appId,
        CancellationToken ct = default);

    /// <summary>
    /// Lists every role
    /// </summary>
    /// <returns>A collection of roles</returns>
    Task<RoleDto[]> ListAsync(CancellationToken ct = default);

    /// <summary>
    /// Pages through roles with their permission and member counts
    /// </summary>
    /// <param name="search">Part of the name or code</param>
    /// <param name="pageNumber">Page number</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of rows</returns>
    Task<RoleRowPageDto> SearchRowsAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// Reads a role with the permissions it grants
    /// </summary>
    /// <param name="id">Role id</param>
    /// <returns>The detail, or null</returns>
    Task<RoleDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default);
}
