using NovaCore.Accounts.Application.Abstractions.Persistence.Members;
using NovaCore.Accounts.Application.Features.Members.DTOs;

namespace NovaCore.Accounts.Application.Features.Members.Queries.SearchMembers;

public sealed class SearchMembersHandler(IMemberReadService memberReadService)
    : IQueryHandler<SearchMembersQuery, MemberPageDto>
{
    public async Task<MemberPageDto> Handle(
        SearchMembersQuery request,
        CancellationToken ct = default)
    {
        return await memberReadService.SearchAsync(
            request.Search?.Trim(),
            request.Status,
            request.RoleId,
            request.PageNumber,
            request.PageSize,
            ct);
    }
}
