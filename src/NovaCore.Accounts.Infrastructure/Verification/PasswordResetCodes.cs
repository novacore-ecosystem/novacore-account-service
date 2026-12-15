using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Infrastructure.Caching;
using NovaCore.BuildingBlock.Caching;
using NovaCore.BuildingBlock.Caching.Keys;

namespace NovaCore.Accounts.Infrastructure.Verification;

/// <summary>
/// Keeps password reset code hashes in the cache until they expire.
/// </summary>
public sealed class PasswordResetCodes(ICacheService cacheService) : IPasswordResetCodes
{
    public async Task StoreAsync(
        Guid accountId,
        string codeHash,
        TimeSpan lifetime,
        CancellationToken ct = default)
    {
        var key = CacheKey.Build(AccountCacheKeys.PasswordResetCode, accountId);

        await cacheService.SetAsync(
            key,
            codeHash,
            lifetime,
            ct);
    }

    public async Task<bool> TryConsumeAsync(
        Guid accountId,
        string codeHash,
        CancellationToken ct = default)
    {
        var key = CacheKey.Build(AccountCacheKeys.PasswordResetCode, accountId);

        var stored = await cacheService.GetAsync<string>(key, ct);
        var isCodeSame = string.Equals(
            stored,
            codeHash,
            StringComparison.Ordinal);
        if (!isCodeSame)
            return false;

        await cacheService.RemoveAsync(key, ct);

        return true;
    }
}
