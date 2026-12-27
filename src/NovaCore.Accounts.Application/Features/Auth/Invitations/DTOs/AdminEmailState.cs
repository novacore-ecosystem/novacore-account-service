namespace NovaCore.Accounts.Application.Features.Auth.Invitations.DTOs;

/// <summary>
/// What an email means for the admins of an app
/// </summary>
public enum AdminEmailState
{
    /// <summary>No account uses it</summary>
    Available = 1,
    /// <summary>An admin who has not accepted the invitation</summary>
    Invited = 2,
    /// <summary>An admin of the app</summary>
    Admin = 3,
    /// <summary>Another account uses it</summary>
    Taken = 4,
}
