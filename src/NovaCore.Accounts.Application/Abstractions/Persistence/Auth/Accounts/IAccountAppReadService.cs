using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

public interface IAccountAppReadService
{
    /// <summary>
    /// Finds the link between an account and an app.
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="appId">App id</param>
    /// <returns>The link, or null</returns>
    Task<AccountApp?> FindAsync(
        Guid accountId,
        Guid appId,
        CancellationToken ct = default);
}
