using NovaCore.Accounts.Application.Features.Users.Commands.RequestEmailChange;

namespace NovaCore.Accounts.API.Endpoints.Users;

public sealed record RequestEmailChangeRequest(
    string NewEmail,
    string Password);

public sealed class RequestEmailChangeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/users/me/email", async (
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
        .WithTags("Users")
        .RequireAuthorization()
        .WithSummary("Accounts_RequestEmailChange")
        .WithDisplayName("Request Email Change API")
        .Produces<ApiResponse<object>>();
    }
}
