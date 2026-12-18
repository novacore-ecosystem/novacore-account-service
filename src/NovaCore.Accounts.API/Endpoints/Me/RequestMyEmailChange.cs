using NovaCore.Accounts.Application.Features.Users.Commands.RequestEmailChange;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed record RequestEmailChangeRequest(
    string NewEmail,
    string Password);

public sealed class RequestMyEmailChangeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Request Email Change API",
        "",
        "## User story",
        "As a user with the right permission, I can request my email change.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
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
