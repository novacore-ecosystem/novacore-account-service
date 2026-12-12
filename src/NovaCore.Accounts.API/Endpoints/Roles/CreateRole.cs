using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.CreateRole;

namespace NovaCore.Accounts.API.Endpoints.Roles;

public sealed record CreateRoleRequest(
    string Code,
    string Name,
    string? Description);

public sealed class CreateRoleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/roles", async (
            [FromBody] CreateRoleRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var id = await sender.Send(new CreateRoleCommand(request.Code, request.Name, request.Description), ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Roles")
        .RequirePermissions(AccountsPermissions.Role.Manage)
        .WithSummary("Accounts_CreateRole")
        .WithDisplayName("Create Role API")
        .Produces<ApiResponse<Guid>>();
    }
}
