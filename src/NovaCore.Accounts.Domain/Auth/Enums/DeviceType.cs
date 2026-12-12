namespace NovaCore.Accounts.Domain.Auth.Enums;

/// <summary>
/// Kind of device.
/// </summary>
public enum DeviceType : byte
{
    /// <summary>Desktop or laptop.</summary>
    Desktop = 0,
    /// <summary>Phone.</summary>
    Mobile = 1,
    /// <summary>Tablet.</summary>
    Tablet = 2,
    /// <summary>Anything else.</summary>
    Other = 3,
}
