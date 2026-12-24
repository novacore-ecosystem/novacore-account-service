using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.GetAppRegistrationRoles;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed class GetAppRegistrationRolesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get App Registration Roles API",
        "",
        "## User story",
        "As an administrator, I read the roles a user gets when they register through one app.",
        "",
        "## Notes",
        "- Requires permission `account-service:roles:view`.",
        "- Route values: `appId`. An empty list means the app has no list yet.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/apps/{appId:guid}/registration-roles", async (
            [FromRoute] Guid appId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetAppRegistrationRolesQuery(appId);
            var roleIds = await sender.Send(query, ct);
            return ApiResponse<Guid[]>.Ok(roleIds);
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(AccountsPermissions.Role.View)
        .WithSummary("Accounts_GetAppRegistrationRoles")
        .WithDisplayName("Get App Registration Roles API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid[]>>();
    }
}
