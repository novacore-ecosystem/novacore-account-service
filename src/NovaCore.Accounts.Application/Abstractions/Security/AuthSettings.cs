namespace NovaCore.Accounts.Application.Abstractions.Security;

public sealed class AuthSettings
{
    /// <summary>Configuration section name</summary>
    public const string Section = "Auth";

    /// <summary>How long a refresh token lasts</summary>
    public TimeSpan RefreshTokenLifetime { get; set; } = TimeSpan.FromDays(30);
    /// <summary>Wrong passwords allowed before sign-in is paused</summary>
    public int LoginMaxFailures { get; set; } = 5;
    /// <summary>How long sign-in stays paused after too many wrong passwords</summary>
    public TimeSpan LoginLockDuration { get; set; } = TimeSpan.FromMinutes(5);
    /// <summary>How long an emailed code stays valid</summary>
    public TimeSpan EmailVerificationLifetime { get; set; } = TimeSpan.FromMinutes(15);
    /// <summary>How long an invitation code stays valid</summary>
    public TimeSpan InvitationLifetime { get; set; } = TimeSpan.FromDays(7);
    /// <summary>Least time between two sends of a code to the same subject</summary>
    public TimeSpan CodeResendInterval { get; set; } = TimeSpan.FromMinutes(1);
    /// <summary>Wrong codes allowed before code entry is paused</summary>
    public int CodeMaxFailures { get; set; } = 3;
    /// <summary>How long code entry stays paused after too many wrong codes</summary>
    public TimeSpan CodeLockDuration { get; set; } = TimeSpan.FromMinutes(1);
}
