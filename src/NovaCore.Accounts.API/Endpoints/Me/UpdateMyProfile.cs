using NovaCore.Accounts.Application.Features.Users.Commands.UpdateProfile;
using NovaCore.Accounts.Domain.Users.Enums;

namespace NovaCore.Accounts.API.Endpoints.Me;

public sealed record UpdateProfileRequest(
    string FirstName,
    string? MiddleName,
    string LastName,
    DateOnly? Birthday,
    Gender Gender,
    string? Biography,
    string? Occupation,
    string? Company,
    string? Website,
    string? Language,
    string? TimeZone,
    string? CountryCode);

public sealed class UpdateMyProfileEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Profile API",
        "",
        "## User story",
        "As a signed-in user, I update my personal profile.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- `firstName` and `lastName` are required (max 100). `biography` max 1000. `birthday` is a date (yyyy-MM-dd).",
        "",
        "## Values",
        "- `gender`: `Male` | `Female` | `Other`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/me/profile", async (
            [FromBody] UpdateProfileRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateProfileCommand(
                request.FirstName,
                request.MiddleName,
                request.LastName,
                request.Birthday,
                request.Gender,
                request.Biography,
                request.Occupation,
                request.Company,
                request.Website,
                request.Language,
                request.TimeZone,
                request.CountryCode);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Me")
        .RequireAuthorization()
        .WithSummary("Accounts_UpdateProfile")
        .WithDisplayName("Update Profile API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
