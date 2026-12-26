using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.MultiTenancy.Grpc.ClientSettings;

namespace NovaCore.Accounts.Infrastructure.Settings;

/// <summary>
/// Reads client settings through memory, the shared cache and the tenant service
/// </summary>
/// <remarks>
/// A key the tenant service does not accept is rejected.
/// </remarks>
public sealed class CachedClientSettingsReader(
    IClientSettingsReader<ClientSettings> reader) : Application.Abstractions.Settings.IClientSettingsReader
{
    public async Task<ClientSettings> GetAsync(
        string? clientKey,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(clientKey)) return ClientSettings.Default;

        var settings = await reader.FindAsync(clientKey, ct);

        return settings
            ?? throw new UnauthorizedException("The client is unknown or no longer allowed.");
    }
}
