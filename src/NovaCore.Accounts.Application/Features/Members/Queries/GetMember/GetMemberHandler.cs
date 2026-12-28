using NovaCore.Accounts.Application.Abstractions.Persistence.Members;
using NovaCore.Accounts.Application.Features.Members.DTOs;

namespace NovaCore.Accounts.Application.Features.Members.Queries.GetMember;

public sealed class GetMemberHandler(IMemberReadService memberReadService)
    : IQueryHandler<GetMemberQuery, MemberDto>
{
    public async Task<MemberDto> Handle(
        GetMemberQuery request,
        CancellationToken ct = default)
    {
        return await memberReadService.GetAsync(request.Id, ct)
            ?? throw new NotFoundException("Member", request.Id);
    }
}
