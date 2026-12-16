using NovaCore.Accounts.Application.Features.Users.Commands.ChangeUsername;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed record ChangeUsernameRequest(string Username);

public sealed class ChangeMyUsernameEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/me/username",
                async (
                    [FromBody] ChangeUsernameRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new ChangeUsernameCommand(request.Username);
                    await sender.Send(command, ct);
                    return ApiResponse<object>.Ok();
                })
            .WithTags("Me")
            .RequireAuthorization()
            .WithSummary("Accounts_ChangeUsername")
            .WithDisplayName("Change Username API")
            .Produces<ApiResponse<object>>();
    }
}
