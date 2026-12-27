using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRolePermissions;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed record SetRolePermissionsRequest(string[] Permissions);

public sealed class SetRolePermissionsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Role Permissions API",
        "",
        "## User story",
        "As an administrator, I replace the permissions of a role.",
        "",
        "## Notes",
        "- Requires permission `account-service:roles:assign-permission`.",
        "- Route values: `id`.",
        "- `permissions` is the full list of permission keys (see the permission list endpoint). Send an empty array to clear.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/roles/{id:guid}/permissions", async (
            [FromRoute] Guid id,
            [FromBody] SetRolePermissionsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetRolePermissionsCommand(
                id,
                request.Permissions);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(AccountsPermissions.Role.AssignPermission)
        .WithSummary("Accounts_SetRolePermissions")
        .WithDisplayName("Set Role Permissions API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
