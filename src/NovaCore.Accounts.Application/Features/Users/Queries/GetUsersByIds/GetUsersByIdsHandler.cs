using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.GetUsersByIds;

public sealed class GetUsersByIdsHandler(
    IUserReadService userReadService,
    IAccountReadService accountReadService) : IQueryHandler<GetUsersByIdsQuery, UserLookupDto[]>
{
    public async Task<UserLookupDto[]> Handle(
        GetUsersByIdsQuery request,
        CancellationToken ct = default)
    {
        var ids = request.Ids.Distinct().ToArray();
        var users = (await userReadService.GetDetailsAsync(
            ids,
            ct)).ToDictionary(x => x.Id);
        var emails = await accountReadService.GetEmailsAsync(ids, ct);
        List<UserLookupDto> items = [];

        foreach (var id in ids)
        {
            if (!users.TryGetValue(id, out var user))
            {
                items.Add(new UserLookupDto(
                    id,
                    false,
                    string.Empty,
                    string.Empty,
                    null,
                    null,
                    null,
                    string.Empty,
                    string.Empty,
                    []));
                continue;
            }

            items.Add(new UserLookupDto(
                id,
                true,
                emails.GetValueOrDefault(id, string.Empty),
                user.Username,
                user.FirstName,
                user.MiddleName,
                user.LastName,
                user.DisplayName,
                user.Status.ToString(),
                await accountReadService.GetRoleCodesAsync(id, ct)));
        }

        return [.. items];
    }
}
