using NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ForgotPassword;

namespace NovaCore.Accounts.API.Endpoints.Passwords;

public sealed record ForgotPasswordRequest(string Identifier);

public sealed class ForgotPasswordEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Forgot Password API",
        "",
        "## User story",
        "As a user who forgot the password, I ask for a reset code by email.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- Public endpoint. The call always takes the same time and returns success, whether or not the account exists.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/forgot-password", async (
            [FromBody] ForgotPasswordRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ForgotPasswordCommand(request.Identifier);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Authentication")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.LoginRateLimit)
        .WithSummary("Accounts_ForgotPassword")
        .WithDisplayName("Forgot Password API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription("Sends a code by email. Answers the same for unknown names; one send per minute.")
        .Produces<ApiResponse<bool>>();
    }
}
