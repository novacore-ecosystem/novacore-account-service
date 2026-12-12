using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

public interface IAccountWriteService
{
    /// <summary>
    /// Stages a new account; the caller commits.
    /// </summary>
    /// <param name="account">Account to add</param>
    Task AddAsync(
        Account account,
        CancellationToken ct = default);

    /// <summary>
    /// Loads an account, applies a change and saves.
    /// </summary>
    /// <param name="id">Account id</param>
    /// <param name="change">Change to apply</param>
    Task UpdateAsync(
        Guid id,
        Action<Account> change,
        CancellationToken ct = default);
}
