using NovaCore.Accounts.Domain.Auth.Accounts;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Services;

public interface IAccountAppReadService
{
    /// <summary>
    /// Finds the link between an account and an app
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="appId">App id</param>
    /// <returns>The link, or null</returns>
    Task<AccountApp?> FindAsync(
        Guid accountId,
        Guid appId,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the links of an account that still wait for confirmation
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <returns>A collection of links</returns>
    Task<AccountApp[]> ListPendingAsync(
        Guid accountId,
        CancellationToken ct = default);
}
