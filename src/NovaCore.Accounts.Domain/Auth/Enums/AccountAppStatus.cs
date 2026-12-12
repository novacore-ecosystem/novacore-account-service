namespace NovaCore.Accounts.Domain.Auth.Enums;

/// <summary>
/// State of the link between an account and an app.
/// </summary>
public enum AccountAppStatus : byte
{
    /// <summary>Waiting for the owner of the email to confirm.</summary>
    PendingVerification = 0,
    /// <summary>Allowed to sign in to the app.</summary>
    Active = 1,
    /// <summary>Switched off by an administrator.</summary>
    Disabled = 2,
}
