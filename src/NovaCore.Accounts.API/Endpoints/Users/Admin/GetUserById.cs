using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.GetUserById;

namespace NovaCore.Accounts.API.Endpoints.Users;

public sealed class GetUserByIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/users/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetUserByIdQuery(id);
            var result = await sender.Send(query, ct);
            return ApiResponse<UserDetailDto>.Ok(result);
        })
        .WithTags("Users")
        .RequirePermissions(AccountsPermissions.User.View)
        .WithSummary("Accounts_GetUserById")
        .WithDisplayName("Get User API")
        .Produces<ApiResponse<UserDetailDto>>();
    }
}
