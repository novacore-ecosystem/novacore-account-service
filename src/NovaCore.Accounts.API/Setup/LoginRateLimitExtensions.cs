using System.Text.Json.Serialization;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NovaCore.BuildingBlock.Grpc.Interceptors;
using NovaCore.BuildingBlock.Web.DeadLetters;
using NovaCore.BuildingBlock.Web.DeadLetters.Configuration;
using NovaCore.BuildingBlock.Grpc.Server;
using NovaCore.Accounts.API.Tenancy;
using NovaCore.BuildingBlock.MultiTenancy.Web;
using NovaCore.BuildingBlock.Web.Cors;
using NovaCore.BuildingBlock.Web.CurrentUser;
using NovaCore.Accounts.Infrastructure.Security.Jwt;
using NovaCore.BuildingBlock.Web.ExceptionHandling;
using NovaCore.BuildingBlock.Web.HealthChecks;
using NovaCore.BuildingBlock.Web.Audit;
using NovaCore.BuildingBlock.Web.Swagger;
using NovaCore.BuildingBlock.Web.Swagger.Configuration;
using static NovaCore.Accounts.API.DependencyInjection;

namespace NovaCore.Accounts.API.Setup;

internal static class LoginRateLimitExtensions
{
    /// <summary>
    /// Slows down password guessing per caller address
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddLoginRateLimit(
        this IServiceCollection services)
    {
        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(
                LoginRateLimit,
                context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(1),
                    }));
        });
    }
}
