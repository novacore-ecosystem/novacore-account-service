using NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.RefreshToken;
using NovaCore.Accounts.Application.Features.Auth.Authentication.Common;
using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Accounts.API.Endpoints.Authentication;

public sealed record RefreshTokenRequest([Sensitive(visibleTail: 4)] string RefreshToken);

public sealed class RefreshTokenEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Refresh Token API",
        "",
        "## User story",
        "As a user, I exchange my refresh token for a new access token.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- An unknown, expired or revoked refresh token returns 401.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/refresh", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AuthTokensResult>>();
    }
}
