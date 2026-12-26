using NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ChangePassword;
using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed record ChangeMyPasswordRequest(
    [Sensitive] string CurrentPassword,
    [Sensitive] string NewPassword);

public sealed class ChangeMyPasswordEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Change My Password API",
        "",
        "## User story",
        "As a signed-in user, I change my password.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- `currentPassword` must be correct (otherwise 401). `newPassword` is 8 to 200 characters.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/me/password", async (
            [FromBody] ChangeMyPasswordRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ChangePasswordCommand(
                request.CurrentPassword,
                request.NewPassword);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Me")
        .RequireAuthorization()
        .WithSummary("Accounts_ChangeMyPassword")
        .WithDisplayName("Change My Password API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription("Ends every session of the account; wrong current passwords are limited like sign-in.")
        .Produces<ApiResponse<object>>();
    }
}
