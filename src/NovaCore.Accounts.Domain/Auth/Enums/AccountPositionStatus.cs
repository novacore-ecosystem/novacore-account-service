namespace NovaCore.Accounts.Domain.Auth.Enums;

/// <summary>
/// State of a position held by an account.
/// </summary>
public enum AccountPositionStatus : byte
{
    /// <summary>In effect.</summary>
    Active = 0,
    /// <summary>Withdrawn.</summary>
    Revoked = 1,
    /// <summary>Past its end.</summary>
    Expired = 2,
}
