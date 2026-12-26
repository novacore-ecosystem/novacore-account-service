using NovaCore.Accounts.Application.Features.Members.DTOs;

namespace NovaCore.Accounts.Application.Features.Members.Queries.SearchMembers;

public sealed record SearchMembersQuery(
    string? Search,
    MemberStatus? Status,
    Guid? RoleId,
    int PageNumber,
    int PageSize) : IQuery<MemberPageDto>;
