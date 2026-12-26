using NovaCore.Accounts.Application.Features.Members.DTOs;
using NovaCore.Accounts.Application.Features.Members.Queries.GetMemberStats;

namespace NovaCore.Accounts.API.Endpoints.Members.Admin;

public sealed class GetMemberStatsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Member Stats API",
        "",
        "## User story",
        "As a team admin, I see how many members are active, pending, invited or disabled.",
        "",
        "## Notes",
        "- Requires permission `account-service:accounts:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/members/stats", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var result = await sender.Send(new GetMemberStatsQuery(), ct);
            return ApiResponse<MemberStatsDto>.Ok(result);
        })
        .WithTags("Members (Admin)")
        .RequirePermissions(AccountsPermissions.Account.View)
        .WithSummary("Accounts_GetMemberStats")
        .WithDisplayName("Get Member Stats API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<MemberStatsDto>>();
    }
}
