using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRoleDefault;

namespace NovaCore.Accounts.API.Endpoints.Roles;

public sealed record SetRoleDefaultRequest(bool IsDefault);

public sealed class SetRoleDefaultEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/roles/{id:guid}/default", async (
            [FromRoute] Guid id,
            [FromBody] SetRoleDefaultRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetRoleDefaultCommand(id, request.IsDefault);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Roles")
        .RequirePermissions(AccountsPermissions.Role.SetDefault)
        .WithSummary("Accounts_SetRoleDefault")
        .WithDisplayName("Set Role Default API")
        .Produces<ApiResponse<object>>();
    }
}
