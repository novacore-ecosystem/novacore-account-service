using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.TranslateRole;

namespace NovaCore.Accounts.API.Endpoints.Roles.Admin;

public sealed record TranslateRoleRequest(
    string DisplayName,
    string? Description);

public sealed class TranslateRoleEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Translate Role API",
        "",
        "## User story",
        "As an administrator, I set the display name and description of a role for one language.",
        "",
        "## Notes",
        "- Requires permission `account-service:roles:update`.",
        "- Route values: `id`, `languageCode`.",
        "- `languageCode` max 10 (e.g. `en`, `vi`). `displayName` max 100, `description` max 500.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/roles/{id:guid}/translations/{languageCode}", async (
            [FromRoute] Guid id,
            [FromRoute] string languageCode,
            [FromBody] TranslateRoleRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new TranslateRoleCommand(
                id,
                languageCode,
                request.DisplayName,
                request.Description);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Roles (Admin)")
        .RequirePermissions(AccountsPermissions.Role.Update)
        .WithSummary("Accounts_TranslateRole")
        .WithDisplayName("Translate Role API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
