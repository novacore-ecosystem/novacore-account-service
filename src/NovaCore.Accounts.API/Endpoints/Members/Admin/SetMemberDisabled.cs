using NovaCore.Accounts.Application.Features.Members.Commands.SetMemberDisabled;

namespace NovaCore.Accounts.API.Endpoints.Members.Admin;

public sealed record SetMemberDisabledRequest(bool Disabled);

public sealed class SetMemberDisabledEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Member Disabled API",
        "",
        "## User story",
        "As a team admin, I turn a member off or back on.",
        "",
        "## Notes",
        "- Requires permission `account-service:accounts:update`.",
        "- Route values: `id`. You cannot change your own account or a root account.",
        "- Only an active member can be disabled and only a disabled one enabled (409 otherwise).",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/members/{id:guid}/disabled", async (
            [FromRoute] Guid id,
            [FromBody] SetMemberDisabledRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetMemberDisabledCommand(id, request.Disabled);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Members (Admin)")
        .RequirePermissions(AccountsPermissions.Account.Update)
        .WithSummary("Accounts_SetMemberDisabled")
        .WithDisplayName("Set Member Disabled API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
