using NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.InviteMember;

namespace NovaCore.Accounts.API.Endpoints.Accounts.Admin;

public sealed record InviteMemberRequest(
    string Email,
    string? Name,
    Guid[]? RoleIds);

public sealed class InviteMemberEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Invite Member API",
        "",
        "## User story",
        "As a team admin, I invite a person by email and choose the roles they get.",
        "",
        "## Notes",
        "- Requires permission `account-service:accounts:manage`.",
        "- Creates an account in status `Invited` and emails a code; the person sets a password with `POST /auth/accept-invitation`.",
        "- The caller must hold every permission of the chosen roles and each must be inside the tenant scope, otherwise 403.",
        "- The code stays valid for 7 days. Returns 409 when the email is already used.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/accounts/invitations", async (
            [FromBody] InviteMemberRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new InviteMemberCommand(
                request.Email,
                request.Name ?? string.Empty,
                request.RoleIds ?? []);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Accounts (Admin)")
        .RequirePermissions(AccountsPermissions.Account.Manage)
        .WithSummary("Accounts_InviteMember")
        .WithDisplayName("Invite Member API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
