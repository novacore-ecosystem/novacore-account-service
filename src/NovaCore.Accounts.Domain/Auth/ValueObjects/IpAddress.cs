using System.Net;

namespace NovaCore.Accounts.Domain.Auth.ValueObjects;

/// <summary>
/// IPv4 or IPv6 address of a caller.
/// </summary>
public sealed class IpAddress : StringValueObject
{
    private IpAddress(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a value from a valid address.
    /// </summary>
    /// <param name="value">Address text</param>
    /// <returns>The value object</returns>
    public static IpAddress Create(string value)
    {
        Guard.NotEmpty(value, "IP address");

        if (!IPAddress.TryParse(value.Trim(), out _))
            throw ExceptionFactory.InvalidFormat("IP address is not a valid IPv4 or IPv6 address.");

        return new IpAddress(value.Trim());
    }
}
