using NovaCore.Accounts.Application.Features.Auth.Registration.Commands.ResendEmailVerification;

namespace NovaCore.Accounts.API.Endpoints.Authentication;

public sealed record ResendEmailVerificationRequest(string Identifier);

public sealed class ResendEmailVerificationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Resend Email Verification API",
        "",
        "## User story",
        "As a new user, I ask for a new email verification code.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- Public endpoint. Resending is rate limited.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/resend-email-verification", async (
            [FromBody] ResendEmailVerificationRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ResendEmailVerificationCommand(request.Identifier);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Authentication")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.LoginRateLimit)
        .WithSummary("Accounts_ResendEmailVerification")
        .WithDisplayName("Resend Email Verification API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription("Always succeeds so that the existence of an account is not revealed.")
        .Produces<ApiResponse<bool>>();
    }
}
