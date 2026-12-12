using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

public interface IAccountAppWriteService
{
    /// <summary>
    /// Stages a new link; the caller commits.
    /// </summary>
    /// <param name="link">Link to add</param>
    Task AddAsync(
        AccountApp link,
        CancellationToken ct = default);

    /// <summary>
    /// Loads a link, applies a change and saves.
    /// </summary>
    /// <param name="id">Link id</param>
    /// <param name="change">Change to apply</param>
    Task UpdateAsync(
        Guid id,
        Action<AccountApp> change,
        CancellationToken ct = default);
}
