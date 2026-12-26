namespace NovaCore.Accounts.Application.Features.Members.DTOs;

/// <summary>
/// State of a team member as the team screens show it
/// </summary>
public enum MemberStatus
{
    /// <summary>Can sign in</summary>
    Active = 1,
    /// <summary>Waits for an administrator to approve it</summary>
    Pending = 2,
    /// <summary>Was invited and has not accepted yet</summary>
    Invited = 3,
    /// <summary>Cannot sign in</summary>
    Disabled = 4,
}
