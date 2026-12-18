using NovaCore.Accounts.Application.Features.Users.Commands.RemoveAvatar;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed class RemoveMyAvatarEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove My Avatar API",
        "",
        "## User story",
        "As a user with the right permission, I can remove my avatar.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/me/avatar", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveAvatarCommand();
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Me")
        .RequireAuthorization()
        .WithSummary("Accounts_RemoveMyAvatar")
        .WithDisplayName("Remove My Avatar API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
