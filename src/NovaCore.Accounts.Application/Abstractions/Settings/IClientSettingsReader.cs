namespace NovaCore.Accounts.Application.Abstractions.Settings;

public interface IClientSettingsReader
{
    /// <summary>
    /// Reads the settings of the client a request comes from.
    /// </summary>
    /// <param name="clientKey">Key the client presents; null when none</param>
    /// <returns>The settings, or the default when no key was presented</returns>
    Task<ClientSettings> GetAsync(
        string? clientKey,
        CancellationToken ct = default);
}
