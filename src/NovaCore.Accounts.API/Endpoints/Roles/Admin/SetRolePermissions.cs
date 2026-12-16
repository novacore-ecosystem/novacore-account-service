using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRolePermissions;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed record SetRolePermissionsRequest(string[] Permissions);

public sealed class SetRolePermissionsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/roles/{id:guid}/permissions",
                async (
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
            .RequirePermissions(AccountsPermissions.Role.Manage)
            .WithSummary("Accounts_SetRolePermissions")
            .WithDisplayName("Set Role Permissions API")
            .Produces<ApiResponse<object>>();
    }
}
