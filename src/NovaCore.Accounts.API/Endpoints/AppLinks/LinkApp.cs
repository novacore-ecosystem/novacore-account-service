using NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.LinkApp;
using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Accounts.API.Endpoints.AppLinks;

public sealed record LinkAppRequest(
    string Identifier,
    [Sensitive] string Password,
    [Sensitive] string AppPassword);

public sealed class LinkAppEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Link App API",
        "",
        "## User story",
        "As an existing user, I link my account to another app.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- The app client key is required in the headers.",
        "- `identifier` is the username or email. `appPassword` is the password for the app (8 to 200 characters).",
        "- Wrong credentials return 401; an account already linked to the app returns 409. A confirmation code is then checked with the confirm endpoint.",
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
