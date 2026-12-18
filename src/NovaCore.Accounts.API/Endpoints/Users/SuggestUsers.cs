using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.SuggestUsers;

namespace NovaCore.Accounts.API.Endpoints.Users;

public sealed class SuggestUsersEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Suggest Users API",
        "",
        "## User story",
        "As a user with the right permission, I can suggest users.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/users/suggestions", async (
            [FromQuery] string keyword,
            [FromQuery] string? roles,
            [FromQuery] int? limit,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new SuggestUsersQuery(
                keyword,
                SplitRoles(roles),
                limit ?? 10);
            var result = await sender.Send(query, ct);
            return ApiResponse<UserSuggestionDto[]>.Ok(result);
        })
        .WithTags("Users")
        .RequireAuthorization()
        .WithSummary("Accounts_SuggestUsers")
        .WithDisplayName("Suggest Users API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription("Light prefix search for input boxes. roles is a comma list of role codes the user must hold one of; the caller sets it fixed per input box.")
        .Produces<ApiResponse<UserSuggestionDto[]>>();
    }

    private static string[] SplitRoles(string? roles)
        => string.IsNullOrWhiteSpace(roles)
            ? []
            : roles.Split(
                ',',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
