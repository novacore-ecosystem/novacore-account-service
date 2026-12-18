using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.GetUserById;

namespace NovaCore.Accounts.API.Endpoints.Users.Admin;

public sealed class GetUserByIdEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get User API",
        "",
        "## User story",
        "As a user with the right permission, I can get user by id.",
        "",
        "## Notes",
        "- Requires permission `user:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/users/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetUserByIdQuery(id);
            var result = await sender.Send(query, ct);
            return ApiResponse<UserDetailDto>.Ok(result);
        })
        .WithTags("Users (Admin)")
        .RequirePermissions(AccountsPermissions.User.View)
        .WithSummary("Accounts_GetUserById")
        .WithDisplayName("Get User API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<UserDetailDto>>();
    }
}
