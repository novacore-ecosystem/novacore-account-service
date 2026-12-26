using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Abstractions.Security;

/// <summary>
/// Reads the versions an access token carries and the versions that are current
/// </summary>
public interface ITokenVersionService
{
    /// <summary>
    /// Gets the versions to put into a token issued now
    /// </summary>
    /// <param name="account">Account the token is for</param>
    /// <returns>The versions</returns>
    Task<TokenVersions> ForAccountAsync(
        Account account,
        CancellationToken ct = default);

    /// <summary>
    /// Gets the versions that are current for an account on this request
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <returns>The versions</returns>
    Task<TokenVersions> CurrentAsync(
        Guid accountId,
        CancellationToken ct = default);
}
