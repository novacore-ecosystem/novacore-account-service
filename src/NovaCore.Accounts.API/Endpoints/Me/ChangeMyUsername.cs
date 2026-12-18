using NovaCore.Accounts.Application.Features.Users.Commands.ChangeUsername;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed record ChangeUsernameRequest(string Username);

public sealed class ChangeMyUsernameEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Change Username API",
        "",
        "## User story",
        "As a signed-in user, I change my username.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- `username` max 50. A name that is taken returns 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/me/username", async (
            [FromBody] ChangeUsernameRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ChangeUsernameCommand(request.Username);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Me")
        .RequireAuthorization()
        .WithSummary("Accounts_ChangeUsername")
        .WithDisplayName("Change Username API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
