using NovaCore.Accounts.Infrastructure.Security;

namespace NovaCore.Accounts.API.Tenancy;

/// <summary>
/// Rejects requests that carry an outdated access token
/// </summary>
public sealed class TokenVersionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext context,
        TokenVersionValidator validator)
    {
        var isAuthenticated = context.User.Identity?.IsAuthenticated == true;
        if (isAuthenticated)
            await validator.EnsureCurrentAsync(context.User, context.RequestAborted);

        await next(context);
    }
}
