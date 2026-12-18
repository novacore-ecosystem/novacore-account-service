using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRoleStatic;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed record SetRoleStaticRequest(bool IsStatic);

public sealed class SetRoleStaticEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Role Static API",
        "",
        "## User story",
        "As a root administrator, I mark a role as static or remove that mark.",
        "",
        "## Notes",
        "- Requires permission `Permissions.Root`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/roles/{id:guid}/static", async (
            [FromRoute] Guid id,
            [FromBody] SetRoleStaticRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetRoleStaticCommand(
                id,
                request.IsStatic);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(Permissions.Root)
        .WithSummary("Accounts_SetRoleStatic")
        .WithDisplayName("Set Role Static API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
