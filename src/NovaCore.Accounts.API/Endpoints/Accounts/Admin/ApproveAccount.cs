using NovaCore.Accounts.Application.Features.Auth.Accounts.Commands.ApproveAccount;

namespace NovaCore.Accounts.API.Endpoints.Accounts.Admin;

public sealed class ApproveAccountEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Approve Account API",
        "",
        "## User story",
        "As a user with the right permission, I can approve account.",
        "",
        "## Notes",
        "- Requires permission `account:manage`.",
        "- Route values: `id`.",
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
        .RequirePermissions(AccountsPermissions.Account.Manage)
        .WithSummary("Accounts_ApproveAccount")
        .WithDisplayName("Approve Account API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
