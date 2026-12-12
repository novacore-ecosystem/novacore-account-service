namespace NovaCore.Accounts.Application.Abstractions.Security;

public sealed class AuthSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Auth";

    /// <summary>How long a refresh token lasts.</summary>
    public TimeSpan RefreshTokenLifetime { get; set; } = TimeSpan.FromDays(30);
    /// <summary>Failed sign-ins that lock an account.</summary>
    public int MaxFailedLoginAttempts { get; set; } = 5;
}
