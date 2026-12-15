using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.GetRole;

namespace NovaCore.Accounts.API.Endpoints.Roles;

public sealed class GetRoleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/roles/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetRoleQuery(id);
            var result = await sender.Send(query, ct);
            return ApiResponse<RoleDetailDto>.Ok(result);
        })
        .WithTags("Roles")
        .RequirePermissions(AccountsPermissions.Role.View)
        .WithSummary("Accounts_GetRole")
        .WithDisplayName("Get Role API")
        .Produces<ApiResponse<RoleDetailDto>>();
    }
}
