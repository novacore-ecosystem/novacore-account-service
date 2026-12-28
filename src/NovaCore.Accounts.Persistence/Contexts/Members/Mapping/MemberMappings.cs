using NovaCore.Accounts.Application.Features.Members.DTOs;
using NovaCore.Accounts.Persistence.Contexts.Members.Models;

namespace NovaCore.Accounts.Persistence.Contexts.Members.Mapping;

internal static class MemberMappings
{
    /// <summary>
    /// Member shown to the team screens
    /// </summary>
    /// <param name="row">Member row</param>
    /// <returns>The member</returns>
    public static MemberDto ToDto(this MemberRow row)
        => new(
            row.Account.Id,
            row.DisplayName,
            row.Account.Email.Value,
            row.Account.Status.ToMemberStatus(),
            [.. row.RoleIds],
            [],
            row.Account.LastLoginAt,
            row.Account.CreatedAt);
}
