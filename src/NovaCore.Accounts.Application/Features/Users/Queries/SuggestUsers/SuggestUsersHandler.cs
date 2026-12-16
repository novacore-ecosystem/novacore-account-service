using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.SuggestUsers;

public sealed class SuggestUsersHandler(
    IUserReadService userReadService) : IQueryHandler<SuggestUsersQuery, UserSuggestionDto[]>
{
    public async Task<UserSuggestionDto[]> Handle(
        SuggestUsersQuery request,
        CancellationToken ct = default)
    {
        var keyword = request.Keyword.Trim();

        return await userReadService.SuggestAsync(
            keyword,
            request.RoleCodes,
            request.Limit,
            ct);
    }
}
