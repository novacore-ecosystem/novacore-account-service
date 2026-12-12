using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListPermissions;

namespace NovaCore.Accounts.API.Endpoints.Roles;

public sealed class ListPermissionsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/permissions", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var result = await sender.Send(new ListPermissionsQuery(), ct);
            return ApiResponse<PermissionDto[]>.Ok(result);
        })
        .WithTags("Permissions")
        .RequirePermissions(AccountsPermissions.Permission.View)
        .WithSummary("Accounts_ListPermissions")
        .WithDisplayName("List Permissions API")
        .Produces<ApiResponse<PermissionDto[]>>();
    }
}
