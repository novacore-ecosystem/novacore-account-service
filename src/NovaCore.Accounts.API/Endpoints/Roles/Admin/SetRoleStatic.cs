using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRoleStatic;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.API.Endpoints.Roles;

public sealed record SetRoleStaticRequest(bool IsStatic);

public sealed class SetRoleStaticEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/roles/{id:guid}/static", async (
            [FromRoute] Guid id,
            [FromBody] SetRoleStaticRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetRoleStaticCommand(id, request.IsStatic);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Roles")
        .RequirePermissions(Permissions.Root)
        .WithSummary("Accounts_SetRoleStatic")
        .WithDisplayName("Set Role Static API")
        .Produces<ApiResponse<object>>();
    }
}
