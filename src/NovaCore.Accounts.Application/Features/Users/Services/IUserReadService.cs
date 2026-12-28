using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Users.Services;

public interface IUserReadService
{
    /// <summary>
    /// Reads a user with personal details
    /// </summary>
    /// <param name="id">User id</param>
    /// <returns>The detail, or null when missing or deleted</returns>
    Task<UserDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Reads several users with personal details
    /// </summary>
    /// <param name="ids">User ids</param>
    /// <returns>Details of the users found; missing and deleted users are absent</returns>
    Task<UserDetailDto[]> GetDetailsAsync(
        Guid[] ids,
        CancellationToken ct = default);

    /// <summary>
    /// Searches users by sign-in name or shown name
    /// </summary>
    /// <param name="keyword">Text to look for; null lists everyone</param>
    /// <param name="skip">Users to skip</param>
    /// <param name="take">Users to return</param>
    /// <returns>One page without emails, and the total count</returns>
    Task<UserSearchResult> SearchAsync(
        string? keyword,
        int skip,
        int take,
        CancellationToken ct = default);

    /// <summary>
    /// Counts users by state
    /// </summary>
    /// <returns>Counts without deleted users</returns>
    Task<UserStatsDto> GetStatsAsync(CancellationToken ct = default);

    /// <summary>
    /// Suggests users for an input box, by prefix of the sign-in or shown name
    /// </summary>
    /// <param name="keyword">Start of the name</param>
    /// <param name="roleCodes">Roles the user must hold one of; empty means any</param>
    /// <param name="limit">Users to return</param>
    /// <returns>Few light items, active users only</returns>
    Task<UserSuggestionDto[]> SuggestAsync(
        string keyword,
        string[] roleCodes,
        int limit,
        CancellationToken ct = default);
}
