namespace NovaCore.Accounts.Domain.Auth.Accounts;

/// <summary>
/// Record of one sign-in attempt.
/// </summary>
public sealed class LoginHistory : BaseEntity<Guid>
{
    /// <summary>Account that was targeted.</summary>
    public Guid AccountId { get; private set; }
    /// <summary>Device used, when known.</summary>
    public Guid? DeviceId { get; private set; }
    /// <summary>Address of the caller.</summary>
    public IpAddress IpAddress { get; private set; } = null!;
    /// <summary>Client description.</summary>
    public string? UserAgent { get; private set; }
    /// <summary>Outcome.</summary>
    public LoginResult Result { get; private set; }
    /// <summary>When it happened.</summary>
    public DateTime AttemptedAt { get; private set; }

    private LoginHistory()
    {
    }

    /// <summary>
    /// Records an attempt.
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="ipAddress">Address of the caller</param>
    /// <param name="result">Outcome</param>
    /// <param name="deviceId">Device id</param>
    /// <param name="userAgent">Client description</param>
    /// <returns>The record</returns>
    public static LoginHistory Record(
        Guid accountId,
        IpAddress ipAddress,
        LoginResult result,
        Guid? deviceId = null,
        string? userAgent = null)
        => new()
        {
            Id = Guid.CreateVersion7(),
            AccountId = accountId,
            DeviceId = deviceId,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            Result = result,
            AttemptedAt = DateTime.UtcNow,
        };
}
