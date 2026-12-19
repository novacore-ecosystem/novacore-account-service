using NovaCore.Accounts.Domain.Auth.Constants;

namespace NovaCore.Accounts.Domain.Auth.Accounts;

/// <summary>
/// Device an account signed in from
/// </summary>
public sealed class Device : BaseEntity<Guid>
{
    /// <summary>Account that uses the device</summary>
    public Guid AccountId { get; private set; }
    /// <summary>Stable identifier reported by the client</summary>
    public string Fingerprint { get; private set; } = string.Empty;
    /// <summary>Display name</summary>
    public string DeviceName { get; private set; } = SessionDefaults.UnknownDeviceName;
    /// <summary>Kind of device</summary>
    public DeviceType DeviceType { get; private set; }
    /// <summary>Operating system or browser</summary>
    public string? Platform { get; private set; }
    /// <summary>Whether the owner trusts it</summary>
    public bool IsTrusted { get; private set; }
    /// <summary>Last time it was seen</summary>
    public DateTime LastSeenAt { get; private set; }

    private Device()
    {
    }

    /// <summary>
    /// Registers a device
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="fingerprint">Client identifier</param>
    /// <param name="deviceName">Display name</param>
    /// <param name="deviceType">Kind of device</param>
    /// <param name="platform">Operating system or browser</param>
    /// <returns>The device</returns>
    public static Device Create(
        Guid accountId,
        string fingerprint,
        string? deviceName,
        DeviceType deviceType,
        string? platform = null)
    {
        Guard.NotEmpty(fingerprint, "Device fingerprint");

        return new Device
        {
            Id = Guid.CreateVersion7(),
            AccountId = accountId,
            Fingerprint = fingerprint,
            DeviceName = string.IsNullOrWhiteSpace(deviceName)
                ? SessionDefaults.UnknownDeviceName
                : deviceName,
            DeviceType = deviceType,
            Platform = platform,
            LastSeenAt = DateTime.UtcNow,
        };
    }

    // ============================================================================
    // Trust and activity
    // Owner decisions and usage.
    // ============================================================================
    #region Trust and activity

    /// <summary>
    /// Trusts the device
    /// </summary>
    public void Trust() => IsTrusted = true;

    /// <summary>
    /// Stops trusting the device
    /// </summary>
    public void Untrust() => IsTrusted = false;

    /// <summary>
    /// Records that the device was used
    /// </summary>
    public void RecordActivity() => LastSeenAt = DateTime.UtcNow;

    #endregion
}
