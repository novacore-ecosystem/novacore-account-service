using NovaCore.Accounts.Application.Features.Auth.Registration.Commands.Register;
using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Accounts.API.Endpoints.Authentication;

public sealed record RegisterRequest(
    string Username,
    string Email,
    [Sensitive] string Password,
    string? DisplayName,
    string? FirstName,
    string? MiddleName,
    string? LastName,
    string? PhoneNumber);

public sealed class RegisterEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Register API",
        "",
        "## User story",
        "As a visitor, I create an account.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- `username` max 50, `email` max 100, `password` 8 to 200 characters, names max 100, `displayName` max 200.",
        "- Username or email already registered returns 409. Some apps require `displayName` and `phoneNumber`.",
        "- The account may need email confirmation and administrator approval before it can sign in.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/register", async (
            [FromBody] RegisterRequest request,
            HttpContext http,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RegisterCommand(
                request.Username,
                request.Email,
                request.Password,
                request.DisplayName,
                request.FirstName,
                request.MiddleName,
                request.LastName,
                request.PhoneNumber,
                http.Request.Headers[HeaderKeyConstant.TenantClientKey].FirstOrDefault());
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Authentication")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.LoginRateLimit)
        .WithSummary("Accounts_Register")
        .WithDisplayName("Register API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
