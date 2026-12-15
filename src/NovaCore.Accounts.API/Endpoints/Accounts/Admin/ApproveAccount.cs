using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Accounts.Commands.ApproveAccount;

namespace NovaCore.Accounts.API.Endpoints.Accounts;

public sealed class ApproveAccountEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/accounts/{id:guid}/approve", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ApproveAccountCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Accounts")
        .RequirePermissions(AccountsPermissions.Account.Manage)
        .WithSummary("Accounts_ApproveAccount")
        .WithDisplayName("Approve Account API")
        .Produces<ApiResponse<Guid>>();
    }
}
