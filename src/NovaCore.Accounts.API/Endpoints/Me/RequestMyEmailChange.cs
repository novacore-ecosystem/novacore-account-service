using NovaCore.Accounts.Application.Features.Users.Commands.RequestEmailChange;
using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed record RequestEmailChangeRequest(
    string NewEmail,
    [Sensitive] string Password);

public sealed class RequestMyEmailChangeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Request Email Change API",
        "",
        "## User story",
        "As a signed-in user, I start changing my email address.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- The current `password` must be correct (401 otherwise). A code is sent to `newEmail`; finish with the confirm endpoint.",
        "- `newEmail` max 100; an address already registered returns 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/me/email", async (
            [FromBody] RequestEmailChangeRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RequestEmailChangeCommand(
                request.NewEmail,
                request.Password);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Me")
        .RequireAuthorization()
        .WithSummary("Accounts_RequestEmailChange")
        .WithDisplayName("Request Email Change API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
