using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.GetCurrentUserDetail;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed class GetMeDetailEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Me Detail API",
        "",
        "## User story",
        "As a signed-in user, I read my full account and profile details.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/me/detail", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetCurrentUserDetailQuery();
            var result = await sender.Send(query, ct);
            return ApiResponse<CurrentUserDetailDto>.Ok(result);
        })
        .WithTags("Me")
        .RequireAuthorization()
        .WithSummary("Accounts_GetMeDetail")
        .WithDisplayName("Get Me Detail API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription("Full profile for the profile page and the edit form; /me returns the light version for app start.")
        .Produces<ApiResponse<CurrentUserDetailDto>>();
    }
}
