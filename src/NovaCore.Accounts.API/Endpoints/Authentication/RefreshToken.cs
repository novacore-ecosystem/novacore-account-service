using NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.RefreshToken;
using NovaCore.Accounts.Application.Features.Auth.Authentication.Common;

namespace NovaCore.Accounts.API.Endpoints.Authentication;

public sealed record RefreshTokenRequest(string RefreshToken);

public sealed class RefreshTokenEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/auth/refresh",
                async (
                    [FromBody] RefreshTokenRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new RefreshTokenCommand(request.RefreshToken);
                    var result = await sender.Send(command, ct);
                    return ApiResponse<AuthTokensResult>.Ok(result);
                })
            .WithTags("Authentication")
            .AllowAnonymous()
            .RequireRateLimiting(DependencyInjection.LoginRateLimit)
            .WithSummary("Accounts_RefreshToken")
            .WithDisplayName("Refresh Token API")
            .Produces<ApiResponse<AuthTokensResult>>();
    }
}
