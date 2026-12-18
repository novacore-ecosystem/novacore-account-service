using NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.LinkApp;

namespace NovaCore.Accounts.API.Endpoints.AppLinks;

public sealed record LinkAppRequest(
    string Identifier,
    string Password,
    string AppPassword);

public sealed class LinkAppEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Link App API",
        "",
        "## User story",
        "As a user with the right permission, I can link app.",
        "",
        "## Notes",
        "- Public endpoint.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/link-app", async (
            [FromBody] LinkAppRequest request,
            HttpContext http,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new LinkAppCommand(
                request.Identifier,
                request.Password,
                request.AppPassword,
                http.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0",
                http.Request.Headers.UserAgent.ToString(),
                http.Request.Headers[HeaderKeyConstant.TenantClientKey].FirstOrDefault());
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("AppLinks")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.LoginRateLimit)
        .WithSummary("Accounts_LinkApp")
        .WithDisplayName("Link App API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
