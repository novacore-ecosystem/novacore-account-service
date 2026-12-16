using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListPermissions;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed class ListPermissionsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/permissions",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListPermissionsQuery();
                    var result = await sender.Send(query, ct);
                    return ApiResponse<PermissionDto[]>.Ok(result);
                })
            .WithTags("Permissions (Admin)")
            .RequirePermissions(AccountsPermissions.Permission.View)
            .WithSummary("Accounts_ListPermissions")
            .WithDisplayName("List Permissions API")
            .Produces<ApiResponse<PermissionDto[]>>();
    }
}
