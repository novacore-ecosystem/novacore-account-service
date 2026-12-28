using NovaCore.Accounts.Application.Abstractions.Persistence.Members;
using NovaCore.Accounts.Application.Features.Members.DTOs;

namespace NovaCore.Accounts.Application.Features.Members.Queries.GetMemberStats;

public sealed class GetMemberStatsHandler(IMemberReadService memberReadService)
    : IQueryHandler<GetMemberStatsQuery, MemberStatsDto>
{
    public async Task<MemberStatsDto> Handle(
        GetMemberStatsQuery request,
        CancellationToken ct = default)
    {
        return await memberReadService.GetStatsAsync(ct);
    }
}
