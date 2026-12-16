using NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ConfirmAppLink;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.API.Endpoints.AppLinks;

public sealed record ConfirmAppLinkRequest(
    string Identifier,
    string Code);

public sealed class ConfirmAppLinkEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/auth/confirm-app-link",
                async (
                    [FromBody] ConfirmAppLinkRequest request,
                    HttpContext http,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new ConfirmAppLinkCommand(
                        request.Identifier,
                        request.Code,
                        http.Request.Headers[HeaderKeyConstant.TenantClientKey].FirstOrDefault());
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("AppLinks")
            .AllowAnonymous()
            .RequireRateLimiting(DependencyInjection.LoginRateLimit)
            .WithSummary("Accounts_ConfirmAppLink")
            .WithDisplayName("Confirm App Link API")
            .Produces<ApiResponse<bool>>();
    }
}
