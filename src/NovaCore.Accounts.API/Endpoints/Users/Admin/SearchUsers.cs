using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.SearchUsers;

namespace NovaCore.Accounts.API.Endpoints.Users.Admin;

public sealed class SearchUsersEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Users API",
        "",
        "## User story",
        "As an administrator, I search and page through users.",
        "",
        "## Notes",
        "- Requires permission `user:view`.",
        "- `keyword` max 100. `page` starts at 1, `pageSize` is 1 to 100.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/users", async (
            [FromQuery] string? keyword,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new SearchUsersQuery(
                keyword,
                page ?? 1,
                pageSize ?? 20);
            var result = await sender.Send(query, ct);
            return ApiResponse<UserSearchResult>.Ok(result);
        })
        .WithTags("Users (Admin)")
        .RequirePermissions(AccountsPermissions.User.View)
        .WithSummary("Accounts_SearchUsers")
        .WithDisplayName("Search Users API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<UserSearchResult>>();
    }
}
