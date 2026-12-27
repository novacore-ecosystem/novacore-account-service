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
        "As an administrator, I create a role.",
        "",
        "## Notes",
        "- Requires permission `account-service:roles:create`.",
        "- `code` max 100 and unique (409 when taken), `name` max 100, `description` max 500.",
        "- `isDefault` roles are given to new accounts. `isStatic` marks a built-in role (changed only with the static endpoint).",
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
        .RequirePermissions(AccountsPermissions.Role.Create)
        .WithSummary("Accounts_CreateRole")
        .WithDisplayName("Create Role API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
