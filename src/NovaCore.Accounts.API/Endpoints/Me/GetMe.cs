using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.GetCurrentUser;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed class GetMeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Me API",
        "",
        "## User story",
        "As a signed-in user, I read my basic account summary.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/me", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetCurrentUserQuery();
            var result = await sender.Send(query, ct);
            return ApiResponse<CurrentUserDto>.Ok(result);
        })
        .WithTags("Me")
        .RequireAuthorization()
        .WithSummary("Accounts_GetMe")
        .WithDisplayName("Get Me API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<CurrentUserDto>>();
    }
}
