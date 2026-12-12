using NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;

namespace NovaCore.Accounts.Application.Abstractions.Caching;

public interface IAccountSnapshotCache
{
    /// <summary>
    /// Reads the snapshot of an account, building and caching it when missing.
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <returns>The snapshot, or null when the account or its user is missing</returns>
    Task<AccountSnapshot?> GetAsync(
        Guid accountId,
        CancellationToken ct = default);

    /// <summary>
    /// Drops the cached snapshot of an account.
    /// </summary>
    /// <param name="accountId">Account id</param>
    Task InvalidateAsync(
        Guid accountId,
        CancellationToken ct = default);
}
