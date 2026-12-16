using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Caching;
using NovaCore.BuildingBlock.Caching.Keys;

namespace NovaCore.Accounts.Infrastructure.Settings;

/// <summary>
/// Reads the client settings the tenant service keeps in the shared cache
/// </summary>
/// <remarks>
/// A key without an entry is rejected: the entry is removed when the client stops being usable.
/// </remarks>
public sealed class ClientSettingsReader(
    ICacheService cacheService) : IClientSettingsReader
{
    private const string _keyFormat = "client-settings:{0}";

    public async Task<ClientSettings> GetAsync(
        string? clientKey,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(clientKey)) return ClientSettings.Default;

        var settings = await cacheService.GetAsync<ClientSettings>(
            CacheKey.Build(_keyFormat, clientKey.Trim()),
            ct);

        return settings
            ?? throw new UnauthorizedException("The client is unknown or no longer allowed.");
    }
}
