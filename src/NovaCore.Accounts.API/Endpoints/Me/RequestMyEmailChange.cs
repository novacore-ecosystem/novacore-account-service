using NovaCore.Accounts.Application.Features.Users.Commands.RequestEmailChange;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed record RequestEmailChangeRequest(
    string NewEmail,
    string Password);

public sealed class RequestMyEmailChangeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/me/email",
                async (
                    [FromBody] RequestEmailChangeRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new RequestEmailChangeCommand(
                        request.NewEmail,
                        request.Password);
                    await sender.Send(command, ct);
                    return ApiResponse<object>.Ok();
                })
            .WithTags("Me")
            .RequireAuthorization()
            .WithSummary("Accounts_RequestEmailChange")
            .WithDisplayName("Request Email Change API")
            .Produces<ApiResponse<object>>();
    }
}
