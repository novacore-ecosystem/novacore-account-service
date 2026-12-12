using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.GetCurrentUser;

namespace NovaCore.Accounts.API.Endpoints.Users;

public sealed class GetCurrentUserEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/users/me", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetCurrentUserQuery();
            var result = await sender.Send(query, ct);
            return ApiResponse<CurrentUserDto>.Ok(result);
        })
        .WithTags("Users")
        .RequireAuthorization()
        .WithSummary("Accounts_GetCurrentUser")
        .WithDisplayName("Get Current User API")
        .Produces<ApiResponse<CurrentUserDto>>();
    }
}
