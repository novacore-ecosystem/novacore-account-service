using NovaCore.Accounts.Application.Features.Users.Commands.UpdateBasicInfo;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed record UpdateBasicInfoRequest(
    string? DisplayName,
    string? PhoneNumber);

public sealed class UpdateMyBasicInfoEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Basic Info API",
        "",
        "## User story",
        "As a user with the right permission, I can update my basic info.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/me/basic-info", async (
            [FromBody] UpdateBasicInfoRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateBasicInfoCommand(
                request.DisplayName,
                request.PhoneNumber);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Me")
        .RequireAuthorization()
        .WithSummary("Accounts_UpdateBasicInfo")
        .WithDisplayName("Update Basic Info API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription("Patch: a field that is missing or null keeps its current value.")
        .Produces<ApiResponse<object>>();
    }
}
