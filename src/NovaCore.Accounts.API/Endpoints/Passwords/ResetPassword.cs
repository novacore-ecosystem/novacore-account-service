using NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ResetPassword;
using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Accounts.API.Endpoints.Passwords;

public sealed record ResetPasswordRequest(
    string Identifier,
    string Code,
    [Sensitive] string NewPassword);

public sealed class ResetPasswordEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Reset Password API",
        "",
        "## User story",
        "As a user, I set a new password with the reset code I received.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- `code` max 20 characters; `newPassword` is 8 to 200 characters.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/reset-password", async (
            [FromBody] ResetPasswordRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ResetPasswordCommand(
                request.Identifier,
                request.Code,
                request.NewPassword);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Authentication")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.LoginRateLimit)
        .WithSummary("Accounts_ResetPassword")
        .WithDisplayName("Reset Password API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription("Three wrong codes pause entry for one minute. Ends every session of the account.")
        .Produces<ApiResponse<bool>>();
    }
}
