using NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ChangeAppPassword;
using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Accounts.API.Endpoints.AppLinks;

public sealed record ChangeAppPasswordRequest(
    [Sensitive] string? NewPassword);

public sealed class ChangeAppPasswordEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Change App Password API",
        "",
        "## User story",
        "As a user signed in to an app, I set or change the separate password of my account for this app.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Send the app client key in the request headers; without it the call fails with a validation error.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/auth/app-password", async (
            [FromBody] ChangeAppPasswordRequest request,
            HttpContext http,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ChangeAppPasswordCommand(
                request.NewPassword,
                http.Request.Headers[HeaderKeyConstant.TenantClientKey].FirstOrDefault());
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("AppLinks")
        .RequireAuthorization()
        .WithSummary("Accounts_ChangeAppPassword")
        .WithDisplayName("Change App Password API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription("A null new password goes back to the account password.")
        .Produces<ApiResponse<bool>>();
    }
}
