namespace NovaCore.Accounts.Domain.Users.Enums;

/// <summary>
/// Lifecycle state of a user.
/// </summary>
public enum UserStatus : byte
{
    /// <summary>In good standing.</summary>
    Active = 1,
    /// <summary>Turned off.</summary>
    Inactive = 2,
    /// <summary>Blocked by an administrator.</summary>
    Suspended = 3,
    /// <summary>Blocked after failed sign-ins.</summary>
    Locked = 4,
    /// <summary>Waiting to be verified.</summary>
    PendingVerification = 5,
    /// <summary>Removed.</summary>
    Deleted = 6,
}
