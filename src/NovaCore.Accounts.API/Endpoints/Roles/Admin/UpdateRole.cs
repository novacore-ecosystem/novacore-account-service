using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.UpdateRole;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed record UpdateRoleRequest(
    string Name,
    string? Description);

public sealed class UpdateRoleEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Role API",
        "",
        "## User story",
        "As an administrator, I change the name and description of a role.",
        "",
        "## Notes",
        "- Requires permission `account-service:roles:update`.",
        "- Route values: `id`.",
        "- `name` max 100, `description` max 500. The role code cannot change.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/roles/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateRoleRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateRoleCommand(
                id,
                request.Name,
                request.Description);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(AccountsPermissions.Role.Update)
        .WithSummary("Accounts_UpdateRole")
        .WithDisplayName("Update Role API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
