using NovaCore.Accounts.Application.Features.Auth.Registration.Commands.ConfirmEmail;

namespace NovaCore.Accounts.API.Endpoints.Authentication;

public sealed record ConfirmEmailRequest(
    string Identifier,
    string Code);

public sealed class ConfirmEmailEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Confirm Email API",
        "",
        "## User story",
        "As a new user, I confirm my email address with the code sent to me.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- Public endpoint. `code` max 20 characters; an invalid or expired code is a validation error on `code`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/confirm-email", async (
            [FromBody] ConfirmEmailRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ConfirmEmailCommand(
                request.Identifier,
                request.Code);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Authentication")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.LoginRateLimit)
        .WithSummary("Accounts_ConfirmEmail")
        .WithDisplayName("Confirm Email API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
