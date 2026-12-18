using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.CreateRole;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed record CreateRoleRequest(
    string Code,
    string Name,
    string? Description,
    bool IsDefault = false,
    bool IsStatic = false);

public sealed class CreateRoleEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Role API",
        "",
        "## User story",
        "As a user with the right permission, I can create role.",
        "",
        "## Notes",
        "- Requires permission `role:manage`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/roles", async (
            [FromBody] CreateRoleRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateRoleCommand(
                request.Code,
                request.Name,
                request.Description,
                request.IsDefault,
                request.IsStatic);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(AccountsPermissions.Role.Manage)
        .WithSummary("Accounts_CreateRole")
        .WithDisplayName("Create Role API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
