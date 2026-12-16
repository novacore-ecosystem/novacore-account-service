using NovaCore.Accounts.Application.Features.Users.Commands.RemoveAvatar;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed class RemoveMyAvatarEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/me/avatar",
                async (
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
            .Produces<ApiResponse<object>>();
    }
}
