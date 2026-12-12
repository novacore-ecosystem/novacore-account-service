using NovaCore.Accounts.Domain.Users;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Users;

public interface IUserWriteService
{
    /// <summary>
    /// Stages a new user; the caller commits.
    /// </summary>
    /// <param name="user">User to add</param>
    Task AddAsync(
        User user,
        CancellationToken ct = default);

    /// <summary>
    /// Loads a user with its details, applies a change and saves.
    /// </summary>
    /// <param name="id">User id</param>
    /// <param name="change">Change to apply</param>
    Task UpdateAsync(
        Guid id,
        Action<User> change,
        CancellationToken ct = default);
}
