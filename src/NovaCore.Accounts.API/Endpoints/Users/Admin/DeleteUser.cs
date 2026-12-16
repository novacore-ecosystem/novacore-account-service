using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Users.Commands.DeleteUser;

namespace NovaCore.Accounts.API.Endpoints.Users.Admin;

public sealed class DeleteUserEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/users/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new DeleteUserCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<object>.Ok();
                })
            .WithTags("Users (Admin)")
            .RequirePermissions(AccountsPermissions.User.Manage)
            .WithSummary("Accounts_DeleteUser")
            .WithDisplayName("Delete User API")
            .Produces<ApiResponse<object>>();
    }
}
