using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.GetUserStats;

namespace NovaCore.Accounts.API.Endpoints.Users.Admin;

public sealed class GetUserStatsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get User Stats API",
        "",
        "## User story",
        "As an administrator, I see how many users exist and in which state.",
        "",
        "## Notes",
        "- Requires permission `user:view`.",
        "- Counts the users of the current tenant only; deleted users are skipped.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/users/stats", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetUserStatsQuery();
            var result = await sender.Send(query, ct);
            return ApiResponse<UserStatsDto>.Ok(result);
        })
        .WithTags("Users (Admin)")
        .RequirePermissions(AccountsPermissions.User.View)
        .WithSummary("Accounts_GetUserStats")
        .WithDisplayName("Get User Stats API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<UserStatsDto>>();
    }
}
