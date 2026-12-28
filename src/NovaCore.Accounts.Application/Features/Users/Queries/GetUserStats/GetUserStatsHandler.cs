using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.GetUserStats;

public sealed class GetUserStatsHandler(IUserReadService userReadService)
    : IQueryHandler<GetUserStatsQuery, UserStatsDto>
{
    public async Task<UserStatsDto> Handle(
        GetUserStatsQuery request,
        CancellationToken ct = default)
    {
        return await userReadService.GetStatsAsync(ct);
    }
}
