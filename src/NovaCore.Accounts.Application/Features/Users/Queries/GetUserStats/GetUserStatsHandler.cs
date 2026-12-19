using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.GetUserStats;

public sealed class GetUserStatsHandler(IUserReadService userReadService)
    : IQueryHandler<GetUserStatsQuery, UserStatsDto>
{
    public Task<UserStatsDto> Handle(
        GetUserStatsQuery request,
        CancellationToken ct = default)
        => userReadService.GetStatsAsync(ct);
}
