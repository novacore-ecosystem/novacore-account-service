using NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Login;
using NovaCore.Accounts.Application.Features.Auth.Authentication.Common;
using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Accounts.API.Endpoints.Authentication;

public sealed record LoginRequest(
    string Identifier,
    [Sensitive] string Password);

public sealed class LoginEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Login API",
        "",
        "## User story",
        "As a user, I sign in with my username or email and password and receive access and refresh tokens.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- The app client key is sent in the headers. Wrong username or password returns 401 with one message for both.",
        "- 403 means the account cannot sign in yet: email not verified, waiting for administrator approval, disabled, or not registered for this app.",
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
