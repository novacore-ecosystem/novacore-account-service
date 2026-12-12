namespace NovaCore.Accounts.Domain.Auth.Enums;

/// <summary>
/// State of a session.
/// </summary>
public enum SessionStatus : byte
{
    /// <summary>In use.</summary>
    Active = 0,
    /// <summary>Past its end.</summary>
    Expired = 1,
    /// <summary>Revoked before its end.</summary>
    Revoked = 2,
    /// <summary>Ended by the user.</summary>
    LoggedOut = 3,
}
