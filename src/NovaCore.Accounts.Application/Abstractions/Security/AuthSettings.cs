namespace NovaCore.Accounts.Application.Abstractions.Security;

public sealed class AuthSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Auth";

    /// <summary>How long a refresh token lasts.</summary>
    public TimeSpan RefreshTokenLifetime { get; set; } = TimeSpan.FromDays(30);
    /// <summary>Failed sign-ins that lock an account.</summary>
    public int MaxFailedLoginAttempts { get; set; } = 5;
    /// <summary>How long an email confirmation code stays valid.</summary>
    public TimeSpan EmailVerificationLifetime { get; set; } = TimeSpan.FromMinutes(15);
    /// <summary>Least time between two sends of a code.</summary>
    public TimeSpan EmailVerificationResendInterval { get; set; } = TimeSpan.FromMinutes(1);
    /// <summary>Wrong codes allowed per sent code.</summary>
    public int MaxEmailVerificationFailures { get; set; } = 5;
}
