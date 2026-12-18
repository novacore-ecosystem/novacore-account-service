using NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Login;
using NovaCore.Accounts.Application.Features.Auth.Authentication.Common;

namespace NovaCore.Accounts.API.Endpoints.Authentication;

public sealed record LoginRequest(
    string Identifier,
    string Password);

public sealed class LoginEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Login API",
        "",
        "## User story",
        "As a user with the right permission, I can login.",
        "",
        "## Notes",
        "- Public endpoint.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/login", async (
            [FromBody] LoginRequest request,
            HttpContext http,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new LoginCommand(
                request.Identifier,
                request.Password,
                http.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0",
                http.Request.Headers.UserAgent.ToString(),
                http.Request.Headers[HeaderKeyConstant.TenantClientKey].FirstOrDefault());
            var result = await sender.Send(command, ct);
            return ApiResponse<AuthTokensResult>.Ok(result);
        })
        .WithTags("Authentication")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.LoginRateLimit)
        .WithSummary("Accounts_Login")
        .WithDisplayName("Login API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AuthTokensResult>>();
    }
}
