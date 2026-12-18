using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.DeleteRole;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed class DeleteRoleEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Role API",
        "",
        "## User story",
        "As a user with the right permission, I can delete role.",
        "",
        "## Notes",
        "- Requires permission `role:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/roles/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteRoleCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(AccountsPermissions.Role.Manage)
        .WithSummary("Accounts_DeleteRole")
        .WithDisplayName("Delete Role API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
