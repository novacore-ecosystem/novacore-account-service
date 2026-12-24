using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetAppRegistrationRoles;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed record SetAppRegistrationRolesRequest(Guid[] RoleIds);

public sealed class SetAppRegistrationRolesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set App Registration Roles API",
        "",
        "## User story",
        "As an administrator, I choose the roles a user gets when they register through one app.",
        "",
        "## Notes",
        "- Requires permission `account-service:roles:set-default`.",
        "- Route values: `appId`. The list replaces the current one; an empty list gives new users no roles.",
        "- While an app has no list, registration falls back to the roles marked default (temporary).",
        "- Unknown role ids return 404.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/apps/{appId:guid}/registration-roles", async (
            [FromRoute] Guid appId,
            [FromBody] SetAppRegistrationRolesRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetAppRegistrationRolesCommand(
                appId,
                request.RoleIds);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(AccountsPermissions.Role.SetDefault)
        .WithSummary("Accounts_SetAppRegistrationRoles")
        .WithDisplayName("Set App Registration Roles API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
