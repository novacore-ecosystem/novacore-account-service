using NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Login;
using NovaCore.Accounts.Application.Features.Auth.Authentication.Common;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.API.Endpoints.Authentication;

public sealed record LoginRequest(
    string Identifier,
    string Password);

public sealed class LoginEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/auth/login",
                async (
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
            .Produces<ApiResponse<AuthTokensResult>>();
    }
}
