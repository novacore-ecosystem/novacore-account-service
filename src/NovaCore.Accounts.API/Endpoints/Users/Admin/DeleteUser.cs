using NovaCore.Accounts.Application.Features.Users.Commands.DeleteUser;

namespace NovaCore.Accounts.API.Endpoints.Users.Admin;

public sealed class DeleteUserEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete User API",
        "",
        "## User story",
        "As an administrator, I delete a user.",
        "",
        "## Notes",
        "- Requires permission `account-service:users:delete`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/users/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteUserCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Users (Admin)")
        .RequirePermissions(AccountsPermissions.User.Delete)
        .WithSummary("Accounts_DeleteUser")
        .WithDisplayName("Delete User API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
