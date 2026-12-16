using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.SearchUsers;

public sealed class SearchUsersHandler(
    IUserReadService userReadService,
    IAccountReadService accountReadService) : IQueryHandler<SearchUsersQuery, UserSearchResult>
{
    public async Task<UserSearchResult> Handle(
        SearchUsersQuery request,
        CancellationToken ct = default)
    {
        var skip = (request.Page - 1) * request.PageSize;

        var found = await userReadService.SearchAsync(
            request.Keyword?.Trim(),
            skip,
            request.PageSize,
            ct);
        var emails = await accountReadService.GetEmailsAsync(
            [.. found.Items.Select(x => x.Id)],
            ct);
        var items = found.Items
            .Select(x => x with { Email = emails.GetValueOrDefault(x.Id) });

        return new UserSearchResult([.. items], found.Total);
    }
}
