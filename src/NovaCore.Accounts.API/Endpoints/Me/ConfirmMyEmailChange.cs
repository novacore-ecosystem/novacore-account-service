using NovaCore.Accounts.Application.Features.Users.Commands.ConfirmEmailChange;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed record ConfirmEmailChangeRequest(
    string Code);

public sealed class ConfirmMyEmailChangeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/me/email/confirm",
                async (
                    [FromBody] ConfirmEmailChangeRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new ConfirmEmailChangeCommand(
                        request.Code);
                    await sender.Send(command, ct);
                    return ApiResponse<object>.Ok();
                })
            .WithTags("Me")
            .RequireAuthorization()
            .WithSummary("Accounts_ConfirmEmailChange")
            .WithDisplayName("Confirm Email Change API")
            .Produces<ApiResponse<object>>();
    }
}
