using NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ChangeAppPassword;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.API.Endpoints.AppLinks;

public sealed record ChangeAppPasswordRequest(
    string? NewPassword);

public sealed class ChangeAppPasswordEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/auth/app-password",
                async (
                    [FromBody] ChangeAppPasswordRequest request,
                    HttpContext http,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new ChangeAppPasswordCommand(
                        request.NewPassword,
                        http.Request.Headers[HeaderKeyConstant.TenantClientKey].FirstOrDefault());
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("AppLinks")
            .RequireAuthorization()
            .WithSummary("Accounts_ChangeAppPassword")
            .WithDisplayName("Change App Password API")
            .WithDescription("A null new password goes back to the account password.")
            .Produces<ApiResponse<bool>>();
    }
}
