using NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ConfirmAppLink;

namespace NovaCore.Accounts.API.Endpoints.AppLinks;

public sealed record ConfirmAppLinkRequest(
    string Identifier,
    string Code);

public sealed class ConfirmAppLinkEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Confirm App Link API",
        "",
        "## User story",
        "As a user, I confirm linking my existing account to an app with the code I received.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- Public endpoint. `code` max 20 characters; an invalid or expired code is a validation error on `code`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/confirm-app-link", async (
            [FromBody] ConfirmAppLinkRequest request,
            HttpContext http,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ConfirmAppLinkCommand(
                request.Identifier,
                request.Code,
                http.Request.Headers[HeaderKeyConstant.TenantClientKey].FirstOrDefault());
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("AppLinks")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.LoginRateLimit)
        .WithSummary("Accounts_ConfirmAppLink")
        .WithDisplayName("Confirm App Link API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
