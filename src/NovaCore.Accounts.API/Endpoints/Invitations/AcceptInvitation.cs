using NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.AcceptInvitation;
using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Accounts.API.Endpoints.Invitations;

public sealed record AcceptInvitationRequest(
    string Identifier,
    string Code,
    [Sensitive] string Password);

public sealed class AcceptInvitationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Accept Invitation API",
        "",
        "## User story",
        "As an invited person, I set my password with the code I received and can then sign in.",
        "",
        "## Notes",
        "- Public endpoint. `identifier` is the invited email.",
        "- `code` max 20 characters; `password` is 8 to 200 characters.",
        "- Three wrong codes pause entry for one minute.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/accept-invitation", async (
            [FromBody] AcceptInvitationRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new AcceptInvitationCommand(
                request.Identifier,
                request.Code,
                request.Password);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Authentication")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.LoginRateLimit)
        .WithSummary("Accounts_AcceptInvitation")
        .WithDisplayName("Accept Invitation API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
