using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;
using NovaCore.BuildingBlock.Caching.Keys;
using PlatformPermissions = NovaCore.BuildingBlock.SharedKernel.Constants.Permissions;

namespace NovaCore.Accounts.Infrastructure.Caching;

/// <summary>
/// Short-lived cache of the merged account data that most requests need
/// </summary>
/// <remarks>
/// Role and permission changes are not pushed to it; they reach callers when the entry expires.
/// </remarks>
public sealed class AccountSnapshotCache(
    ICacheService cacheService,
    IUserReadService userReadService,
    IAccountReadService accountReadService,
    ICurrentApp currentApp,
    IOptions<AccountCacheSettings> options) : IAccountSnapshotCache
{
    private readonly TimeSpan _ttl = options.Value.SnapshotTtl;

    public async Task<AccountSnapshot?> GetAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        var appId = await currentApp.GetAppIdAsync(ct);
        var key = CacheKey.Build(
            AccountCacheKeys.Snapshot,
            accountId,
            appId?.ToString("D") ?? AccountCacheKeys.NoApp);
        var cached = await cacheService.GetAsync<AccountSnapshot>(key, ct);
        if (cached is not null) return cached;

        var snapshot = await BuildAsync(accountId, appId, ct);
        if (snapshot is not null)
            await cacheService.SetAsync(
                key,
                snapshot,
                _ttl,
                ct);

        return snapshot;
    }

    public async Task InvalidateAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        await cacheService.RemoveByPatternAsync(
            CacheKey.Build(AccountCacheKeys.SnapshotsOfAccount, accountId),
            ct);
    }

    /// <summary>
    /// Merges user, account, roles and permissions from the database
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="appId">App whose roles count</param>
    /// <returns>The snapshot, or null when the account or its user is missing</returns>
    private async Task<AccountSnapshot?> BuildAsync(
        Guid accountId,
        Guid? appId,
        CancellationToken ct)
    {
        var user = await userReadService.GetDetailAsync(accountId, ct);
        var account = await accountReadService.FindByIdAsync(accountId, ct);
        if (user is null || account is null) return null;

        var roles = await accountReadService.GetRolesAsync(accountId, ct);
        var permissions = await accountReadService.GetEffectivePermissionsAsync(
            accountId,
            appId,
            ct);

        return new AccountSnapshot(
            accountId,
            account.Username,
            account.Email.Value,
            account.EmailConfirmed,
            permissions.Contains(PlatformPermissions.Root),
            user,
            roles,
            permissions);
    }
}
