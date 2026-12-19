using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.GetRole;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed class GetRoleEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Role API",
        "",
        "## User story",
        "As an administrator, I read one role with its permissions.",
        "",
        "## Notes",
        "- Requires permission `role:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/roles/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetRoleQuery(id);
            var result = await sender.Send(query, ct);
            return ApiResponse<RoleDetailDto>.Ok(result);
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(AccountsPermissions.Role.View)
        .WithSummary("Accounts_GetRole")
        .WithDisplayName("Get Role API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<RoleDetailDto>>();
    }
}
