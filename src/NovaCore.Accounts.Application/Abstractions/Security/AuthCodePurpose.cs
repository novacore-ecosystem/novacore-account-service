namespace NovaCore.Accounts.Application.Abstractions.Security;

public enum AuthCodePurpose
{
    /// <summary>Confirms the email of a new account</summary>
    EmailConfirmation = 0,
    /// <summary>Confirms the link of an account to an app</summary>
    AppLink = 1,
    /// <summary>Confirms a new email address</summary>
    EmailChange = 2,
    /// <summary>Authorizes a password reset</summary>
    PasswordReset = 3,
    /// <summary>Accepts an invitation to join</summary>
    Invitation = 4,
}
