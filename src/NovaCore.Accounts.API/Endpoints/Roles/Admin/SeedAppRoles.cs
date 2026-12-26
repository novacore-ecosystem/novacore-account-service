using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SeedAppRoles;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed class SeedAppRolesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Seed App Roles API",
        "",
        "## User story",
        "As a root administrator, I give an app that already exists its static roles `system-admin` and `user`.",
        "",
        "## Notes",
        "- Requires permission `Permissions.Root`.",
        "- The app is the one the client key of the request belongs to.",
        "- Roles that exist are left as they are, so it is safe to call again.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/roles/seed-app-roles", async (
            [FromServices] ISender sender,
            [FromServices] ICurrentApp currentApp,
            CancellationToken ct = default) =>
        {
            var appId = await currentApp.GetAppIdAsync(ct)
                ?? throw new BadRequestException("Send the client key of the app in the request.");
            var command = new SeedAppRolesCommand(appId);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(Permissions.Root)
        .WithSummary("Accounts_SeedAppRoles")
        .WithDisplayName("Seed App Roles API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
