using NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.ResendInvitation;

namespace NovaCore.Accounts.API.Endpoints.Accounts.Admin;

public sealed class ResendInvitationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Resend Invitation API",
        "",
        "## User story",
        "As a team admin, I send a new code to a member who has not accepted yet.",
        "",
        "## Notes",
        "- Requires permission `account-service:accounts:invite`.",
        "- Route values: `id`.",
        "- Replaces the old code. Returns 409 unless the account is `Invited`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/accounts/{id:guid}/invitation/resend", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ResendInvitationCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Accounts (Admin)")
        .RequirePermissions(AccountsPermissions.Account.Invite)
        .WithSummary("Accounts_ResendInvitation")
        .WithDisplayName("Resend Invitation API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
