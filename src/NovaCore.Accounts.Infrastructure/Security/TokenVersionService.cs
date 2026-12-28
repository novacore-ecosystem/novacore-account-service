using Microsoft.Extensions.DependencyInjection;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.BuildingBlock.Caching;
using NovaCore.BuildingBlock.Caching.Keys;
using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.MultiTenancy.Settings;

namespace NovaCore.Accounts.Infrastructure.Security;

/// <summary>
/// Reads the versions an access token carries and the versions that are current
/// </summary>
/// <remarks>
/// The auth version of an account is cached for a short time, so a change reaches a running token within that time.
/// </remarks>
public sealed class TokenVersionService(
    ICurrentTenant currentTenant,
    ICurrentApp currentApp,
    IServiceProvider serviceProvider,
    ICacheService cacheService,
    IAccountReadService accountReadService) : ITokenVersionService
{
    private const string _authVersionKey = "accounts:auth-version:{0}";
    private static readonly TimeSpan _authVersionTtl = TimeSpan.FromSeconds(30);

    public async Task<TokenVersions> ForAccountAsync(
        Account account,
        CancellationToken ct = default)
    {
        return await BuildAsync(account.AuthVersion, ct);
    }

    public async Task<TokenVersions> CurrentAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        var key = CacheKey.Build(_authVersionKey, accountId);
        var cached = await cacheService.GetAsync<int?>(key, ct);
        var authVersion = cached
            ?? await accountReadService.GetAuthVersionAsync(accountId, ct);
        if (cached is null)
            await cacheService.SetAsync(
                key,
                authVersion,
                _authVersionTtl,
                ct);

        return await BuildAsync(authVersion, ct);
    }

    /// <summary>
    /// Adds the tenant and app versions of the current request
    /// </summary>
    /// <param name="authVersion">Auth version of the account</param>
    /// <returns>The versions</returns>
    private async Task<TokenVersions> BuildAsync(
        int authVersion,
        CancellationToken ct)
    {
        var appId = await currentApp.GetAppIdAsync(ct);
        var tenantVersion = currentTenant.Configuration?.Version ?? 0;
        var appScope = await ReadAppScopeAsync(appId, ct);

        return new TokenVersions(
            appId,
            tenantVersion,
            appScope,
            authVersion);
    }

    /// <summary>
    /// Reads the scope version the tenant published for an app
    /// </summary>
    /// <param name="appId">App id</param>
    /// <returns>The version, 0 when there is none</returns>
    private async Task<int> ReadAppScopeAsync(
        Guid? appId,
        CancellationToken ct)
    {
        var tenantKey = currentTenant.Configuration?.Key;
        var reader = serviceProvider.GetService<ITenantSettingReader>();
        if (tenantKey is null || reader is null || appId is null) return 0;

        var settings = await reader.GetAsync(tenantKey, ct);

        return settings.TryGetValue(PermissionSettingKeys.Version(appId.Value), out var value)
            && int.TryParse(value, out var version)
            ? version
            : 0;
    }
}
