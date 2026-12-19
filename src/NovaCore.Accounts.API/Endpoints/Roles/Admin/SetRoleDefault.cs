using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRoleDefault;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed record SetRoleDefaultRequest(bool IsDefault);

public sealed class SetRoleDefaultEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Role Default API",
        "",
        "## User story",
        "As an administrator, I mark a role as default for new accounts, or remove that mark.",
        "",
        "## Notes",
        "- Requires permission `role:set-default`.",
        "- Route values: `id`.",
        "- At least one role must stay default (409).",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/roles/{id:guid}/default", async (
            [FromRoute] Guid id,
            [FromBody] SetRoleDefaultRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetRoleDefaultCommand(
                id,
                request.IsDefault);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(AccountsPermissions.Role.SetDefault)
        .WithSummary("Accounts_SetRoleDefault")
        .WithDisplayName("Set Role Default API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
