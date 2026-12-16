using NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ChangePassword;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed record ChangeMyPasswordRequest(
    string CurrentPassword,
    string NewPassword);

public sealed class ChangeMyPasswordEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/me/password",
                async (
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
            .WithDescription("Ends every session of the account; wrong current passwords are limited like sign-in.")
            .Produces<ApiResponse<object>>();
    }
}
