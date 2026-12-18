using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListPermissions;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed class ListPermissionsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Permissions API",
        "",
        "## User story",
        "As an administrator, I list every permission that can be given to a role.",
        "",
        "## Notes",
        "- Requires permission `permission:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/permissions", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListPermissionsQuery();
            var result = await sender.Send(query, ct);
            return ApiResponse<PermissionDto[]>.Ok(result);
        })
        .WithTags("Permissions (Admin)")
        .RequirePermissions(AccountsPermissions.Permission.View)
        .WithSummary("Accounts_ListPermissions")
        .WithDisplayName("List Permissions API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PermissionDto[]>>();
    }
}
