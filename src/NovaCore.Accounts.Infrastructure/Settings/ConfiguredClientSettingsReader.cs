using System.Security.Cryptography;
using System.Text;

using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Settings;

namespace NovaCore.Accounts.Infrastructure.Settings;

/// <summary>
/// Answers the root client key from configuration before the regular lookup
/// </summary>
/// <remarks>
/// The root client is internal and its key comes from the vault, not from an app record.
/// A key that does not match falls through to the inner reader. The root client belongs to the host, so it has no tenant.
/// </remarks>
public sealed class ConfiguredClientSettingsReader(
    IClientSettingsReader inner,
    IOptions<RootClientSettings> options) : IClientSettingsReader
{
    public async Task<ClientSettings> GetAsync(
        string? clientKey,
        CancellationToken ct = default)
    {
        var isRootKey = IsRootKey(clientKey);
        if (isRootKey) return ClientSettings.Default;

        return await inner.GetAsync(clientKey, ct);
    }

    private bool IsRootKey(string? clientKey)
    {
        var configured = options.Value.Key;
        var hasKeys = !string.IsNullOrWhiteSpace(configured)
            && !string.IsNullOrWhiteSpace(clientKey);
        if (!hasKeys) return false;

        // Fixed-time compare
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(configured.Trim()),
            Encoding.UTF8.GetBytes(clientKey!.Trim()));
    }
}
