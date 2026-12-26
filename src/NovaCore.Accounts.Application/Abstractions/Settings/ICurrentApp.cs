namespace NovaCore.Accounts.Application.Abstractions.Settings;

/// <summary>
/// The app the current request comes from
/// </summary>
public interface ICurrentApp
{
    /// <summary>
    /// Gets the id of the app the client key of the request belongs to
    /// </summary>
    /// <returns>The app id, or null when the request carries no client key of an app</returns>
    Task<Guid?> GetAppIdAsync(CancellationToken ct = default);
}
