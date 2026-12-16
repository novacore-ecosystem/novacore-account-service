using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.UpdateRole;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed record UpdateRoleRequest(
    string Name,
    string? Description);

public sealed class UpdateRoleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/roles/{id:guid}",
                async (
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
            .RequirePermissions(AccountsPermissions.Role.Manage)
            .WithSummary("Accounts_UpdateRole")
            .WithDisplayName("Update Role API")
            .Produces<ApiResponse<object>>();
    }
}
