using NovaCore.Accounts.Application.Features.Auth.Registration.Commands.Register;

namespace NovaCore.Accounts.API.Endpoints.Authentication;

public sealed record RegisterRequest(
    string Username,
    string Email,
    string Password,
    string FirstName,
    string? MiddleName,
    string LastName);

public sealed class RegisterEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/register", async (
            [FromBody] RegisterRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RegisterCommand(
                request.Username,
                request.Email,
                request.Password,
                request.FirstName,
                request.MiddleName,
                request.LastName);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Authentication")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.LoginRateLimit)
        .WithSummary("Accounts_Register")
        .WithDisplayName("Register API")
        .Produces<ApiResponse<Guid>>();
    }
}
