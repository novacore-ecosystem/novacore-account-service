using NovaCore.Accounts.Application.Features.Members.DTOs;
using NovaCore.Accounts.Application.Features.Members.Queries.SearchMembers;

namespace NovaCore.Accounts.API.Endpoints.Members.Admin;

public sealed class SearchMembersEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Members API",
        "",
        "## User story",
        "As a team admin, I search the people of my tenant by name, status and role.",
        "",
        "## Notes",
        "- Requires permission `account-service:accounts:view`.",
        "- `search` max 100. `page` starts at 1, `pageSize` is 1 to 100.",
        "",
        "## Values",
        "`status`: `Active`, `Pending`, `Invited`, `Disabled`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/members", async (
            [FromQuery] string? search,
            [FromQuery] MemberStatus? status,
            [FromQuery] Guid? roleId,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new SearchMembersQuery(
                search,
                status,
                roleId,
                page ?? 1,
                pageSize ?? 20);
            var result = await sender.Send(query, ct);
            return ApiResponse<MemberPageDto>.Ok(result);
        })
        .WithTags("Members (Admin)")
        .RequirePermissions(AccountsPermissions.Account.View)
        .WithSummary("Accounts_SearchMembers")
        .WithDisplayName("Search Members API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<MemberPageDto>>();
    }
}
