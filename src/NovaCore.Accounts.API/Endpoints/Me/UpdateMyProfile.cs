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
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/me/profile",
                async (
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
            .Produces<ApiResponse<object>>();
    }
}
