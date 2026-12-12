namespace NovaCore.Accounts.Domain.Auth.Enums;

/// <summary>
/// Outcome of a sign-in attempt.
/// </summary>
public enum LoginResult : short
{
    /// <summary>Signed in.</summary>
    Success = 0,
    /// <summary>Wrong name or password.</summary>
    InvalidCredentials = 1,
    /// <summary>Account is locked.</summary>
    AccountLocked = 2,
    /// <summary>Account is suspended.</summary>
    AccountSuspended = 3,
}
