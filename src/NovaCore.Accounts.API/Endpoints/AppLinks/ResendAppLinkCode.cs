using NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ResendAppLinkCode;

namespace NovaCore.Accounts.API.Endpoints.AppLinks;

public sealed record ResendAppLinkCodeRequest(
    string Identifier);

public sealed class ResendAppLinkCodeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Resend App Link Code API",
        "",
        "## User story",
        "As a user, I ask for a new app link code when mine expired or never arrived.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- Public endpoint. Resending is rate limited.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/resend-app-link-code", async (
            [FromBody] ResendAppLinkCodeRequest request,
            HttpContext http,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ResendAppLinkCodeCommand(
                request.Identifier,
                http.Request.Headers[HeaderKeyConstant.TenantClientKey].FirstOrDefault());
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("AppLinks")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.LoginRateLimit)
        .WithSummary("Accounts_ResendAppLinkCode")
        .WithDisplayName("Resend App Link Code API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
