using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListRoles;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed class ListRolesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Roles API",
        "",
        "## User story",
        "As a user with the right permission, I can list roles.",
        "",
        "## Notes",
        "- Requires permission `role:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/roles", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListRolesQuery();
            var result = await sender.Send(query, ct);
            return ApiResponse<RoleDto[]>.Ok(result);
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(AccountsPermissions.Role.View)
        .WithSummary("Accounts_ListRoles")
        .WithDisplayName("List Roles API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<RoleDto[]>>();
    }
}
