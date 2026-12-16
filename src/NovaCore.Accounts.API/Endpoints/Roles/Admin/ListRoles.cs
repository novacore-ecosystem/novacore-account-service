using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListRoles;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed class ListRolesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/roles",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListRolesQuery();
                    var result = await sender.Send(query, ct);
                    return ApiResponse<RoleDto[]>.Ok(result);
                })
            .WithTags("Roles (Admin)")
            .RequirePermissions(AccountsPermissions.Role.View)
            .WithSummary("Accounts_ListRoles")
            .WithDisplayName("List Roles API")
            .Produces<ApiResponse<RoleDto[]>>();
    }
}
