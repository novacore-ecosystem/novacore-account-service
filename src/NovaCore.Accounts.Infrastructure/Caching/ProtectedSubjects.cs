using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.BuildingBlock.MultiTenancy.Context;

namespace NovaCore.Accounts.Infrastructure.Caching;

/// <summary>
/// Cached lists of root accounts and static roles, read on every sensitive request
/// </summary>
public sealed class ProtectedSubjects(
    ICacheService cacheService,
    IProtectedSubjectReadService readService,
    ICurrentTenant currentTenant,
    IOptions<AccountCacheSettings> options) : IProtectedSubjects
{
    private readonly TimeSpan _ttl = options.Value.ProtectedTtl;

    public async Task<bool> IsRootAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        var ids = await GetOrLoadAsync(
            Scope(AccountCacheKeys.RootAccounts),
            readService.GetRootAccountIdsAsync,
            ct);

        return ids.Contains(accountId);
    }

    public async Task<bool> IsStaticRoleAsync(
        Guid roleId,
        CancellationToken ct = default)
    {
        var ids = await GetOrLoadAsync(
            Scope(AccountCacheKeys.StaticRoles),
            readService.GetStaticRoleIdsAsync,
            ct);

        return ids.Contains(roleId);
    }

    public Task<bool> IsSystemAdminRoleAsync(
        Guid roleId,
        CancellationToken ct = default)
        => readService.IsSystemAdminRoleAsync(roleId, ct);

    public Task<bool> HoldsSystemAdminAsync(
        Guid accountId,
        CancellationToken ct = default)
        => readService.HoldsSystemAdminAsync(accountId, ct);

    public Task<bool> HoldsStaticRoleAsync(
        Guid accountId,
        CancellationToken ct = default)
        => readService.HoldsStaticRoleAsync(accountId, ct);

    public async Task RefreshAsync(CancellationToken ct = default)
    {
        await cacheService.RemoveManyAsync(
            [
                Scope(AccountCacheKeys.RootAccounts),
                Scope(AccountCacheKeys.StaticRoles),
            ],
            ct);
    }

    /// <summary>
    /// Reads a list from the cache or loads and caches it
    /// </summary>
    /// <param name="key">Cache key</param>
    /// <param name="load">Loads the list from the database</param>
    /// <returns>The ids</returns>
    private async Task<HashSet<Guid>> GetOrLoadAsync(
        string key,
        Func<CancellationToken, Task<Guid[]>> load,
        CancellationToken ct)
    {
        var cached = await cacheService.GetAsync<Guid[]>(key, ct);
        if (cached is not null) return [.. cached];

        var ids = await load(ct);

        await cacheService.SetAsync(
            key,
            ids,
            _ttl,
            ct);

        return [.. ids];
    }

    private string Scope(string key)
        => AccountCacheKeys.ForTenant(key, currentTenant.Id);
}
