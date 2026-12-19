using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.SuggestUsers;

namespace NovaCore.Accounts.API.Endpoints.Users;

public sealed class SuggestUsersEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Suggest Users API",
        "",
        "## User story",
        "As a signed-in user, I look up people by name for mentions and pickers.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- `keyword` is 2 to 100 characters, `limit` is 1 to 20. `roles` is an optional comma separated list of role codes (only a few allowed).",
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
