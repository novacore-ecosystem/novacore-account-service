using NovaCore.Accounts.Application.Features.Auth.Accounts.Commands.ApproveAccount;

namespace NovaCore.Accounts.API.Endpoints.Accounts.Admin;

public sealed class ApproveAccountEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Approve Account API",
        "",
        "## User story",
        "As an administrator, I approve an account that is waiting for approval so its owner can sign in.",
        "",
        "## Notes",
        "- Requires permission `account-service:accounts:approve`.",
        "- Route values: `id`.",
        "- Returns 404 when the account does not exist.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/accounts/{id:guid}/approve", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ApproveAccountCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Accounts (Admin)")
        .RequirePermissions(AccountsPermissions.Account.Approve)
        .WithSummary("Accounts_ApproveAccount")
        .WithDisplayName("Approve Account API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
