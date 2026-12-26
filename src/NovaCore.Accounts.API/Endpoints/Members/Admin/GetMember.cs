using NovaCore.Accounts.Application.Features.Members.DTOs;
using NovaCore.Accounts.Application.Features.Members.Queries.GetMember;

namespace NovaCore.Accounts.API.Endpoints.Members.Admin;

public sealed class GetMemberEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Member API",
        "",
        "## User story",
        "As a team admin, I read one member with roles and status.",
        "",
        "## Notes",
        "- Requires permission `account-service:accounts:view`.",
        "- Route values: `id`. Returns 404 when the member does not exist.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/members/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var result = await sender.Send(new GetMemberQuery(id), ct);
            return ApiResponse<MemberDto>.Ok(result);
        })
        .WithTags("Members (Admin)")
        .RequirePermissions(AccountsPermissions.Account.View)
        .WithSummary("Accounts_GetMember")
        .WithDisplayName("Get Member API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<MemberDto>>();
    }
}
