using NovaCore.Accounts.Application.Features.Users.Commands.UpdateAvatar;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed record UpdateMyAvatarRequest(
    Guid MediaId,
    Guid? ThumbnailMediaId);

public sealed class UpdateMyAvatarEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/me/avatar",
                async (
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
            .Produces<ApiResponse<object>>();
    }
}
