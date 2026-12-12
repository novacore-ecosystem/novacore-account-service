namespace NovaCore.Accounts.Domain.Users.Enums;

/// <summary>
/// State of a verification.
/// </summary>
public enum VerificationStatus : byte
{
    /// <summary>Awaiting a decision.</summary>
    Pending = 1,
    /// <summary>Confirmed.</summary>
    Verified = 2,
    /// <summary>Refused.</summary>
    Rejected = 3,
    /// <summary>Timed out.</summary>
    Expired = 4,
}
