namespace NovaCore.Accounts.Domain.Auth.Enums;

/// <summary>
/// Lifecycle state of an account
/// </summary>
public enum AccountStatus : byte
{
    /// <summary>Can sign in</summary>
    Active = 0,
    /// <summary>Turned off by the owner</summary>
    Inactive = 1,
    /// <summary>Blocked after failed sign-ins</summary>
    Locked = 2,
    /// <summary>Blocked by an administrator</summary>
    Suspended = 3,
    /// <summary>Removed</summary>
    Deleted = 4,
    /// <summary>Waits for an administrator to approve it</summary>
    PendingApproval = 5,
    /// <summary>Was invited and has not set a password yet</summary>
    Invited = 6,
}
