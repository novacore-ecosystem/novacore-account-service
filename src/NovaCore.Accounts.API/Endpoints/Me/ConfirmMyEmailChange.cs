using NovaCore.Accounts.Application.Features.Users.Commands.ConfirmEmailChange;

namespace NovaCore.Accounts.API.Endpoints.Users;

public sealed record ConfirmEmailChangeRequest(
    string Code);

public sealed class ConfirmEmailChangeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/users/me/email/confirm", async (
            [FromBody] ConfirmEmailChangeRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ConfirmEmailChangeCommand(
                request.Code);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Users")
        .RequireAuthorization()
        .WithSummary("Accounts_ConfirmEmailChange")
        .WithDisplayName("Confirm Email Change API")
        .Produces<ApiResponse<object>>();
    }
}
