using NovaCore.Accounts.Application.Features.Members.DTOs;
using NovaCore.Accounts.Domain.Auth.Enums;

namespace NovaCore.Accounts.Persistence.Contexts.Members.Mapping;

/// <summary>
/// The one rule of which account statuses make which team status
/// </summary>
internal static class MemberStatusMappings
{
    /// <summary>
    /// Account statuses counted as one team status
    /// </summary>
    /// <param name="status">Team status</param>
    /// <returns>A collection of account statuses</returns>
    public static AccountStatus[] ToAccountStatuses(this MemberStatus status)
        => status switch
        {
            MemberStatus.Active => [AccountStatus.Active],
            MemberStatus.Pending => [AccountStatus.PendingApproval],
            MemberStatus.Invited => [AccountStatus.Invited],
            _ => [AccountStatus.Inactive, AccountStatus.Locked, AccountStatus.Suspended],
        };

    /// <summary>
    /// Team status of an account status
    /// </summary>
    /// <param name="status">Account status</param>
    /// <returns>The team status</returns>
    public static MemberStatus ToMemberStatus(this AccountStatus status)
        => status switch
        {
            AccountStatus.Active => MemberStatus.Active,
            AccountStatus.PendingApproval => MemberStatus.Pending,
            AccountStatus.Invited => MemberStatus.Invited,
            _ => MemberStatus.Disabled,
        };
}
