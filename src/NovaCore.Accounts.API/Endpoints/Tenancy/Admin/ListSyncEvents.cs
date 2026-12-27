using NovaCore.Accounts.Application.Features.Tenancy.Queries.ListSyncEvents;

namespace NovaCore.Accounts.API.Endpoints.Tenancy.Admin;

public sealed class ListSyncEventsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Sync Events API",
        "",
        "## User story",
        "As a root administrator, I see the sync events this service runs for a tenant and how the last run ended.",
        "",
        "## Notes",
        "- Requires permission `account-service:permissions:view`.",
        "- Route values: `tenantId`.",
        "- A service with no events returns an empty list.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenants/{tenantId:guid}/sync-events", async (
            [FromRoute] Guid tenantId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListSyncEventsQuery(tenantId);
            var result = await sender.Send(query, ct);
            return ApiResponse<SyncEventDto[]>.Ok(result);
        })
        .WithTags("Tenancy (Admin)")
        .RequirePermissions(AccountsPermissions.Permission.View)
        .WithSummary("Accounts_ListSyncEvents")
        .WithDisplayName("List Sync Events API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<SyncEventDto[]>>();
    }
}
