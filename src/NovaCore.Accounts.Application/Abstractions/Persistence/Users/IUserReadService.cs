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
}
