using NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Logout;

namespace NovaCore.Accounts.API.Endpoints.Authentication;

public sealed record LogoutRequest(string RefreshToken);

public sealed class LogoutEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/auth/logout",
                async (
                    [FromBody] LogoutRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new LogoutCommand(request.RefreshToken);
                    await sender.Send(command, ct);
                    return ApiResponse<object>.Ok();
                })
            .WithTags("Authentication")
            .AllowAnonymous()
            .WithSummary("Accounts_Logout")
            .WithDisplayName("Logout API")
            .Produces<ApiResponse<object>>();
    }
}
