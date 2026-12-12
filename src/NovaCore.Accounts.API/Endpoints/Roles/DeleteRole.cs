using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.DeleteRole;

namespace NovaCore.Accounts.API.Endpoints.Roles;

public sealed class DeleteRoleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/roles/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteRoleCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Roles")
        .RequirePermissions(AccountsPermissions.Role.Manage)
        .WithSummary("Accounts_DeleteRole")
        .WithDisplayName("Delete Role API")
        .Produces<ApiResponse<object>>();
    }
}
