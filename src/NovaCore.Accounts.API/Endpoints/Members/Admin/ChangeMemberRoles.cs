using NovaCore.Accounts.Application.Features.Members.Commands.ChangeMemberRoles;

namespace NovaCore.Accounts.API.Endpoints.Members.Admin;

public sealed record ChangeMemberRolesRequest(
    Guid[]? Grant,
    Guid[]? Revoke);

public sealed class ChangeMemberRolesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Change Member Roles API",
        "",
        "## User story",
        "As a team admin, I add and remove the roles of a member.",
        "",
        "## Notes",
        "- Requires permission `account-service:accounts:assign-role`.",
        "- Route values: `id`. Applies a delta: `grant` adds roles, `revoke` removes them.",
        "- The caller must hold every permission of the roles added and each must be inside the tenant scope (403 otherwise).",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/members/{id:guid}/roles", async (
            [FromRoute] Guid id,
            [FromBody] ChangeMemberRolesRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ChangeMemberRolesCommand(
                id,
                request.Grant ?? [],
                request.Revoke ?? []);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Members (Admin)")
        .RequirePermissions(AccountsPermissions.Account.AssignRole)
        .WithSummary("Accounts_ChangeMemberRoles")
        .WithDisplayName("Change Member Roles API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
