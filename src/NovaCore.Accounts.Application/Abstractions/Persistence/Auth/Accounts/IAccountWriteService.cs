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
}
