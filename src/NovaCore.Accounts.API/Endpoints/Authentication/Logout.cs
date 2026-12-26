using NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Logout;
using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Accounts.API.Endpoints.Authentication;

public sealed record LogoutRequest([Sensitive(visibleTail: 4)] string RefreshToken);

public sealed class LogoutEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Logout API",
        "",
        "## User story",
        "As a user, I end my session by revoking my refresh token.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- Send the refresh token to revoke.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/logout", async (
            [FromBody] LogoutRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new LogoutCommand(request.RefreshToken);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Authentication")
        .AllowAnonymous()
        .WithSummary("Accounts_Logout")
        .WithDisplayName("Logout API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
