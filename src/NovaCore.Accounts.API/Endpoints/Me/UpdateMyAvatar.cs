using NovaCore.Accounts.Application.Features.Users.Commands.UpdateAvatar;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed record UpdateMyAvatarRequest(
    Guid MediaId,
    Guid? ThumbnailMediaId);

public sealed class UpdateMyAvatarEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update My Avatar API",
        "",
        "## User story",
        "As a signed-in user, I set my avatar from a media item I uploaded.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- `mediaId` is required; `thumbnailMediaId` is optional.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/me/avatar", async (
            [FromBody] UpdateMyAvatarRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateAvatarCommand(
                request.MediaId,
                request.ThumbnailMediaId);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Me")
        .RequireAuthorization()
        .WithSummary("Accounts_UpdateMyAvatar")
        .WithDisplayName("Update My Avatar API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
