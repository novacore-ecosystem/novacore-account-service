using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Users;

public interface IUserReadService
{
    /// <summary>
    /// Reads a user with personal details.
    /// </summary>
    /// <param name="id">User id</param>
    /// <returns>The detail, or null when missing or deleted</returns>
    Task<UserDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Reads several users with personal details.
    /// </summary>
    /// <param name="ids">User ids</param>
    /// <returns>Details of the users found; missing and deleted users are absent</returns>
    Task<UserDetailDto[]> GetDetailsAsync(
        Guid[] ids,
        CancellationToken ct = default);

    /// <summary>
    /// Searches users by sign-in name or shown name.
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
}
