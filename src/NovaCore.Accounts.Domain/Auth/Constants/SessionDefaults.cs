namespace NovaCore.Accounts.Domain.Auth.Constants;

/// <summary>
/// Default values of sessions and devices.
/// </summary>
public static class SessionDefaults
{
    /// <summary>Name given to a device that reports none.</summary>
    public const string UnknownDeviceName = "Unknown Device";
    /// <summary>How long a session lasts.</summary>
    public static readonly TimeSpan DefaultLifetime = TimeSpan.FromDays(30);
}
