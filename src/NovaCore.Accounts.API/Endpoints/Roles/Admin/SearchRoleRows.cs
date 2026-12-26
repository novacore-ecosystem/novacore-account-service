using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.SearchRoleRows;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed class SearchRoleRowsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Role Rows API",
        "",
        "## User story",
        "As a team admin, I page through roles and see how many permissions and members each has.",
        "",
        "## Notes",
        "- Requires permission `account-service:roles:view`.",
        "- `search` max 100 and matches the name. `page` starts at 1, `pageSize` is 1 to 100.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/roles/rows", async (
            [FromQuery] string? search,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new SearchRoleRowsQuery(
                search,
                page ?? 1,
                pageSize ?? 20);
            var result = await sender.Send(query, ct);
            return ApiResponse<RoleRowPageDto>.Ok(result);
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(AccountsPermissions.Role.View)
        .WithSummary("Accounts_SearchRoleRows")
        .WithDisplayName("Search Role Rows API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<RoleRowPageDto>>();
    }
}
