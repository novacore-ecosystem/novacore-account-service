using Grpc.Core;

using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.GetUsersByIds;
using NovaCore.BuildingBlock.Contract.Grpc.Users.V1;

namespace NovaCore.Accounts.API.GrpcServices;

public sealed class UserGrpcServiceImpl(
    ISender sender) : UserGrpcService.UserGrpcServiceBase
{
    public override async Task<GetUserResponse> GetUser(
        GetUserRequest request,
        ServerCallContext context)
    {
        var item = (await Lookup(
            [request.UserId],
            context.CancellationToken)).FirstOrDefault();

        return item is null
            ? new GetUserResponse
            {
                Found = false,
                UserId = request.UserId,
            }
            : new GetUserResponse
            {
                Found = item.Found,
                UserId = item.UserId,
                Email = item.Email,
                UserName = item.UserName,
                FirstName = item.FirstName,
                MiddleName = item.MiddleName,
                LastName = item.LastName,
                DisplayName = item.DisplayName,
                PhoneNumber = item.PhoneNumber,
                Status = item.Status,
                Roles = { item.Roles },
            };
    }

    public override async Task<GetUsersResponse> GetUsers(
        GetUsersRequest request,
        ServerCallContext context)
    {
        var response = new GetUsersResponse();
        response.Items.AddRange(
            await Lookup(request.UserIds, context.CancellationToken));

        return response;
    }

    /// <summary>
    /// Looks the requested ids up; every valid id yields one item
    /// </summary>
    /// <param name="userIds">Ids as text</param>
    /// <returns>A collection of items</returns>
    private async Task<UserProfileItem[]> Lookup(
        IEnumerable<string> userIds,
        CancellationToken ct)
    {
        var ids = userIds
            .Select(x => Guid.TryParse(x, out var id)
                ? id
                : (Guid?)null)
            .OfType<Guid>()
            .ToArray();
        var query = new GetUsersByIdsQuery(ids);
        var users = await sender.Send(query, ct);

        return [.. users.Select(ToItem)];
    }

    /// <summary>
    /// Maps a lookup to its wire form
    /// </summary>
    /// <param name="user">Lookup result</param>
    /// <returns>The item</returns>
    private static UserProfileItem ToItem(UserLookupDto user) => new()
    {
        Found = user.Found,
        UserId = user.Id.ToString(),
        Email = user.Email,
        UserName = user.Username,
        FirstName = user.FirstName ?? string.Empty,
        MiddleName = user.MiddleName ?? string.Empty,
        LastName = user.LastName ?? string.Empty,
        DisplayName = user.DisplayName,
        Status = user.Status,
        Roles = { user.Roles },
    };
}
