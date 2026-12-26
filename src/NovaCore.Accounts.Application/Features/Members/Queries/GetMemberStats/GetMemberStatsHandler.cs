using NovaCore.Accounts.Application.Abstractions.Persistence.Members;
using NovaCore.Accounts.Application.Features.Members.DTOs;

namespace NovaCore.Accounts.Application.Features.Members.Queries.GetMemberStats;

public sealed class GetMemberStatsHandler(IMemberReadService memberReadService)
    : IQueryHandler<GetMemberStatsQuery, MemberStatsDto>
{
    public Task<MemberStatsDto> Handle(
        GetMemberStatsQuery request,
        CancellationToken ct = default)
        => memberReadService.GetStatsAsync(ct);
}
